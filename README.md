# OneView Health & Safety Module

Enterprise health and safety management module for OneView Framework, targeting UK SMEs with sector-specific variants.

## Overview

The Health & Safety module provides comprehensive H&S management with two sector-specific variants:

- **Commercial/Office** - Professional services, retail, hospitality, light industry
- **Farming & Food Production** - Agriculture, food manufacturing, food processing, catering

## Features

### Core Features (Both Variants)

- Risk assessment management with 5x5 risk matrix
- Incident & accident reporting with RIDDOR integration
- Training records and certification management
- Document management and policy library
- Inspection & audit management
- First aid management
- Action tracking with accountability
- Emergency procedures

### Commercial/Office Variant

- DSE (Display Screen Equipment) assessments
- Workplace comfort monitoring
- Lone worker management
- Office-specific risk templates

### Farming & Food Production Variant

- COSHH (Control of Substances Hazardous to Health) management
- Machinery & equipment safety (PUWER/LOLER)
- Food safety & HACCP critical control points
- Temperature monitoring with alerting
- Allergen management
- Pest control tracking
- Noise & vibration assessment
- Enhanced PPE management
- Contractor management with permits to work

## Architecture

### Clean Architecture Pattern

```
HealthSafety.API          → Presentation (Controllers, Module Registration)
    ↓ depends on
HealthSafety.Infrastructure → Data (DbContext, Services)
    ↓ depends on
HealthSafety.Core         → Domain (Entities, Interfaces, DTOs)
```

### Technology Stack

- **.NET 8** - ASP.NET Core Web API
- **Entity Framework Core 8** - ORM with PostgreSQL
- **PostgreSQL 15+** - Primary database
- **React 18 + TypeScript** - Frontend
- **Ant Design 5** - UI components

## Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL 15+
- Node.js 18+ (for frontend)
- OneView Framework (core)

### Installation

1. Clone the repository
2. Update connection strings in `appsettings.json`
3. Run migrations: `dotnet ef database update --project src/HealthSafety.Infrastructure --startup-project src/HealthSafety.API`
4. Run the API: `dotnet run --project src/HealthSafety.API`
5. Install frontend dependencies: `cd client && npm install`
6. Run frontend: `npm run dev`

## Configuration

### Variant Selection

Set the variant at tenant onboarding in system settings:

```json
{
  "HealthSafetyVariant": "CommercialOffice" // or "FarmingFoodProduction"
}
```

### Permissions

```
healthsafety.read                   # View H&S data
healthsafety.create                 # Create records
healthsafety.update                 # Update records
healthsafety.delete                 # Delete records
healthsafety.approve                # Approve risk assessments
healthsafety.incidents.riddor       # Manage RIDDOR reporting
healthsafety.manage                 # Full admin access

# Variant-specific
healthsafety.coshh.manage
healthsafety.haccp.manage
healthsafety.equipment.manage
```

## Integration

### Internal Integrations

- **Core** - User accounts, departments, organizational structure
- **Documents** - Policy storage and certificate management
- **Tasks** - Action tracking and follow-up
- **Calendar** - Training schedules and review dates
- **Notifications** - Alerts and reminders
- **Assets** - Equipment register (if available)
- **HR** - Employee data and training matrix

### External Integrations (Future)

- HSE RIDDOR Online - Direct incident reporting
- Temperature monitoring hardware - Automated data capture
- Access control systems - Contractor sign-in/out

## Mobile Support

Optimized for mobile/tablet use:

- Offline-capable incident reporting
- Photo capture with automatic timestamping
- QR code scanning for equipment identification
- Large touch targets for gloved hands
- Voice notes for descriptions

## Documentation

See `/docs` folder for:

- Entity relationship diagrams
- API documentation
- User guides
- Regulatory compliance mapping

## License

Proprietary - OneView Framework

## Support

For support, contact the OneView development team.
