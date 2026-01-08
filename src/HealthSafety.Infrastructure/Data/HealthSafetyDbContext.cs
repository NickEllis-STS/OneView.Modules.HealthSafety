using Microsoft.EntityFrameworkCore;
using OneView.Modules.HealthSafety.Core.Entities;

namespace OneView.Modules.HealthSafety.Infrastructure.Data;

/// <summary>
/// Health & Safety module database context
/// </summary>
public class HealthSafetyDbContext : DbContext
{
    public HealthSafetyDbContext(DbContextOptions<HealthSafetyDbContext> options)
        : base(options)
    {
    }

    // Core entities (both variants)
    public DbSet<RiskAssessment> RiskAssessments => Set<RiskAssessment>();
    public DbSet<RiskAssessmentHazard> RiskAssessmentHazards => Set<RiskAssessmentHazard>();
    public DbSet<RiskAssessmentControl> RiskAssessmentControls => Set<RiskAssessmentControl>();
    
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<IncidentAction> IncidentActions => Set<IncidentAction>();
    
    public DbSet<TrainingType> TrainingTypes => Set<TrainingType>();
    public DbSet<TrainingRecord> TrainingRecords => Set<TrainingRecord>();
    
    public DbSet<FirstAider> FirstAiders => Set<FirstAider>();
    public DbSet<FirstAidKit> FirstAidKits => Set<FirstAidKit>();
    public DbSet<FirstAidKitInspection> FirstAidKitInspections => Set<FirstAidKitInspection>();
    public DbSet<FirstAidIncident> FirstAidIncidents => Set<FirstAidIncident>();
    
    public DbSet<Inspection> Inspections => Set<Inspection>();
    public DbSet<InspectionChecklistItem> InspectionChecklistItems => Set<InspectionChecklistItem>();
    public DbSet<InspectionFinding> InspectionFindings => Set<InspectionFinding>();
    public DbSet<InspectionTemplate> InspectionTemplates => Set<InspectionTemplate>();
    
    public DbSet<EmergencyProcedure> EmergencyProcedures => Set<EmergencyProcedure>();
    public DbSet<FireDrill> FireDrills => Set<FireDrill>();
    
    // Commercial/Office variant entities
    public DbSet<DseAssessment> DseAssessments => Set<DseAssessment>();
    public DbSet<DseAction> DseActions => Set<DseAction>();
    public DbSet<WorkplaceComfortIssue> WorkplaceComfortIssues => Set<WorkplaceComfortIssue>();
    public DbSet<LoneWorker> LoneWorkers => Set<LoneWorker>();
    public DbSet<LoneWorkerCheckIn> LoneWorkerCheckIns => Set<LoneWorkerCheckIn>();
    
    // Farming & Food Production variant entities
    public DbSet<HazardousSubstance> HazardousSubstances => Set<HazardousSubstance>();
    public DbSet<CoshhAssessment> CoshhAssessments => Set<CoshhAssessment>();
    
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<EquipmentInspection> EquipmentInspections => Set<EquipmentInspection>();
    public DbSet<EquipmentDefect> EquipmentDefects => Set<EquipmentDefect>();
    public DbSet<EquipmentMaintenanceRecord> EquipmentMaintenanceRecords => Set<EquipmentMaintenanceRecord>();
    
    public DbSet<HaccpCriticalControlPoint> HaccpCriticalControlPoints => Set<HaccpCriticalControlPoint>();
    public DbSet<CcpMonitoringRecord> CcpMonitoringRecords => Set<CcpMonitoringRecord>();
    
    public DbSet<TemperatureLog> TemperatureLogs => Set<TemperatureLog>();
    
    public DbSet<AllergenMatrix> AllergenMatrices => Set<AllergenMatrix>();
    public DbSet<AllergenIncident> AllergenIncidents => Set<AllergenIncident>();
    
    public DbSet<PestControlVisit> PestControlVisits => Set<PestControlVisit>();
    public DbSet<PestSighting> PestSightings => Set<PestSighting>();
    
    public DbSet<Contractor> Contractors => Set<Contractor>();
    public DbSet<ContractorVisit> ContractorVisits => Set<ContractorVisit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Set schema for all Health & Safety entities
        modelBuilder.HasDefaultSchema("healthsafety");

        // Configure relationships and indexes
        ConfigureRiskAssessments(modelBuilder);
        ConfigureIncidents(modelBuilder);
        ConfigureTraining(modelBuilder);
        ConfigureInspections(modelBuilder);
        ConfigureEquipment(modelBuilder);
        ConfigureHaccp(modelBuilder);
        ConfigureContractors(modelBuilder);

        // Global query filters for soft delete
        modelBuilder.Entity<RiskAssessment>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Incident>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<TrainingRecord>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Inspection>().HasQueryFilter(e => !e.IsDeleted);
        modelBuilder.Entity<Equipment>().HasQueryFilter(e => !e.IsDeleted);
    }

    private void ConfigureRiskAssessments(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RiskAssessment>(entity =>
        {
            entity.HasIndex(e => e.ReferenceNumber);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.NextReviewDate);
            entity.HasIndex(e => e.AssessorId);
            entity.HasIndex(e => e.DepartmentId);
            
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ReferenceNumber).HasMaxLength(50);
        });

        modelBuilder.Entity<RiskAssessmentHazard>(entity =>
        {
            entity.HasOne(h => h.RiskAssessment)
                .WithMany(r => r.Hazards)
                .HasForeignKey(h => h.RiskAssessmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RiskAssessmentControl>(entity =>
        {
            entity.HasOne(c => c.RiskAssessment)
                .WithMany(r => r.Controls)
                .HasForeignKey(c => c.RiskAssessmentId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => e.OwnerId);
            entity.HasIndex(e => e.DueDate);
        });
    }

    private void ConfigureIncidents(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Incident>(entity =>
        {
            entity.HasIndex(e => e.ReferenceNumber).IsUnique();
            entity.HasIndex(e => e.IncidentDate);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.IsRiddorReportable);
            entity.HasIndex(e => e.ReportedById);
            entity.HasIndex(e => e.DepartmentId);
            
            entity.Property(e => e.ReferenceNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Location).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<IncidentAction>(entity =>
        {
            entity.HasOne(a => a.Incident)
                .WithMany(i => i.Actions)
                .HasForeignKey(a => a.IncidentId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => e.AssignedToId);
            entity.HasIndex(e => e.DueDate);
        });
    }

    private void ConfigureTraining(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrainingType>(entity =>
        {
            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Code);
            entity.HasIndex(e => e.IsActive);
            
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Code).HasMaxLength(50);
        });

        modelBuilder.Entity<TrainingRecord>(entity =>
        {
            entity.HasOne(r => r.TrainingType)
                .WithMany(t => t.TrainingRecords)
                .HasForeignKey(r => r.TrainingTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.TrainingDate);
            entity.HasIndex(e => e.ExpiryDate);
            entity.HasIndex(e => new { e.UserId, e.TrainingTypeId });
        });

        modelBuilder.Entity<FirstAider>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.ExpiryDate);
            entity.HasIndex(e => e.IsActive);
        });

        modelBuilder.Entity<FirstAidKit>(entity =>
        {
            entity.HasIndex(e => e.Location);
            entity.HasIndex(e => e.NextInspectionDue);
        });

        modelBuilder.Entity<FirstAidKitInspection>(entity =>
        {
            entity.HasOne(i => i.FirstAidKit)
                .WithMany(k => k.Inspections)
                .HasForeignKey(i => i.FirstAidKitId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void ConfigureInspections(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Inspection>(entity =>
        {
            entity.HasIndex(e => e.ScheduledDate);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.InspectorId);
            entity.HasIndex(e => e.DepartmentId);
            
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<InspectionChecklistItem>(entity =>
        {
            entity.HasOne(i => i.Inspection)
                .WithMany(ins => ins.ChecklistItems)
                .HasForeignKey(i => i.InspectionId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => new { e.InspectionId, e.ItemOrder });
        });

        modelBuilder.Entity<InspectionFinding>(entity =>
        {
            entity.HasOne(f => f.Inspection)
                .WithMany(ins => ins.Findings)
                .HasForeignKey(f => f.InspectionId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void ConfigureEquipment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasIndex(e => e.AssetTag);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.NextInspectionDate);
            entity.HasIndex(e => e.IsOperational);
            entity.HasIndex(e => e.DepartmentId);
            
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<EquipmentInspection>(entity =>
        {
            entity.HasOne(i => i.Equipment)
                .WithMany(e => e.Inspections)
                .HasForeignKey(i => i.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EquipmentDefect>(entity =>
        {
            entity.HasOne(d => d.Equipment)
                .WithMany(e => e.Defects)
                .HasForeignKey(d => d.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EquipmentMaintenanceRecord>(entity =>
        {
            entity.HasOne(m => m.Equipment)
                .WithMany(e => e.MaintenanceRecords)
                .HasForeignKey(m => m.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private void ConfigureHaccp(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HaccpCriticalControlPoint>(entity =>
        {
            entity.HasIndex(e => e.ProcessStep);
            entity.HasIndex(e => e.IsActive);
            
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<CcpMonitoringRecord>(entity =>
        {
            entity.HasOne(r => r.Ccp)
                .WithMany(c => c.MonitoringRecords)
                .HasForeignKey(r => r.CcpId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => e.RecordedAt);
            entity.HasIndex(e => e.IsDeviation);
        });

        modelBuilder.Entity<TemperatureLog>(entity =>
        {
            entity.HasIndex(e => e.RecordedAt);
            entity.HasIndex(e => e.EquipmentName);
            entity.HasIndex(e => e.IsOutOfRange);
        });
    }

    private void ConfigureContractors(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contractor>(entity =>
        {
            entity.HasIndex(e => e.CompanyName);
            entity.HasIndex(e => e.IsApproved);
            entity.HasIndex(e => e.IsActive);
            
            entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(200);
        });

        modelBuilder.Entity<ContractorVisit>(entity =>
        {
            entity.HasOne(v => v.Contractor)
                .WithMany(c => c.Visits)
                .HasForeignKey(v => v.ContractorId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasIndex(e => e.VisitDate);
        });
    }
}
