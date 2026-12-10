using System.Data.Entity.ModelConfiguration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WpfApp2.Models.Domains;

namespace WpfApp2.Models.Configurations;

public class RatingConfiguration: IEntityTypeConfiguration<Rating>
{
    // public RatingConfiguration()
    // {
    //     ToTable("dbo.Ratings");
    //
    //     HasKey(x => x.Id);
    // }
    
    public void Configure(EntityTypeBuilder<Rating> modelBuilder)
    {
        modelBuilder.ToTable("Rating");
        modelBuilder.HasKey(x => x.Id);
    }

}