using Microsoft.EntityFrameworkCore;
using RealTimeAuction_Api.Interfaces.Repositories;
using RealTimeAuction_Api.Models;

namespace RealTimeAuction_Api.Data.Repositories;

public class AuctionRepository : IAuctionRepository
{
    private readonly ApplicationDbContext _context;

    public AuctionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Auction>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Auctions.ToListAsync(cancellationToken);
    }

    public async Task<Auction?> GetByIdAsync(Guid auctionId, CancellationToken cancellationToken = default)
    {
        return await _context.Auctions.FirstOrDefaultAsync(a => a.Id == auctionId, cancellationToken);
    }

    public async Task<List<Auction>> GetExpiredActiveAuctionsAsync(DateTime utcNow, CancellationToken cancellationToken = default)
    {
        return await _context.Auctions
            .Where(a => a.Status == AuctionStatus.Active && a.EndTimeUtc <= utcNow)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Auction auction, CancellationToken cancellationToken = default)
    {
        await _context.Auctions.AddAsync(auction, cancellationToken);
    }

    public async Task UpdateAsync(Auction auction, CancellationToken cancellationToken = default)
    {
        _context.Auctions.Update(auction);
        await Task.CompletedTask;
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}