using RealTimeAuction_Api.DTOs.Requests;
using RealTimeAuction_Api.Interfaces.Services;

namespace RealTimeAuction_Api.Routes;

public static class AuctionRoutes
{
    public static void MapAuctionRoutes(this WebApplication app)
    {
        var group = app.MapGroup("/api/auctions");

        // GET /api/auctions — קבלת כל המכירות
        group.MapGet("/", async (IAuctionService auctionService, CancellationToken ct) =>
        {
            var auctions = await auctionService.GetAllAsync(ct);
            return Results.Ok(auctions);
        });

        // GET /api/auctions/{id} — קבלת מכירה לפי id
        group.MapGet("/{id:guid}", async (Guid id, IAuctionService auctionService, CancellationToken ct) =>
        {
            var auction = await auctionService.GetByIdAsync(id, ct);
            return auction is null ? Results.NotFound() : Results.Ok(auction);
        });

        // POST /api/auctions — יצירת מכירה חדשה
        group.MapPost("/", async (CreateAuctionRequestDto request, IAuctionService auctionService, CancellationToken ct) =>
        {
            var auction = await auctionService.CreateAsync(request, ct);
            return Results.Created($"/api/auctions/{auction.Id}", auction);
        });
    }
}