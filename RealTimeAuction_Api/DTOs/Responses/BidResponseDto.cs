namespace RealTimeAuction_Api.DTOs.Responses;

public class BidResponseDto
{
    public Guid Id { get; set; }

    public Guid AuctionId { get; set; }

    public Guid UserId { get; set; }

    public decimal Amount { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}