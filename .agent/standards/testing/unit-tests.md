# Unit Testing

## Framework
- xUnit, FluentAssertions, Moq, Coverlet

## Test Focus
- Business logic in Managers layer
- Validators in Services layer
- Provider implementations in Core
- Target: 65% coverage of critical codepaths

## Project Configuration
```xml
<IsTestProject>true</IsTestProject>
```

## Rules
- Use FluentAssertions over native Assert
- Mock all external dependencies
- Test Managers for business logic correctness
- Never modify tests to make them pass unless explicitly asked
