using RealTimeAuction_Api.Models;

namespace RealTimeAuction_Api.Interfaces.Repositories;

public interface IAuctionRepository
{
    Task<List<Auction>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Auction?> GetByIdAsync(Guid auctionId, CancellationToken cancellationToken = default);

    Task<List<Auction>> GetExpiredActiveAuctionsAsync(DateTime utcNow, CancellationToken cancellationToken = default);

    Task AddAsync(Auction auction, CancellationToken cancellationToken = default);

    Task UpdateAsync(Auction auction, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}