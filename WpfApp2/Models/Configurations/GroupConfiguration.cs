using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WpfApp2.Models.Domains;

namespace WpfApp2.Models.Configurations;

public class GroupConfiguration: IEntityTypeConfiguration<Group>
{
    // public GroupConfiguration()
    // {
    //     ToTable("dbo.Groups");
    //
    //     Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.None);
    //     Property(x => x.Name).IsRequired().HasMaxLength(20);
    // }
    
    public void Configure(EntityTypeBuilder<Group> modelBuilder)
    {
        modelBuilder.ToTable("Group");
        modelBuilder.HasKey(x => x.Id);
        modelBuilder.Property(x => x.Name).HasMaxLength(50).IsRequired();
    }

}