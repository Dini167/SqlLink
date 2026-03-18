using RealTimeAuction_Api.DTOs.Requests;
using RealTimeAuction_Api.Interfaces.Services;

namespace RealTimeAuction_Api.Routes;

public static class BidRoutes
{
    public static void MapBidRoutes(this WebApplication app)
    {
        var group = app.MapGroup("/api/auctions/{auctionId:guid}/bids");

        // GET /api/auctions/{auctionId}/bids — כל ההצעות של מכירה
        group.MapGet("/", async (Guid auctionId, IBidService bidService, CancellationToken ct) =>
        {
            var bids = await bidService.GetAuctionBidsAsync(auctionId, ct);
            return Results.Ok(bids);
        });

        // POST /api/auctions/{auctionId}/bids — הגשת הצעת מחיר
        group.MapPost("/", async (Guid auctionId, PlaceBidRequestDto request, IBidService bidService, CancellationToken ct) =>
        {
            try
            {
                var bid = await bidService.PlaceBidAsync(auctionId, request, ct);
                return Results.Created($"/api/auctions/{auctionId}/bids/{bid.Id}", bid);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        });
    }
}