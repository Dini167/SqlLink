using RealTimeAuction_Api.DTOs.Requests;
using RealTimeAuction_Api.Interfaces.Services;

namespace RealTimeAuction_Api.Routes;

public static class UserRoutes
{
    public static void MapUserRoutes(this WebApplication app)
    {
        var group = app.MapGroup("/api/users");

        // GET /api/users — כל המשתמשים
        group.MapGet("/", async (IUserService userService, CancellationToken ct) =>
        {
            var users = await userService.GetAllAsync(ct);
            return Results.Ok(users);
        });

        // GET /api/users/{id} — משתמש לפי id
        group.MapGet("/{id:guid}", async (Guid id, IUserService userService, CancellationToken ct) =>
        {
            var user = await userService.GetByIdAsync(id, ct);
            return user is null ? Results.NotFound() : Results.Ok(user);
        });

        // POST /api/users — יצירת משתמש חדש
        group.MapPost("/", async (CreateUserRequestDto request, IUserService userService, CancellationToken ct) =>
        {
            var user = await userService.CreateAsync(request, ct);
            return Results.Created($"/api/users/{user.Id}", user);
        });
    }
}