using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealTimeAuction_Api.Models;

namespace RealTimeAuction_Api.Data.Configurations;

public class AuctionConfiguration : IEntityTypeConfiguration<Auction>
{
    public void Configure(EntityTypeBuilder<Auction> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(a => a.StartingPrice)
            .HasPrecision(18, 2);

        builder.Property(a => a.CurrentPrice)
            .HasPrecision(18, 2);

        builder.Property(a => a.Status)
            .HasConversion<string>();

        builder.HasMany(a => a.Bids)
            .WithOne(b => b.Auction)
            .HasForeignKey(b => b.AuctionId);
    }
}