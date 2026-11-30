#!/usr/bin/env python3
"""Generate architecture diagrams for the Authorization UI Web documentation."""

import matplotlib.pyplot as plt
import matplotlib.patches as mpatches
from matplotlib.patches import FancyBboxPatch, FancyArrowPatch
import numpy as np

def create_layered_architecture_diagram():
    """Create the main layered architecture diagram."""
    fig, ax = plt.subplots(1, 1, figsize=(14, 10))
    ax.set_xlim(0, 14)
    ax.set_ylim(0, 10)
    ax.axis('off')
    
    # Colors
    colors = {
        'presentation': '#4A90D9',
        'ui': '#5BA55B',
        'business': '#E6A23C',
        'data': '#F56C6C',
        'external': '#909399',
        'arrow': '#303133'
    }
    
    # Title
    ax.text(7, 9.5, 'Authorization UI Web - Layered Architecture', 
            fontsize=16, fontweight='bold', ha='center', va='center')
    
    # Presentation Layer (Main Application)
    rect = FancyBboxPatch((1, 7.5), 12, 1.2, boxstyle="round,pad=0.05", 
                          facecolor=colors['presentation'], edgecolor='black', linewidth=2, alpha=0.8)
    ax.add_patch(rect)
    ax.text(7, 8.1, 'AuthorizationWebClient (ASP.NET Core 10.0 Web Host)', 
            fontsize=11, fontweight='bold', ha='center', va='center', color='white')
    ax.text(7, 7.7, 'Program.cs | Middleware Pipeline | Authentication | Exception Handling', 
            fontsize=9, ha='center', va='center', color='white')
    
    # UI Layer (Razor Class Libraries)
    for i, (name, desc) in enumerate([
        ('AuthorizationPages', 'Users, Roles,\nApplications, Institutions'),
        ('ApikeysPages', 'API Keys,\nScopes, Settings'),
        ('PagesShared', 'Layouts,\nCommon Components')
    ]):
        x = 2 + i * 4
        rect = FancyBboxPatch((x, 5.5), 3.5, 1.5, boxstyle="round,pad=0.05",
                              facecolor=colors['ui'], edgecolor='black', linewidth=2, alpha=0.8)
        ax.add_patch(rect)
        ax.text(x + 1.75, 6.5, name, fontsize=10, fontweight='bold', ha='center', va='center', color='white')
        ax.text(x + 1.75, 5.9, desc, fontsize=8, ha='center', va='center', color='white')
    
    ax.text(0.5, 6.25, 'UI Layer\n(Razor + HTMX)', fontsize=9, ha='center', va='center', 
            fontweight='bold', rotation=90)
    
    # Business Logic Layer (Managers)
    for i, (name, desc) in enumerate([
        ('AuthManager', 'IUserManager, IRoleManager\nIApplicationManager, IInstitutionManager'),
        ('ApikeyManager', 'IApikeySearchManager, IApikeyEditorManager\nIApikeyScopeManager, IApikeySettingManager')
    ]):
        x = 2.5 + i * 5
        rect = FancyBboxPatch((x, 3.5), 4.5, 1.5, boxstyle="round,pad=0.05",
                              facecolor=colors['business'], edgecolor='black', linewidth=2, alpha=0.8)
        ax.add_patch(rect)
        ax.text(x + 2.25, 4.5, name, fontsize=10, fontweight='bold', ha='center', va='center', color='white')
        ax.text(x + 2.25, 3.9, desc, fontsize=7, ha='center', va='center', color='white')
    
    ax.text(0.5, 4.25, 'Business\nLogic Layer', fontsize=9, ha='center', va='center', 
            fontweight='bold', rotation=90)
    
    # Data Access Layer
    rect = FancyBboxPatch((3, 1.5), 8, 1.5, boxstyle="round,pad=0.05",
                          facecolor=colors['data'], edgecolor='black', linewidth=2, alpha=0.8)
    ax.add_patch(rect)
    ax.text(7, 2.5, 'AuthorizationServiceApiAccess (HTTP Client Layer)', 
            fontsize=10, fontweight='bold', ha='center', va='center', color='white')
    ax.text(7, 1.9, 'IUserApiAccess | IRoleApiAccess | IApikeyApiAccess | IApikeyScopeApiAccess | ...', 
            fontsize=8, ha='center', va='center', color='white')
    
    ax.text(0.5, 2.25, 'Data Access\nLayer', fontsize=9, ha='center', va='center', 
            fontweight='bold', rotation=90)
    
    # External Service
    rect = FancyBboxPatch((4.5, -0.3), 5, 1, boxstyle="round,pad=0.05",
                          facecolor=colors['external'], edgecolor='black', linewidth=2, alpha=0.8)
    ax.add_patch(rect)
    ax.text(7, 0.2, 'Authorization Service API (auth-service)', 
            fontsize=10, fontweight='bold', ha='center', va='center', color='white')
    
    # Arrows
    arrow_style = "Simple, tail_width=0.5, head_width=4, head_length=8"
    
    # From Presentation to UI
    ax.annotate('', xy=(7, 7.0), xytext=(7, 7.5),
                arrowprops=dict(arrowstyle='->', color=colors['arrow'], lw=2))
    
    # From UI to Business Logic
    ax.annotate('', xy=(4.75, 5.0), xytext=(4.75, 5.5),
                arrowprops=dict(arrowstyle='->', color=colors['arrow'], lw=2))
    ax.annotate('', xy=(9.25, 5.0), xytext=(9.25, 5.5),
                arrowprops=dict(arrowstyle='->', color=colors['arrow'], lw=2))
    
    # From Business Logic to Data Access
    ax.annotate('', xy=(7, 3.0), xytext=(7, 3.5),
                arrowprops=dict(arrowstyle='->', color=colors['arrow'], lw=2))
    
    # From Data Access to External
    ax.annotate('', xy=(7, 0.7), xytext=(7, 1.5),
                arrowprops=dict(arrowstyle='->', color=colors['arrow'], lw=2))
    ax.text(7.5, 1.1, 'HTTP/HTTPS', fontsize=8, ha='left', va='center', style='italic')
    
    plt.tight_layout()
    plt.savefig('/home/ubuntu/repos/authorization-ui-web/Docs/img/architecture-layers.png', 
                dpi=150, bbox_inches='tight', facecolor='white', edgecolor='none')
    plt.close()
    print("Created: architecture-layers.png")


def create_request_flow_diagram():
    """Create a diagram showing the request flow for a user edit operation."""
    fig, ax = plt.subplots(1, 1, figsize=(14, 8))
    ax.set_xlim(0, 14)
    ax.set_ylim(0, 8)
    ax.axis('off')
    
    colors = {
        'browser': '#67C23A',
        'ui': '#409EFF',
        'manager': '#E6A23C',
        'dataaccess': '#F56C6C',
        'backend': '#909399'
    }
    
    # Title
    ax.text(7, 7.5, 'Request Flow: User Edit Operation', 
            fontsize=16, fontweight='bold', ha='center', va='center')
    
    # Components (vertical swimlanes)
    components = [
        ('Browser\n(HTMX)', 1.5, colors['browser']),
        ('Razor Page\n(ViewUser.cshtml)', 4, colors['ui']),
        ('UserManager', 7, colors['manager']),
        ('UserApiAccess', 10, colors['dataaccess']),
        ('auth-service', 12.5, colors['backend'])
    ]
    
    for name, x, color in components:
        rect = FancyBboxPatch((x-0.8, 6.5), 1.6, 0.8, boxstyle="round,pad=0.03",
                              facecolor=color, edgecolor='black', linewidth=1.5, alpha=0.9)
        ax.add_patch(rect)
        ax.text(x, 6.9, name, fontsize=8, fontweight='bold', ha='center', va='center', color='white')
        # Vertical line
        ax.plot([x, x], [0.5, 6.5], color=color, linewidth=2, linestyle='--', alpha=0.5)
    
    # Flow steps
    steps = [
        (1.5, 4, 5.8, "1. hx-get='/ViewUser?handler=EditPartial'", 'right'),
        (4, 7, 5.4, "2. GetUserAsync(id)", 'right'),
        (7, 10, 5.0, "3. GetUserAsync(id)", 'right'),
        (10, 12.5, 4.6, "4. GET /api/authorizations/users/{id}", 'right'),
        (12.5, 10, 4.2, "5. User JSON", 'left'),
        (10, 7, 3.8, "6. User object", 'left'),
        (7, 4, 3.4, "7. SelectedUserModel", 'left'),
        (4, 1.5, 3.0, "8. _EditUser.cshtml partial", 'left'),
        (1.5, 4, 2.4, "9. hx-post='/ViewUser?handler=Save'", 'right'),
        (4, 7, 2.0, "10. UpdateUserAsync(user)", 'right'),
        (7, 10, 1.6, "11. UpdateUserAsync(user)", 'right'),
        (10, 12.5, 1.2, "12. PUT /api/authorizations/users/{id}", 'right'),
        (12.5, 1.5, 0.8, "13. Updated User -> _DisplayUser.cshtml partial", 'left'),
    ]
    
    for x1, x2, y, label, direction in steps:
        if direction == 'right':
            ax.annotate('', xy=(x2-0.1, y), xytext=(x1+0.1, y),
                       arrowprops=dict(arrowstyle='->', color='#303133', lw=1.5))
            ax.text((x1+x2)/2, y+0.15, label, fontsize=7, ha='center', va='bottom')
        else:
            ax.annotate('', xy=(x1+0.1, y), xytext=(x2-0.1, y),
                       arrowprops=dict(arrowstyle='->', color='#303133', lw=1.5))
            ax.text((x1+x2)/2, y+0.15, label, fontsize=7, ha='center', va='bottom')
    
    plt.tight_layout()
    plt.savefig('/home/ubuntu/repos/authorization-ui-web/Docs/img/request-flow-user-edit.png', 
                dpi=150, bbox_inches='tight', facecolor='white', edgecolor='none')
    plt.close()
    print("Created: request-flow-user-edit.png")


def create_htmx_redirect_flow_diagram():
    """Create a diagram showing HTMX authentication redirect handling."""
    fig, ax = plt.subplots(1, 1, figsize=(12, 7))
    ax.set_xlim(0, 12)
    ax.set_ylim(0, 7)
    ax.axis('off')
    
    colors = {
        'browser': '#67C23A',
        'middleware': '#409EFF',
        'auth': '#E6A23C',
        'islandis': '#F56C6C'
    }
    
    # Title
    ax.text(6, 6.5, 'HTMX Authentication Redirect Flow', 
            fontsize=16, fontweight='bold', ha='center', va='center')
    
    # Components
    components = [
        ('Browser\n(HTMX)', 1.5, colors['browser']),
        ('HtmxAuthentication\nMiddleware', 4.5, colors['middleware']),
        ('ASP.NET Auth', 7.5, colors['auth']),
        ('Island.is', 10.5, colors['islandis'])
    ]
    
    for name, x, color in components:
        rect = FancyBboxPatch((x-1, 5.5), 2, 0.8, boxstyle="round,pad=0.03",
                              facecolor=color, edgecolor='black', linewidth=1.5, alpha=0.9)
        ax.add_patch(rect)
        ax.text(x, 5.9, name, fontsize=8, fontweight='bold', ha='center', va='center', color='white')
        ax.plot([x, x], [0.5, 5.5], color=color, linewidth=2, linestyle='--', alpha=0.5)
    
    # Flow
    steps = [
        (1.5, 4.5, 4.8, "1. HTMX request (HX-Request: true)", 'right'),
        (4.5, 7.5, 4.3, "2. Forward request", 'right'),
        (7.5, 4.5, 3.8, "3. 302 Redirect to Island.is", 'left'),
        (4.5, 4.5, 3.3, "4. Intercept 302, convert to:", 'center'),
        (4.5, 1.5, 2.8, "5. 204 + HX-Redirect header", 'left'),
        (1.5, 1.5, 2.3, "6. HTMX triggers full page redirect", 'center'),
        (1.5, 10.5, 1.8, "7. Full page navigation to Island.is", 'right'),
        (10.5, 1.5, 1.3, "8. After login, redirect back to app", 'left'),
    ]
    
    for x1, x2, y, label, direction in steps:
        if direction == 'right':
            ax.annotate('', xy=(x2-0.2, y), xytext=(x1+0.2, y),
                       arrowprops=dict(arrowstyle='->', color='#303133', lw=1.5))
            ax.text((x1+x2)/2, y+0.12, label, fontsize=8, ha='center', va='bottom')
        elif direction == 'left':
            ax.annotate('', xy=(x1+0.2, y), xytext=(x2-0.2, y),
                       arrowprops=dict(arrowstyle='->', color='#303133', lw=1.5))
            ax.text((x1+x2)/2, y+0.12, label, fontsize=8, ha='center', va='bottom')
        else:
            ax.text(x1, y, label, fontsize=8, ha='center', va='center', 
                   bbox=dict(boxstyle='round', facecolor='wheat', alpha=0.5))
    
    # Explanation box
    explanation = """Why this matters:
Without this middleware, a 302 redirect during an HTMX 
partial request would render the Island.is login page 
inside the partial element, breaking the UI.

The middleware converts 302 to 204 + HX-Redirect header,
which tells HTMX to do a full page navigation instead."""
    
    rect = FancyBboxPatch((0.3, 0.1), 5, 1.0, boxstyle="round,pad=0.05",
                          facecolor='#FDF6EC', edgecolor='#E6A23C', linewidth=1)
    ax.add_patch(rect)
    ax.text(0.5, 0.6, explanation, fontsize=7, ha='left', va='center', family='monospace')
    
    plt.tight_layout()
    plt.savefig('/home/ubuntu/repos/authorization-ui-web/Docs/img/htmx-auth-redirect-flow.png', 
                dpi=150, bbox_inches='tight', facecolor='white', edgecolor='none')
    plt.close()
    print("Created: htmx-auth-redirect-flow.png")


def create_authentication_flow_diagram():
    """Create a diagram showing the Island.is authentication flow."""
    fig, ax = plt.subplots(1, 1, figsize=(14, 8))
    ax.set_xlim(0, 14)
    ax.set_ylim(0, 8)
    ax.axis('off')
    
    colors = {
        'user': '#67C23A',
        'app': '#409EFF',
        'islandis': '#F56C6C',
        'authservice': '#E6A23C'
    }
    
    # Title
    ax.text(7, 7.5, 'Island.is Authentication with Token Exchange', 
            fontsize=16, fontweight='bold', ha='center', va='center')
    
    # Components
    components = [
        ('User/Browser', 1.5, colors['user']),
        ('Authorization\nUI Web', 5, colors['app']),
        ('Island.is\n(Identity Provider)', 9, colors['islandis']),
        ('auth-service\n(Token Exchange)', 12.5, colors['authservice'])
    ]
    
    for name, x, color in components:
        rect = FancyBboxPatch((x-1.2, 6.3), 2.4, 0.9, boxstyle="round,pad=0.03",
                              facecolor=color, edgecolor='black', linewidth=1.5, alpha=0.9)
        ax.add_patch(rect)
        ax.text(x, 6.75, name, fontsize=9, fontweight='bold', ha='center', va='center', color='white')
        ax.plot([x, x], [0.5, 6.3], color=color, linewidth=2, linestyle='--', alpha=0.5)
    
    # Flow steps
    steps = [
        (1.5, 5, 5.8, "1. Access protected page", 'right'),
        (5, 9, 5.3, "2. Redirect to Island.is (OIDC)", 'right'),
        (9, 1.5, 4.8, "3. User authenticates with electronic ID", 'left'),
        (1.5, 9, 4.3, "4. Authorization code", 'right'),
        (9, 5, 3.8, "5. Exchange code for tokens", 'left'),
        (5, 12.5, 3.3, "6. Exchange Island.is token for EL JWT", 'right'),
        (12.5, 5, 2.8, "7. JWT with roles & claims", 'left'),
        (5, 5, 2.3, "8. Store in session cookie", 'center'),
        (5, 1.5, 1.8, "9. Redirect to original page", 'left'),
        (1.5, 5, 1.3, "10. Subsequent requests use cookie", 'right'),
    ]
    
    for x1, x2, y, label, direction in steps:
        if direction == 'right':
            ax.annotate('', xy=(x2-0.3, y), xytext=(x1+0.3, y),
                       arrowprops=dict(arrowstyle='->', color='#303133', lw=1.5))
            ax.text((x1+x2)/2, y+0.12, label, fontsize=8, ha='center', va='bottom')
        elif direction == 'left':
            ax.annotate('', xy=(x1+0.3, y), xytext=(x2-0.3, y),
                       arrowprops=dict(arrowstyle='->', color='#303133', lw=1.5))
            ax.text((x1+x2)/2, y+0.12, label, fontsize=8, ha='center', va='bottom')
        else:
            ax.text(x1, y, label, fontsize=8, ha='center', va='center',
                   bbox=dict(boxstyle='round', facecolor='wheat', alpha=0.5))
    
    # Key insight box
    insight = """Key: Token Exchange
The Island.is token is short-lived and contains basic identity.
The auth-service exchanges it for a long-lived JWT containing
application-specific roles and the 'Authorized.AuthorizationWebUI' claim."""
    
    rect = FancyBboxPatch((8.5, 0.2), 5, 0.9, boxstyle="round,pad=0.05",
                          facecolor='#F0F9EB', edgecolor='#67C23A', linewidth=1)
    ax.add_patch(rect)
    ax.text(8.7, 0.65, insight, fontsize=7, ha='left', va='center', family='monospace')
    
    plt.tight_layout()
    plt.savefig('/home/ubuntu/repos/authorization-ui-web/Docs/img/authentication-flow.png', 
                dpi=150, bbox_inches='tight', facecolor='white', edgecolor='none')
    plt.close()
    print("Created: authentication-flow.png")


def create_http_client_flow_diagram():
    """Create a diagram showing the HTTP client configuration and request flow."""
    fig, ax = plt.subplots(1, 1, figsize=(12, 6))
    ax.set_xlim(0, 12)
    ax.set_ylim(0, 6)
    ax.axis('off')
    
    # Title
    ax.text(6, 5.5, 'HTTP Client Configuration & Request Flow', 
            fontsize=14, fontweight='bold', ha='center', va='center')
    
    # Configuration chain
    configs = [
        ('AddHttpClientWithPropagation', 1.5, '#409EFF', 
         'Header propagation\nDNS cache (5 min)\nSocketsHttpHandler'),
        ('AddRetryHandling', 5, '#E6A23C',
         'Polly retry policy\nJittered backoff\n5 retries default'),
        ('EnsureSuccessAsync', 8.5, '#F56C6C',
         'Status code check\nProblemDetails parsing\nStructured errors'),
    ]
    
    for name, x, color, desc in configs:
        rect = FancyBboxPatch((x-1.3, 3.5), 2.6, 1.5, boxstyle="round,pad=0.05",
                              facecolor=color, edgecolor='black', linewidth=1.5, alpha=0.9)
        ax.add_patch(rect)
        ax.text(x, 4.6, name, fontsize=9, fontweight='bold', ha='center', va='center', color='white')
        ax.text(x, 3.9, desc, fontsize=7, ha='center', va='center', color='white')
    
    # Arrows between configs
    ax.annotate('', xy=(3.5, 4.25), xytext=(2.8, 4.25),
               arrowprops=dict(arrowstyle='->', color='#303133', lw=2))
    ax.annotate('', xy=(7, 4.25), xytext=(6.3, 4.25),
               arrowprops=dict(arrowstyle='->', color='#303133', lw=2))
    
    # Code example
    code = """// ServiceRegistry.cs
services.AddHttpClientWithPropagation(
    Constants.HttpClientName,
    (provider, client) => {
        client.BaseAddress = new Uri(config.BaseAddress);
        client.Timeout = TimeSpan.FromSeconds(config.TimeoutSec);
    })
    .AddRetryHandling();

// UserApiAccess.cs
var response = await client.GetAsync("api/users/{id}");
await response.EnsureSuccessAsync();  // Throws on error with details"""
    
    rect = FancyBboxPatch((0.5, 0.3), 11, 2.5, boxstyle="round,pad=0.05",
                          facecolor='#F5F7FA', edgecolor='#DCDFE6', linewidth=1)
    ax.add_patch(rect)
    ax.text(0.7, 1.55, code, fontsize=7, ha='left', va='center', family='monospace')
    
    plt.tight_layout()
    plt.savefig('/home/ubuntu/repos/authorization-ui-web/Docs/img/http-client-flow.png', 
                dpi=150, bbox_inches='tight', facecolor='white', edgecolor='none')
    plt.close()
    print("Created: http-client-flow.png")


if __name__ == '__main__':
    create_layered_architecture_diagram()
    create_request_flow_diagram()
    create_htmx_redirect_flow_diagram()
    create_authentication_flow_diagram()
    create_http_client_flow_diagram()
    print("\nAll diagrams generated successfully!")
