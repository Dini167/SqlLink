using Microsoft.AspNetCore.SignalR;

namespace RealTimeAuction_Api.Hubs
{
    public class AuctionHub : Hub
    {
        public async Task SendAuctionUpdate(Guid auctionId, decimal currentPrice)
        {
            await Clients.All.SendAsync("ReceiveAuctionUpdate", auctionId, currentPrice);
        }
    }
}