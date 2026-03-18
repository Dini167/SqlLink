using RealTimeAuction_Api.DTOs.Requests;
using RealTimeAuction_Api.DTOs.Responses;
using RealTimeAuction_Api.Interfaces.Repositories;
using RealTimeAuction_Api.Interfaces.Services;
using RealTimeAuction_Api.Models;

namespace RealTimeAuction_Api.Services;

public class AuctionService : IAuctionService
{
    private readonly IAuctionRepository _auctionRepository;
    private readonly IBidRepository _bidRepository;

    public AuctionService(IAuctionRepository auctionRepository, IBidRepository bidRepository)
    {
        _auctionRepository = auctionRepository;
        _bidRepository = bidRepository;
    }

    public async Task<IEnumerable<AuctionResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var auctions = await _auctionRepository.GetAllAsync(cancellationToken);
        return auctions.Select(a => new AuctionResponseDto
        {
            Id = a.Id,
            Title = a.Title,
            StartingPrice = a.StartingPrice,
            CurrentPrice = a.CurrentPrice,
            Status = a.Status.ToString(),
            StartTimeUtc = a.StartTimeUtc,
            EndTimeUtc = a.EndTimeUtc,
            TimeLeft = a.EndTimeUtc - DateTime.UtcNow
        });
    }

    public async Task<AuctionResponseDto?> GetByIdAsync(Guid auctionId, CancellationToken cancellationToken = default)
    {
        var auction = await _auctionRepository.GetByIdAsync(auctionId, cancellationToken);
        if (auction == null) return null;

        return new AuctionResponseDto
        {
            Id = auction.Id,
            Title = auction.Title,
            StartingPrice = auction.StartingPrice,
            CurrentPrice = auction.CurrentPrice,
            Status = auction.Status.ToString(),
            StartTimeUtc = auction.StartTimeUtc,
            EndTimeUtc = auction.EndTimeUtc,
            TimeLeft = auction.EndTimeUtc - DateTime.UtcNow
        };
    }

    public async Task<AuctionResponseDto> CreateAsync(CreateAuctionRequestDto request, CancellationToken cancellationToken = default)
    {
        var auction = new Auction
        {
            Title = request.Title,
            StartingPrice = request.StartingPrice,
            CurrentPrice = request.StartingPrice,
            Status = AuctionStatus.Active,
            StartTimeUtc = request.StartTimeUtc,
            EndTimeUtc = request.EndTimeUtc
        };

        await _auctionRepository.AddAsync(auction, cancellationToken);
        await _auctionRepository.SaveChangesAsync(cancellationToken);

        return new AuctionResponseDto
        {
            Id = auction.Id,
            Title = auction.Title,
            StartingPrice = auction.StartingPrice,
            CurrentPrice = auction.CurrentPrice,
            Status = auction.Status.ToString(),
            StartTimeUtc = auction.StartTimeUtc,
            EndTimeUtc = auction.EndTimeUtc,
            TimeLeft = auction.EndTimeUtc - DateTime.UtcNow
        };
    }

    public async Task<IReadOnlyList<AuctionResponseDto>> CloseExpiredAuctionsAsync(CancellationToken cancellationToken = default)
    {
        var expiredAuctions = await _auctionRepository.GetExpiredActiveAuctionsAsync(DateTime.UtcNow, cancellationToken);

        foreach (var auction in expiredAuctions)
        {
            auction.Status = AuctionStatus.Closed;
            await _auctionRepository.UpdateAsync(auction, cancellationToken); // תקין
        }

        await _auctionRepository.SaveChangesAsync(cancellationToken);
        return expiredAuctions.Select(a => new AuctionResponseDto
        {
            Id = a.Id,
            Title = a.Title,
            StartingPrice = a.StartingPrice,
            CurrentPrice = a.CurrentPrice,
            Status = a.Status.ToString(),
            StartTimeUtc = a.StartTimeUtc,
            EndTimeUtc = a.EndTimeUtc,
            TimeLeft = a.EndTimeUtc - DateTime.UtcNow
        }).ToList();
    }
}