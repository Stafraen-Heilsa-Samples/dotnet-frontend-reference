# Authorization UI Web - Developer Documentation

This documentation provides a comprehensive overview of the Authorization UI Web application, designed to help developers and technical staff quickly understand the solution architecture, code organization, and development practices. The documentation is organized into focused sections that can be read independently or as a complete guide.

## Overview

Authorization UI Web is a web-based administrative interface for managing authorization and API keys within the Icelandic Directorate of Health's application ecosystem. It serves system administrators and authorized personnel who need to manage users, configure authorization, and administer API keys.

The application acts as a client interface to an external Authorization Service API (auth-service), abstracting the complexity of authorization management behind an intuitive, HTMX-enhanced user interface. Authentication is handled via Island.is, Iceland's national identity provider, ensuring secure access using the country's established digital identity infrastructure.

## How the Application Works

The application follows a layered architecture where each layer has a specific responsibility. Understanding how these layers work together is essential for contributing to the codebase.

![Architecture Layers](img/architecture-layers.png)

### Request Flow Example: Editing a User

When a user clicks "Edit" on a user row, the following flow occurs:

![Request Flow](img/request-flow-user-edit.png)

1. The browser sends an HTMX request with `hx-get="/Authorization/ViewUser?handler=EditPartial&id=123"`
2. The Razor Page handler (`ViewUser.cshtml.cs`) receives the request and calls `IUserManager.GetUserAsync(id)`
3. The `UserManager` delegates to `IUserApiAccess.GetUserAsync(id)`
4. The `UserApiAccess` makes an HTTP GET request to `auth-service` at `/api/authorizations/users/{id}`
5. The response flows back up through the layers
6. The Razor Page returns the `_EditUser.cshtml` partial, which HTMX swaps into the page

This pattern repeats for all CRUD operations across the application. The key insight is that the UI layer never directly communicates with the backend API - it always goes through the Managers layer, which can enforce business rules and coordinate multiple data access calls.

### Authentication Flow

The application uses Island.is for authentication via OpenID Connect with token exchange:

![Authentication Flow](img/authentication-flow.png)

The key difference from standard OpenID Connect is the **token exchange** step. After receiving the Island.is token, the application exchanges it with `auth-service` for a long-lived JWT containing application-specific roles and the `Authorized.AuthorizationWebUI` claim. This claim is required by the fallback authorization policy to access any protected page.

## Technology Stack

The application is built on ASP.NET Core 10.0 with Razor Pages and uses HTMX for dynamic UI interactions. Key technologies include:

- **ASP.NET Core 10.0** with Razor Pages for server-side rendering ([Official Docs](https://learn.microsoft.com/aspnet/core/razor-pages))
- **Razor Class Libraries (RCLs)** for modular UI components ([Official Docs](https://learn.microsoft.com/aspnet/core/razor-pages/ui-class))
- **HTMX** for dynamic UI updates without full page reloads ([HTMX Docs](https://htmx.org/docs/))
- **IHttpClientFactory** for efficient HTTP client management ([Official Docs](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests))
- **FluentValidation** for input validation
- **Serilog** for structured logging
- **Prometheus** for metrics collection
- **Kubernetes** deployment via ArgoCD GitOps

## Internal Libraries

The application relies on several internal `Directorate.Health.Library.*` NuGet packages that standardize common patterns across the organization. Understanding these libraries is crucial for working with the codebase:

| Package | Purpose | Used For |
|---------|---------|----------|
| `Library.IslandIsAuthentication` | Island.is OpenID Connect integration | Authentication with token exchange |
| `Library.AspRclExtensions` | HTMX middleware and helpers | `HtmxAuthenticationMiddleware`, `HtmxCompatibleExceptionHandler` |
| `Library.HttpExtensions` | HTTP client extensions | `EnsureSuccessAsync()`, `AddRetryHandling()` |
| `Library.AspMiddleware` | ASP.NET middleware helpers | `AddHttpClientWithPropagation()` |
| `Library.HealthChecks` | Health check standardization | `/system/alive`, `/system/ready` endpoints |
| `Library.Prometheus` | Prometheus metrics | `/system/metrics` endpoint |
| `Library.Serilog` | Serilog configuration | Structured logging with ECS format |

## Key Capabilities

The application provides user management capabilities including creating and maintaining user accounts with associated roles, applications, and institutional affiliations. It offers authorization configuration for defining and assigning roles, applications, and institutions that control access across the organization's systems. Additionally, it supports API key administration for generating and managing programmatic access credentials for system-to-system integrations, including their scopes and settings.

## Documentation Sections

### Architecture and Design

The [Architecture](ARCHITECTURE.md) document describes the high-level architecture, layered design, and how components interact with each other. It includes detailed explanations of standard .NET patterns used and where the solution deviates from typical practices.

### Project Structure

The [Project Structure](PROJECT-STRUCTURE.md) document provides a breakdown of the directory structure, explaining how the organization supports the layered architecture.

### UI Layer

The [UI Layer](UI-LAYER.md) document covers the Razor Pages implementation, HTMX integration patterns, view models, and localization support. This includes detailed HTMX documentation with links to external resources.

### Business Logic Layer

The [Business Logic](BUSINESS-LOGIC.md) document explains the Managers layer, which encapsulates business rules and orchestrates data access operations.

### Data Access Layer

The [Data Access](DATA-ACCESS.md) document describes the HTTP client implementations for communicating with the external Authorization Service API, including the retry handling and error management patterns.

### Configuration and Infrastructure

The [Configuration](CONFIGURATION.md) document covers application configuration, dependency injection setup, and infrastructure components like health checks and metrics.

### CI/CD and Deployment

The [CI/CD and Deployment](CICD-DEPLOYMENT.md) document explains the GitHub Actions workflows, Docker image creation, and ArgoCD deployment process.

### Development Guide

The [Development Guide](DEVELOPMENT-GUIDE.md) provides practical information for setting up a local development environment, running the application, and following development best practices.

### Backend Integration

The [Backend Integration](BACKEND-INTEGRATION.md) document details the integration with the auth-service backend, including API endpoints, data contracts, and communication patterns.

### Glossary

The [Glossary](GLOSSARY.md) provides definitions of codebase-specific terms, component names, and technical concepts used throughout the application.

## Quick Start

For developers new to the project, we recommend reading the documentation in the following order:

1. Start with the [Architecture](ARCHITECTURE.md) document to understand the overall system design and how layers work together
2. Read the [UI Layer](UI-LAYER.md) document to understand the HTMX integration patterns
3. Review the [Backend Integration](BACKEND-INTEGRATION.md) to understand how the UI communicates with the backend
4. Follow the [Development Guide](DEVELOPMENT-GUIDE.md) to set up your local environment
5. Explore the layer-specific documentation (Business Logic, Data Access) based on your area of work

## Additional Resources

For questions or issues not covered in this documentation, consult the following resources:

- The main README.md file in the repository root for basic project information
- The backend Authorization Service repository (internal) for backend API documentation
- The `Directorate.Health.Library.*` packages published on the Stafraen-Heilsa NuGet feed for shared infrastructure components
- [ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core) for standard .NET patterns
- [HTMX Documentation](https://htmx.org/docs/) for HTMX-specific patterns
