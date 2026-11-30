# Resilient Data Access

Guard every database interaction against transient connection errors and silent disconnects.

## Why

Long-running processes and background page handlers hold connections idle while doing non-DB
work (external API calls, rendering). Azure SQL and MSSQL silently drop idle connections after
~30 minutes. The next query then fails with no clear error or, worse, the process hangs and is
killed by Kubernetes.

## Rules

- **Never hold a connection idle across long operations.** Open late, close early.
- **Retry transient failures** with exponential backoff (3 attempts, base 2 s).
- **Validate the connection** before use if it has been idle.
- **Log every retry attempt** via Serilog so silent failures become visible.
- **Scope connections per unit of work**, not per request lifetime when doing background processing.

## Connection strategy: open-late, close-early

Resolve or create connections right before the database work, not at request start.

```csharp
// BAD -- connection opened early, sits idle during external API call
using var conn = CreateConnection(configuration);
await conn.SafeOpenAsync();
var apiData = await httpClient.GetAsync(externalUrl);   // idle time
var result = await conn.QueryResilientAsync<DbRecord>(sql, parameters);

// GOOD -- connection created just before each unit of work
var apiData = await httpClient.GetAsync(externalUrl);
using var conn = CreateConnection(configuration);
await conn.SafeOpenAsync();
var result = await conn.QueryResilientAsync<DbRecord>(sql, parameters);
```

## Retry with Polly

Use Polly retry policies to wrap transient database operations.

```csharp
using Microsoft.Data.SqlClient;
using Polly;
using Polly.Retry;

public static class DatabaseResiliencePolicy
{
    private static readonly HashSet<int> TransientSqlErrors = new()
    {
        -2,     // Timeout
        20,     // Instance not found
        64,     // Connection forcibly closed
        233,    // Named pipe closed
        10053,  // Connection aborted by host
        10054,  // Connection forcibly closed by remote host
        10060,  // Connection timed out
        40143,  // Connection was not properly initialized
        40197,  // Service error processing request
        40501,  // Service is busy
        40613,  // Database not currently available
        49918,  // Not enough resources
        49919,  // Cannot create or update request
        49920,  // Too many requests
    };

    public static AsyncRetryPolicy CreateRetryPolicy(ILogger logger)
    {
        return Policy
            .Handle<SqlException>(ex => TransientSqlErrors.Contains(ex.Number))
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => TimeSpan.FromSeconds(2 * Math.Pow(2, attempt - 1)),
                onRetry: (exception, delay, attempt, _) =>
                {
                    var sqlEx = (SqlException)exception;
                    logger.Warning(
                        "DB operation failed (attempt {Attempt}/3, SqlError {ErrorNumber}): {Message} -- retrying in {Delay}s",
                        attempt, sqlEx.Number, sqlEx.Message, delay.TotalSeconds);
                });
    }
}
```

## Per-unit-of-work transaction pattern

Each unit of work gets its own connection, transaction, and retry envelope.

```csharp
public async Task ProcessBatchAsync(
    IConfiguration configuration,
    IReadOnlyList<RecordDto> records,
    CancellationToken ct)
{
    var retryPolicy = DatabaseResiliencePolicy.CreateRetryPolicy(_logger);

    await retryPolicy.ExecuteAsync(async () =>
    {
        using var conn = CreateConnection(configuration);
        await conn.SafeOpenAsync();
        using var transaction = await conn.TryBeginTransactionAsync();

        foreach (var record in records)
        {
            await conn.ExecuteResilientAsync(
                insertSql, new { record.Name, record.Value },
                transaction: transaction);
        }

        await transaction.TryCommitAsync();
    });
}
```

## Connection validation

If you must reuse a connection, validate it first.

```csharp
public static async Task<bool> ValidateConnectionAsync(IDbConnection conn)
{
    try
    {
        await conn.QueryResilientAsync<int>("SELECT 1");
        return true;
    }
    catch (SqlException)
    {
        return false;
    }
}
```

## What counts as transient

| SqlError | Meaning |
|----------|---------|
| -2 | Timeout expired |
| 233 | Named pipe closed |
| 10053 | Connection aborted by host software |
| 10054 | Connection forcibly closed by remote host |
| 40197 | Service error processing request |
| 40501 | Azure SQL service is busy |
| 40613 | Azure SQL database temporarily unavailable |
| 49918 / 49919 / 49920 | Resource or request limits |

Non-transient errors (constraint violations, syntax errors) must **not** be retried.

## Logging

Every retry attempt must log:
- Operation description
- Attempt number and max
- SQL error number
- Delay before next attempt

This turns silent connection drops into visible, diagnosable events.
Use structured Serilog properties (not string interpolation) for log messages.
