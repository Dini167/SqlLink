namespace RealTimeAuction_Api.Models;

public class Bid
{
    public Guid Id { get; set; }

    public Guid AuctionId { get; set; }

    public Guid UserId { get; set; }

    public decimal Amount { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public Auction? Auction { get; set; }

    public User? User { get; set; }
}