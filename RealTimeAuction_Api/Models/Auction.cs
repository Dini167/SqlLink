using System.Security.Cryptography;

namespace RealTimeAuction_Api.Models;

public class Auction
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public decimal StartingPrice { get; set; }

    public decimal CurrentPrice { get; set; }

    public AuctionStatus Status { get; set; }

    public DateTime StartTimeUtc { get; set; }

    public DateTime EndTimeUtc { get; set; }

    public Guid? WinningBidId { get; set; }

    public List<Bid> Bids { get; set; } = new();
}