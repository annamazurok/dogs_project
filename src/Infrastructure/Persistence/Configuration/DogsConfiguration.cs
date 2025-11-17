using Domain;
using Infrastructure.Persistence.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class DogsConfiguration : IEntityTypeConfiguration<Dog>
{
    public void Configure(EntityTypeBuilder<Dog> builder)
    {
        builder.Property(x => x.Id)
            .IsRequired();
        
        builder.Property(x => x.Name)
            .HasColumnType("varchar(255)")
            .IsRequired();
        
        builder.Property(x => x.Color)
            .HasColumnType("varchar(255)")
            .IsRequired();
        
        builder.Property(x => x.TailLength)
            .IsRequired();
        
        builder.Property(x => x.Weight)
            .IsRequired();
        
        builder.Property(x => x.CreatedAt)
            .HasConversion(new DateTimeUtcConverter())
            .HasDefaultValueSql("GETUTCDATE()")
            .IsRequired();

        builder.Property(x => x.ModifiedAt)
            .HasConversion(new DateTimeUtcConverter())
            .IsRequired(false);
    }
}