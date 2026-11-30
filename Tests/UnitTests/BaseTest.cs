using Microsoft.Extensions.Logging;
using Moq;

namespace Directorate.Health.AuthorizationUI.Tests.UnitTests;

public abstract class BaseTest
{
    /// <summary>
    /// Creates a completely disabled logger factory
    /// </summary>
    /// <returns></returns>
    protected Mock<ILoggerFactory> SetupLoggerFactoryWithDisabledLoggers()
    {
        var mockLoggerFactory = new Mock<ILoggerFactory>();
        mockLoggerFactory.Setup(x => x.CreateLogger(It.IsAny<string>())).Returns(SetupDisabledLogger().Object);

        return mockLoggerFactory;
    }

    /// <summary>
    /// Returns a mocked logger that is completely disabled
    /// </summary>
    /// <returns></returns>
    protected Mock<ILogger> SetupDisabledLogger()
    {
        var mockLogger = new Mock<ILogger>();
        mockLogger.Setup(x => x.IsEnabled(It.IsAny<LogLevel>())).Returns(false);

        return mockLogger;
    }
}
