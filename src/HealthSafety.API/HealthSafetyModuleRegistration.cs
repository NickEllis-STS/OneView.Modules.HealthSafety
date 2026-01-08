using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OneView.Modules.HealthSafety.Core.Interfaces;
using OneView.Modules.HealthSafety.Infrastructure.Data;
using OneView.Modules.HealthSafety.Infrastructure.Services;

namespace OneView.Modules.HealthSafety.API;

/// <summary>
/// Health & Safety Module registration and configuration
/// </summary>
public static class HealthSafetyModuleRegistration
{
    /// <summary>
    /// Add Health & Safety module services to the DI container
    /// </summary>
    public static IServiceCollection AddHealthSafetyModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<HealthSafetyDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly("HealthSafety.Infrastructure")
            )
        );

        // Register services
        services.AddScoped<IRiskAssessmentService, RiskAssessmentService>();
        services.AddScoped<IIncidentService, IncidentService>();
        services.AddScoped<IVariantService, VariantService>();
        
        // TODO: Register additional services as they are implemented
        // services.AddScoped<ITrainingService, TrainingService>();
        // services.AddScoped<IInspectionService, InspectionService>();
        // services.AddScoped<IFirstAidService, FirstAidService>();
        // services.AddScoped<IDashboardService, DashboardService>();
        // services.AddScoped<ICoshhService, CoshhService>();
        // services.AddScoped<IEquipmentService, EquipmentService>();
        // services.AddScoped<IHaccpService, HaccpService>();
        // services.AddScoped<ITemperatureMonitoringService, TemperatureMonitoringService>();
        // services.AddScoped<IDseAssessmentService, DseAssessmentService>();

        return services;
    }

    /// <summary>
    /// Add Health & Safety module authorization policies
    /// </summary>
    public static IServiceCollection AddHealthSafetyModuleAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            // Core permissions (both variants)
            options.AddPolicy("RequireHealthSafetyReadPermission",
                policy => policy.RequireClaim("permission", "healthsafety.read"));
            options.AddPolicy("RequireHealthSafetyCreatePermission",
                policy => policy.RequireClaim("permission", "healthsafety.create"));
            options.AddPolicy("RequireHealthSafetyUpdatePermission",
                policy => policy.RequireClaim("permission", "healthsafety.update"));
            options.AddPolicy("RequireHealthSafetyDeletePermission",
                policy => policy.RequireClaim("permission", "healthsafety.delete"));
            options.AddPolicy("RequireHealthSafetyApprovePermission",
                policy => policy.RequireClaim("permission", "healthsafety.approve"));
            options.AddPolicy("RequireHealthSafetyManagePermission",
                policy => policy.RequireClaim("permission", "healthsafety.manage"));

            // RIDDOR permissions
            options.AddPolicy("RequireHealthSafetyRiddorPermission",
                policy => policy.RequireClaim("permission", "healthsafety.incidents.riddor"));

            // Variant-specific permissions - COSHH (Farming & Food Production)
            options.AddPolicy("RequireHealthSafetyCoshhReadPermission",
                policy => policy.RequireClaim("permission", "healthsafety.coshh.read"));
            options.AddPolicy("RequireHealthSafetyCoshhManagePermission",
                policy => policy.RequireClaim("permission", "healthsafety.coshh.manage"));

            // Variant-specific permissions - HACCP (Farming & Food Production)
            options.AddPolicy("RequireHealthSafetyHaccpReadPermission",
                policy => policy.RequireClaim("permission", "healthsafety.haccp.read"));
            options.AddPolicy("RequireHealthSafetyHaccpManagePermission",
                policy => policy.RequireClaim("permission", "healthsafety.haccp.manage"));

            // Variant-specific permissions - Equipment (Farming & Food Production)
            options.AddPolicy("RequireHealthSafetyEquipmentReadPermission",
                policy => policy.RequireClaim("permission", "healthsafety.equipment.read"));
            options.AddPolicy("RequireHealthSafetyEquipmentManagePermission",
                policy => policy.RequireClaim("permission", "healthsafety.equipment.manage"));
        });

        return services;
    }
}
