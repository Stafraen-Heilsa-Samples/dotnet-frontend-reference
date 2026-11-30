# Code Quality Analyzers

All projects inherit analyzer configuration from `Directory.Build.props`.

## Required Analyzers
- `Microsoft.CodeAnalysis.NetAnalyzers`
- `SonarAnalyzer.CSharp`
- `StyleCop.Analyzers`
- `StyleCop.CSharp.Async.Rules`

## Build Configuration
- `TreatWarningsAsErrors: true` in both Debug and Release
- `GenerateDocumentationFile: true`
- `EmitCompilerGeneratedFiles: true` (for source generators like HxTargets)
- Ruleset: `global.ruleset` at solution root
- StyleCop config: `stylecop.json` at solution root
- Using directives: `outsideNamespace` placement

## Rules
- All public classes, enums, interfaces, functions, properties must have XML documentation
- Comments describe why, not how
- Code style must match existing solution conventions
- Test projects are exempt from TreatWarningsAsErrors
