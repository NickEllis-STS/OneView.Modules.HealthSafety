using Microsoft.Extensions.Logging;
using OneView.Modules.HealthSafety.Core.Enums;
using OneView.Modules.HealthSafety.Core.Interfaces;

namespace OneView.Modules.HealthSafety.Infrastructure.Services;

/// <summary>
/// Variant configuration service - determines which features are available
/// </summary>
public class VariantService : IVariantService
{
    private readonly ILogger<VariantService> _logger;
    private HealthSafetyVariant _currentVariant = HealthSafetyVariant.CommercialOffice; // Default

    public VariantService(ILogger<VariantService> logger)
    {
        _logger = logger;
    }

    public Task<HealthSafetyVariant> GetTenantVariantAsync(CancellationToken cancellationToken = default)
    {
        // TODO: Get from tenant settings/configuration
        return Task.FromResult(_currentVariant);
    }

    public async Task<bool> IsFeatureAvailableAsync(string featureName, CancellationToken cancellationToken = default)
    {
        var variant = await GetTenantVariantAsync(cancellationToken);

        return featureName.ToLowerInvariant() switch
        {
            // Commercial/Office only features
            "dse" => variant == HealthSafetyVariant.CommercialOffice,
            "dse_assessment" => variant == HealthSafetyVariant.CommercialOffice,
            "workplace_comfort" => variant == HealthSafetyVariant.CommercialOffice,

            // Farming & Food Production only features
            "coshh" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "coshh_assessment" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "hazardous_substances" => variant == HealthSafetyVariant.FarmingFoodProduction,
            
            "equipment" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "puwer" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "loler" => variant == HealthSafetyVariant.FarmingFoodProduction,
            
            "haccp" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "ccp" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "critical_control_points" => variant == HealthSafetyVariant.FarmingFoodProduction,
            
            "temperature_monitoring" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "allergen_management" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "pest_control" => variant == HealthSafetyVariant.FarmingFoodProduction,
            "contractor_management" => variant == HealthSafetyVariant.FarmingFoodProduction,

            // Core features available to both variants
            "risk_assessment" => true,
            "incident" => true,
            "incident_reporting" => true,
            "riddor" => true,
            "training" => true,
            "inspection" => true,
            "first_aid" => true,
            "emergency_procedures" => true,
            "fire_drill" => true,
            "lone_worker" => true, // Available in both but more common in Farming

            _ => false
        };
    }

    public Task SetTenantVariantAsync(HealthSafetyVariant variant, CancellationToken cancellationToken = default)
    {
        // TODO: Save to tenant settings/configuration
        _currentVariant = variant;
        _logger.LogInformation("Health & Safety variant set to {Variant}", variant);
        return Task.CompletedTask;
    }
}
