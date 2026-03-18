namespace RealTimeAuction_Api.DTOs.Requests;

public class PlaceBidRequestDto
{
    public Guid UserId { get; set; }

    public decimal Amount { get; set; }
}