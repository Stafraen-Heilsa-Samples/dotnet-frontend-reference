# Unit Testing

## Framework
- xUnit, FluentAssertions, Moq, Coverlet

## Test Focus
- Business logic in Managers layer
- Validators in Services layer
- Provider implementations in Core

## Coverage
Þróunarhandbók 6. útg., kafli 13.2.1 and 13.2.2 (defaults also in Viðaukar 15.6):
- Coverage on new code in a PR: >= 80%
- Total coverage of the solution: >= 65%, and it must not decrease between releases
- Every main path of a service function: at least one test for normal behaviour and one for error handling
- Enforced by the buyer's SonarCloud quality gate: a PR that misses either threshold is rejected automatically
- Excluding code needs a written justification in the code, e.g. `[ExcludeFromCodeCoverage(Justification = "...")]`, and buyer approval (kafli 13.2.2; Viðaukar 11.1). Never exclude code to reach a threshold

## Project Configuration
```xml
<IsTestProject>true</IsTestProject>
```

## Rules
- Use FluentAssertions over native Assert
- Mock all external dependencies
- Test Managers for business logic correctness
- Never modify tests to make them pass unless explicitly asked
