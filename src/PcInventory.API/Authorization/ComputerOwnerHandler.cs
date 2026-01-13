using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Domain.Constants;

namespace PcInventory.API.Authorization;

public sealed class ComputerOwnerRequirement : IAuthorizationRequirement;

public sealed class ComputerOwnerHandler : AuthorizationHandler<ComputerOwnerRequirement>
{
    private readonly IInventoryDbContext _dbContext;
    private readonly ICurrentUserService _currentUser;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ComputerOwnerHandler(
        IInventoryDbContext dbContext,
        ICurrentUserService currentUser,
        IHttpContextAccessor httpContextAccessor)
    {
        _dbContext = dbContext;
        _currentUser = currentUser;
        _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, ComputerOwnerRequirement requirement)
    {
        // Admins always pass
        if (context.User.IsInRole(Roles.Admin))
        {
            context.Succeed(requirement);
            return;
        }

        var userId = _currentUser.UserId;
        if (userId is null)
            return;

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null)
            return;

        if (!httpContext.Request.RouteValues.TryGetValue("id", out var rawId) || rawId is null)
            return;

        if (!Guid.TryParse(rawId.ToString(), out var computerId))
            return;

        var ownsComputer = await _dbContext.Computers
            .AsNoTracking()
            .AnyAsync(x => x.Id == computerId && x.CreatedByUserId == userId.Value);

        if (ownsComputer)
            context.Succeed(requirement);
    }
}
