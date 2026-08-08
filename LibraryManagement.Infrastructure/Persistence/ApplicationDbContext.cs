using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members => Set<Member>();
        public DbSet<Branch> Branches => Set<Branch>();
        public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Member Email must be unique
            modelBuilder.Entity<Member>()
                .HasIndex(m => m.Email)
                .IsUnique();

            // Member → Branch relationship
            modelBuilder.Entity<Member>()
                .HasOne(m => m.Branch)
                .WithMany(b => b.Members)
                .HasForeignKey(m => m.BranchId);

            base.OnModelCreating(modelBuilder);
        }
    }
}