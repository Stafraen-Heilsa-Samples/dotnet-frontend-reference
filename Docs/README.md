# Docs - Project Documentation

This folder contains project-specific documentation that supplements the code and README files throughout the repository. In the Onion Architecture, documentation is an external concern that helps developers understand the system's design, configuration, and operational requirements.

## Place in Onion Architecture

The Docs folder sits outside the Onion Architecture rings as an external concern. It provides supplementary documentation that helps developers understand:

- System architecture and design decisions
- Configuration and setup instructions
- Operational procedures and troubleshooting guides
- Integration points with external systems

## Relationship to Other Layers

The Docs folder has no code dependencies on any layer. It provides documentation that may reference any layer of the application:

- **Architecture diagrams** showing the relationship between layers
- **Configuration guides** for the Clients layer
- **API documentation** for Repositories integrations
- **Business rules documentation** for the Managers layer

## Structure

The Docs folder should be organized by documentation type:

```
Docs/
├── README.md                    # This file - documentation overview
├── architecture.md              # System architecture overview
├── configuration.md             # Configuration guide
├── deployment.md                # Deployment procedures
├── troubleshooting.md           # Common issues and solutions
└── img/                         # Images and diagrams
    ├── architecture-diagram.png
    └── deployment-flow.png
```

## Recommended Documentation

### Architecture Documentation

Document the overall system architecture including:

- High-level architecture diagram showing the Onion layers
- Component diagram showing the relationship between projects
- Sequence diagrams for key workflows (authentication, data flow)
- Integration points with external systems (Island.is, backend APIs)

### Configuration Documentation

Document configuration requirements including:

- Required appsettings.json sections and their purpose
- Environment variables and their effects
- Vault secrets that must be configured
- Feature flags and their behavior

### Deployment Documentation

Document deployment procedures including:

- Prerequisites for deployment
- Environment-specific configuration
- Kubernetes manifest customization
- Health check verification procedures

### Troubleshooting Documentation

Document common issues and solutions including:

- Authentication failures and resolution steps
- Backend API connectivity issues
- Logging and monitoring guidance
- Performance troubleshooting

## Do's and Don'ts

### Do's

- Keep documentation up to date with code changes
- Use diagrams to illustrate complex concepts
- Include examples and code snippets where helpful
- Document configuration options with their default values
- Provide troubleshooting guides for common issues
- Use Markdown for consistent formatting

### Don'ts

- Don't duplicate information that belongs in code comments
- Don't include sensitive information (secrets, credentials)
- Don't let documentation become stale; update it with code changes
- Don't create documentation that is too verbose; be concise
- Don't forget to include images in the img/ subfolder
