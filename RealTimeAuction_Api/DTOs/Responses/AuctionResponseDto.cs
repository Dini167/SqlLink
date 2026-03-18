namespace RealTimeAuction_Api.DTOs.Responses;

public class AuctionResponseDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public decimal StartingPrice { get; set; }

    public decimal CurrentPrice { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime StartTimeUtc { get; set; }

    public DateTime EndTimeUtc { get; set; }

    public TimeSpan TimeLeft { get; set; }
}