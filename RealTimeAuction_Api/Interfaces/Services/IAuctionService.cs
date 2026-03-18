using RealTimeAuction_Api.DTOs.Requests;
using RealTimeAuction_Api.DTOs.Responses;

namespace RealTimeAuction_Api.Interfaces.Services;

public interface IAuctionService
{
    Task<IEnumerable<AuctionResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<AuctionResponseDto?> GetByIdAsync(Guid auctionId, CancellationToken cancellationToken = default);

    Task<AuctionResponseDto> CreateAsync(CreateAuctionRequestDto request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AuctionResponseDto>> CloseExpiredAuctionsAsync(CancellationToken cancellationToken = default);
}