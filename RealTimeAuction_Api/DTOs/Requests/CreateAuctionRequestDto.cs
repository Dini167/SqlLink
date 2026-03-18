namespace RealTimeAuction_Api.DTOs.Requests;

public class CreateAuctionRequestDto
{
    public string Title { get; set; } = string.Empty;

    public decimal StartingPrice { get; set; }

    public DateTime StartTimeUtc { get; set; }

    public DateTime EndTimeUtc { get; set; }
}