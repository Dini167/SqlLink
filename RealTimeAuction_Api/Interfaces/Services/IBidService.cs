using RealTimeAuction_Api.DTOs.Requests;
using RealTimeAuction_Api.DTOs.Responses;

namespace RealTimeAuction_Api.Interfaces.Services;

public interface IBidService
{
    Task<BidResponseDto> PlaceBidAsync(Guid auctionId, PlaceBidRequestDto request, CancellationToken cancellationToken = default);

    Task<IEnumerable<BidResponseDto>> GetAuctionBidsAsync(Guid auctionId, CancellationToken cancellationToken = default);
}