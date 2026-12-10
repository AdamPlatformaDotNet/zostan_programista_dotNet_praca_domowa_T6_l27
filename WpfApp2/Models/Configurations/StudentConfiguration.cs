using System.Data.Entity.ModelConfiguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WpfApp2.Models.Domains;

namespace WpfApp2.Models.Configurations;

public class StudentConfiguration: IEntityTypeConfiguration<Student>
{
    // public StudentConfiguration()
    // {
    //     ToTable("dbo.Students");
    //
    //     HasKey(x => x.Id);
    //     
    //     Property(x => x.FirstName).HasMaxLength(50).IsRequired();
    // }

    public void Configure(EntityTypeBuilder<Student> modelBuilder)
    {
        modelBuilder.ToTable("Student");
        modelBuilder.HasKey(x => x.Id);
        modelBuilder.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
        modelBuilder.Property(x => x.LastName).HasMaxLength(50).IsRequired();
    }
}