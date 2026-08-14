using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AmandaNoty.Models;

namespace AmandaNoty.Data
{
    public class AppDbContext : IdentityDbContext<Officer>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<CaseRecord> CaseRecords { get; set; }
        public DbSet<Docket> Dockets { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Assessment> Assessments { get; set; }
        public DbSet<RequiredDocumentType> RequiredDocumentTypes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Docket>()
                .HasOne(d => d.CaseRecord)
                .WithMany(c => c.Dockets)
                .HasForeignKey(d => d.CaseRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Document>()
                .HasOne(doc => doc.Docket)
                .WithMany(d => d.Documents)
                .HasForeignKey(doc => doc.DocketId);

            builder.Entity<Assessment>()
                .HasOne(a => a.Docket)
                .WithMany(d => d.Assessments)
                .HasForeignKey(a => a.DocketId);
        }
    }
}
