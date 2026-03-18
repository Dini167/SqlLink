using RealTimeAuction_Api.Models;

namespace RealTimeAuction_Api.Interfaces.Repositories;

public interface IBidRepository
{
    Task<List<Bid>> GetByAuctionIdAsync(Guid auctionId, CancellationToken cancellationToken = default);

    Task<Bid?> GetHighestBidByAuctionIdAsync(Guid auctionId, CancellationToken cancellationToken = default);

    Task AddAsync(Bid bid, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}