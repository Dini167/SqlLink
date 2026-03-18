using Microsoft.EntityFrameworkCore;
using RealTimeAuction_Api.Interfaces.Repositories;
using RealTimeAuction_Api.Models;

namespace RealTimeAuction_Api.Data.Repositories;

public class BidRepository : IBidRepository
{
    private readonly ApplicationDbContext _context;

    public BidRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Bid>> GetByAuctionIdAsync(Guid auctionId, CancellationToken cancellationToken = default)
    {
        return await _context.Bids.Where(b => b.AuctionId == auctionId).ToListAsync(cancellationToken);
    }

    public async Task<Bid?> GetHighestBidByAuctionIdAsync(Guid auctionId, CancellationToken cancellationToken = default)
    {
        return await _context.Bids
            .Where(b => b.AuctionId == auctionId)
            .OrderByDescending(b => b.Amount)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(Bid bid, CancellationToken cancellationToken = default)
    {
        await _context.Bids.AddAsync(bid, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}