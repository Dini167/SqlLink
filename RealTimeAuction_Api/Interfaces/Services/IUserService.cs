using RealTimeAuction_Api.DTOs.Requests;
using RealTimeAuction_Api.DTOs.Responses;

namespace RealTimeAuction_Api.Interfaces.Services;

public interface IUserService
{
    Task<UserResponseDto> CreateAsync(CreateUserRequestDto request, CancellationToken cancellationToken = default);

    Task<UserResponseDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IEnumerable<UserResponseDto>> GetAllAsync(CancellationToken cancellationToken = default);
}