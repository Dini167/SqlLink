
using RealTimeAuction_Api.Hubs;
using RealTimeAuction_Api.Interfaces.Services;
using Microsoft.AspNetCore.SignalR;

namespace RealTimeAuction_Api.Services;

// BackgroundService = שירות שרץ ברקע באופן עצמאי לאורך כל חיי האפליקציה
public class AuctionExpiryBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHubContext<AuctionHub> _hubContext;
    private readonly ILogger<AuctionExpiryBackgroundService> _logger;

    // לא משתמשים ב-IAuctionService ישירות כי BackgroundService הוא Singleton
    // ו-IAuctionService הוא Scoped — חייבים ליצור Scope ידנית
    public AuctionExpiryBackgroundService(
        IServiceScopeFactory scopeFactory,
        IHubContext<AuctionHub> hubContext,
        ILogger<AuctionExpiryBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Auction Expiry Background Service started.");

        // רץ כל עוד האפליקציה פועלת
        while (!stoppingToken.IsCancellationRequested)
        {
            await CheckAndCloseExpiredAuctions(stoppingToken);

            // בודק כל 30 שניות
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task CheckAndCloseExpiredAuctions(CancellationToken cancellationToken)
    {
        // יוצרים Scope חדש לכל ריצה כדי לקבל instance של Scoped service
        using var scope = _scopeFactory.CreateScope();
        var auctionService = scope.ServiceProvider.GetRequiredService<IAuctionService>();

        try
        {
            var closedAuctions = await auctionService.CloseExpiredAuctionsAsync(cancellationToken);

            // שולחים עדכון בזמן אמת לכל הלקוחות על כל מכירה שנסגרה
            foreach (var auction in closedAuctions)
            {
                await _hubContext.Clients.All.SendAsync(
                    "AuctionClosed",
                    auction.Id,
                    cancellationToken);

                _logger.LogInformation("Auction {AuctionId} closed automatically.", auction.Id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while closing expired auctions.");
        }
    }
}