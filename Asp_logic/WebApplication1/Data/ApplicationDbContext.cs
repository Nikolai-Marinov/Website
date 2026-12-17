using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>, IDataProtectionKeyContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Baby> Babies => Set<Baby>();
    public DbSet<Symptom> Symptoms => Set<Symptom>();
    public DbSet<SymptomType> SymptomTypes => Set<SymptomType>();
    public DbSet<SymptomQuestion> SymptomQuestions => Set<SymptomQuestion>();
    public DbSet<SymptomAnswer> SymptomAnswers => Set<SymptomAnswer>();
    public DbSet<SymptomReportFile> SymptomReportFiles => Set<SymptomReportFile>();

    //for the versioned symptom report
    public DbSet<SymptomReport> SymptomReports => Set<SymptomReport>();
    public DbSet<SymptomReportVersion> SymptomReportVersions => Set<SymptomReportVersion>();
    public DbSet<SymptomReportVersionSymptom> SymptomReportVersionSymptoms => Set<SymptomReportVersionSymptom>();
    public DbSet<SymptomReportVersionAnswer> SymptomReportVersionAnswers => Set<SymptomReportVersionAnswer>();
    public DbSet<SymptomReportVersionFile> SymptomReportVersionFiles
    => Set<SymptomReportVersionFile>();



    public DbSet<TreatmentType> TreatmentTypes => Set<TreatmentType>();
    public DbSet<Treatment> Treatments => Set<Treatment>();
    public DbSet<TreatmentQuestion> TreatmentQuestions => Set<TreatmentQuestion>();
    public DbSet<TreatmentReport> TreatmentReports => Set<TreatmentReport>();
    public DbSet<TreatmentAnswer> TreatmentAnswers => Set<TreatmentAnswer>();
    public DbSet<TreatmentReportFile> TreatmentReportFiles => Set<TreatmentReportFile>();
    public DbSet<FoodDiaryEntry> FoodDiaryEntries => Set<FoodDiaryEntry>();
    public DbSet<FoodDiaryFile> FoodDiaryFiles => Set<FoodDiaryFile>();
    public DbSet<HealthcareAccessGrant> HealthcareAccessGrants => Set<HealthcareAccessGrant>();
    public DbSet<ParentProfile> ParentProfiles => Set<ParentProfile>();
    public DbSet<FoodDiaryRequest> FoodDiaryRequests => Set<FoodDiaryRequest>();
    public DbSet<ParentNotification> ParentNotifications => Set<ParentNotification>();
    public DbSet<InformationMessage> InformationMessages => Set<InformationMessage>();
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Baby>()
            .HasOne(b => b.Parent)
            .WithMany()
            .HasForeignKey(b => b.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FoodDiaryEntry>()
            .HasOne(e => e.Baby)
            .WithMany()
            .HasForeignKey(e => e.BabyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FoodDiaryEntry>()
            .HasMany(e => e.Files)
            .WithOne(f => f.Entry)
            .HasForeignKey(f => f.EntryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FoodDiaryEntry>()
            .HasIndex(e => new { e.BabyId, e.EntryDate });

        builder.Entity<HealthcareAccessGrant>()
            .HasOne(g => g.Parent)
            .WithMany()
            .HasForeignKey(g => g.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<HealthcareAccessGrant>()
            .HasOne(g => g.HealthcareProfessional)
            .WithMany()
            .HasForeignKey(g => g.HealthcareProfessionalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<HealthcareAccessGrant>()
            .HasIndex(g => new { g.ParentId, g.HealthcareProfessionalId })
            .IsUnique();

        builder.Entity<ParentProfile>()
            .HasOne(profile => profile.User)
            .WithOne()
            .HasForeignKey<ParentProfile>(profile => profile.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FoodDiaryRequest>()
            .HasOne(request => request.Baby)
            .WithMany()
            .HasForeignKey(request => request.BabyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FoodDiaryRequest>()
            .HasOne(request => request.Parent)
            .WithMany()
            .HasForeignKey(request => request.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FoodDiaryRequest>()
            .HasOne(request => request.HealthcareProfessional)
            .WithMany()
            .HasForeignKey(request => request.HealthcareProfessionalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<FoodDiaryRequest>()
            .HasIndex(request => new { request.BabyId, request.RequestedDate, request.Status });

        builder.Entity<ParentNotification>()
            .HasOne(notification => notification.Baby)
            .WithMany()
            .HasForeignKey(notification => notification.BabyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ParentNotification>()
            .HasOne(notification => notification.Parent)
            .WithMany()
            .HasForeignKey(notification => notification.ParentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<ParentNotification>()
            .HasOne(notification => notification.HealthcareProfessional)
            .WithMany()
            .HasForeignKey(notification => notification.HealthcareProfessionalId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<InformationMessage>()
            .HasIndex(message => message.CreatedAt);

        builder.Entity<ParentNotification>()
            .HasIndex(notification => new { notification.ParentId, notification.CreatedAt });

        builder.Entity<Symptom>()
            .HasOne(s => s.Baby)
            .WithMany(b => b.Symptoms)
            .HasForeignKey(s => s.BabyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Symptom>()
            .HasOne(s => s.SymptomType)
            .WithMany()
            .HasForeignKey(s => s.SymptomTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Symptom>()
            .HasMany(s => s.Answers)
            .WithOne(a => a.Symptom)
            .HasForeignKey(a => a.SymptomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Symptom>()
            .HasMany(s => s.Files)
            .WithOne(f => f.Symptom)
            .HasForeignKey(f => f.SymptomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<SymptomType>()
            .HasMany(t => t.Questions)
            .WithOne(q => q.SymptomType)
            .HasForeignKey(q => q.SymptomTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<SymptomQuestion>()
            .HasMany(q => q.Answers)
            .WithOne(a => a.Question)
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TreatmentType>()
            .HasMany(t => t.Treatments)
            .WithOne(t => t.TreatmentType)
            .HasForeignKey(t => t.TreatmentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TreatmentType>()
            .HasMany(t => t.Questions)
            .WithOne(q => q.TreatmentType)
            .HasForeignKey(q => q.TreatmentTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TreatmentReport>()
            .HasOne(r => r.Baby)
            .WithMany()
            .HasForeignKey(r => r.BabyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TreatmentReport>()
            .HasOne(r => r.Treatment)
            .WithMany()
            .HasForeignKey(r => r.TreatmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<TreatmentReport>()
            .HasMany(r => r.Answers)
            .WithOne(a => a.TreatmentReport)
            .HasForeignKey(a => a.TreatmentReportId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<TreatmentReport>()
            .HasMany(r => r.Files)
            .WithOne(f => f.TreatmentReport)
            .HasForeignKey(f => f.TreatmentReportId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<TreatmentQuestion>()
            .HasMany(q => q.Answers)
            .WithOne(a => a.Question)
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        
        // Daily symptom reports
        builder.Entity<SymptomReport>()
            .HasOne(r => r.Baby)
            .WithMany()
            .HasForeignKey(r => r.BabyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<SymptomReport>()
            .HasIndex(r => new { r.BabyId, r.ReportDate })
            .IsUnique();

        builder.Entity<SymptomReport>()
            .HasMany(r => r.Versions)
            .WithOne(v => v.Report)
            .HasForeignKey(v => v.ReportId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<SymptomReportVersion>()
            .HasIndex(v => new { v.ReportId, v.VersionNumber })
            .IsUnique();

        builder.Entity<SymptomReportVersion>()
            .HasMany(v => v.Symptoms)
            .WithOne(s => s.Version)
            .HasForeignKey(s => s.VersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<SymptomReportVersionSymptom>()
            .HasOne(s => s.SymptomType)
            .WithMany()
            .HasForeignKey(s => s.SymptomTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<SymptomReportVersionSymptom>()
            .HasMany(s => s.Answers)
            .WithOne(a => a.VersionSymptom)
            .HasForeignKey(a => a.VersionSymptomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<SymptomReportVersionFile>()
    .HasOne(f => f.VersionSymptom)
    .WithMany(s => s.Files)
    .HasForeignKey(f => f.VersionSymptomId)
    .HasConstraintName("fk_symptom_report_version_files_version_symptom")
    .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<SymptomReportVersionAnswer>()
            .HasOne(a => a.Question)
            .WithMany()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);


    }
}
