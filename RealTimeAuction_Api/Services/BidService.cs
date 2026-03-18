using RealTimeAuction_Api.DTOs.Requests;
using RealTimeAuction_Api.DTOs.Responses;
using RealTimeAuction_Api.Interfaces.Repositories;
using RealTimeAuction_Api.Interfaces.Services;
using RealTimeAuction_Api.Models;
using Microsoft.AspNetCore.SignalR;
using RealTimeAuction_Api.Hubs;

namespace RealTimeAuction_Api.Services;

public class BidService : IBidService
{
    private readonly IAuctionRepository _auctionRepository;
    private readonly IBidRepository _bidRepository;
    private readonly IHubContext<AuctionHub> _hubContext;

    // SemaphoreSlim מגן על קטע קריטי — רק thread אחד יכול להגיש הצעה בכל רגע
    // static כדי שיהיה משותף לכל instances של BidService
    private static readonly SemaphoreSlim _bidLock = new SemaphoreSlim(1, 1);

    public BidService(
        IAuctionRepository auctionRepository,
        IBidRepository bidRepository,
        IHubContext<AuctionHub> hubContext)
    {
        _auctionRepository = auctionRepository;
        _bidRepository = bidRepository;
        _hubContext = hubContext;
    }

    public async Task<BidResponseDto> PlaceBidAsync(
        Guid auctionId,
        PlaceBidRequestDto request,
        CancellationToken cancellationToken = default)
    {
        // נועלים את הקטע הקריטי — רק אחד יכול להיכנס בכל פעם
        await _bidLock.WaitAsync(cancellationToken);

        try
        {
            var auction = await _auctionRepository.GetByIdAsync(auctionId, cancellationToken);

            if (auction == null || auction.Status != AuctionStatus.Active)
                throw new InvalidOperationException("Auction is not active.");

            if (request.Amount <= auction.CurrentPrice)
                throw new InvalidOperationException("Bid must be higher than the current price.");

            var bid = new Bid
            {
                AuctionId = auctionId,
                UserId = request.UserId,
                Amount = request.Amount,
                CreatedAtUtc = DateTime.UtcNow
            };

            await _bidRepository.AddAsync(bid, cancellationToken);

            // מעדכנים את המחיר הנוכחי של המכירה
            auction.CurrentPrice = request.Amount;
            await _auctionRepository.UpdateAsync(auction, cancellationToken);
            await _auctionRepository.SaveChangesAsync(cancellationToken);

            // שולחים עדכון בזמן אמת לכל הלקוחות המחוברים
            await _hubContext.Clients.All.SendAsync(
                "ReceiveAuctionUpdate",
                auctionId,
                request.Amount,
                cancellationToken);

            return new BidResponseDto
            {
                Id = bid.Id,
                AuctionId = bid.AuctionId,
                UserId = bid.UserId,
                Amount = bid.Amount,
                CreatedAtUtc = bid.CreatedAtUtc
            };
        }
        finally
        {
            // חייבים לשחרר את הנעילה גם אם קרתה שגיאה
            _bidLock.Release();
        }
    }

    public async Task<IEnumerable<BidResponseDto>> GetAuctionBidsAsync(
        Guid auctionId,
        CancellationToken cancellationToken = default)
    {
        var bids = await _bidRepository.GetByAuctionIdAsync(auctionId, cancellationToken);
        return bids.Select(bid => new BidResponseDto
        {
            Id = bid.Id,
            AuctionId = bid.AuctionId,
            UserId = bid.UserId,
            Amount = bid.Amount,
            CreatedAtUtc = bid.CreatedAtUtc
        });
    }
}