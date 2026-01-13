using System.Linq.Expressions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using PcInventory.Application.Abstractions.Persistence;
using PcInventory.Application.Abstractions.Services;
using PcInventory.Application.Common;
using PcInventory.Application.DTOs;
using PcInventory.Application.DTOs.Requests;
using PcInventory.Application.ReadModels;

namespace PcInventory.Application.Features.Computer.Queries;

public sealed class ComputerGridHandler : IRequestHandler<ComputerGridQuery, Result<PagedResult<ComputerReadDto>>>
{
    private readonly IInventoryDbContext _db;
    private readonly ICurrentUserService _currentUser;

    private static readonly HashSet<string> AllowedFields = new(StringComparer.OrdinalIgnoreCase)
    {
        nameof(ComputerReadView.Id),
        nameof(ComputerReadView.CreatedAt),
        nameof(ComputerReadView.CreatedBy),
        nameof(ComputerReadView.RamDescription),
        nameof(ComputerReadView.StorageDescription),
        nameof(ComputerReadView.ProcessorDescription),
        nameof(ComputerReadView.GpuDescription),
        nameof(ComputerReadView.MainBoardPorts),
        nameof(ComputerReadView.MainBoardDescription),
        nameof(ComputerReadView.PsuDescription),
        nameof(ComputerReadView.WeightDescription)
    };

    public ComputerGridHandler(IInventoryDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<Result<PagedResult<ComputerReadDto>>> Handle(ComputerGridQuery request, CancellationToken cancellationToken)
    {
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 200);

        IQueryable<ComputerReadView> query = _db.ComputerReadViews.AsNoTracking();

        if (!_currentUser.IsAdmin)
        {
            if (_currentUser.UserId is null)
                return Result<PagedResult<ComputerReadDto>>.Unauthorized("User not authenticated");

            query = query.Where(c => c.CreatedByUserId == _currentUser.UserId.Value);
        }

        if (request.Filters?.Count > 0)
        {
            query = ApplyFilters(query, request.Filters);
        }

        var total = await query.CountAsync(cancellationToken);

        query = ApplySort(query, request.SortField, request.SortDirection);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToDto()
            .ToListAsync(cancellationToken);

        return Result<PagedResult<ComputerReadDto>>.Success(
            new PagedResult<ComputerReadDto>(items, total, page, pageSize));
    }

    private static IQueryable<ComputerReadView> ApplyFilters(
        IQueryable<ComputerReadView> query,
        IReadOnlyList<GridFilter> filters)
    {
        foreach (var filter in filters)
        {
            if (!AllowedFields.Contains(filter.Field))
                continue;

            query = filter.Operator.ToLowerInvariant() switch
            {
                "contains" => ApplyStringOp(query, filter.Field, filter.Value, nameof(string.Contains)),
                "equals" => ApplyEquals(query, filter.Field, filter.Value),
                "startswith" => ApplyStringOp(query, filter.Field, filter.Value, nameof(string.StartsWith)),
                _ => query
            };
        }

        return query;
    }

    private static IQueryable<ComputerReadView> ApplyStringOp(
        IQueryable<ComputerReadView> source,
        string field,
        string value,
        string methodName)
    {
        var parameter = Expression.Parameter(typeof(ComputerReadView), "c");
        var property = Expression.Property(parameter, field);
        var method = typeof(string).GetMethod(methodName, new[] { typeof(string) })!;
        var valueExpr = Expression.Constant(value);
        var call = Expression.Call(property, method, valueExpr);
        var lambda = Expression.Lambda<Func<ComputerReadView, bool>>(call, parameter);
        return source.Where(lambda);
    }

    private static IQueryable<ComputerReadView> ApplyEquals(
        IQueryable<ComputerReadView> source,
        string field,
        string value)
    {
        var parameter = Expression.Parameter(typeof(ComputerReadView), "c");
        var property = Expression.Property(parameter, field);
        var valueExpr = Expression.Constant(value);
        var equal = Expression.Equal(property, valueExpr);
        var lambda = Expression.Lambda<Func<ComputerReadView, bool>>(equal, parameter);
        return source.Where(lambda);
    }

    private static IQueryable<ComputerReadView> ApplySort(
        IQueryable<ComputerReadView> source,
        string? field,
        string direction)
    {
        if (string.IsNullOrWhiteSpace(field) || !AllowedFields.Contains(field))
        {
            field = nameof(ComputerReadView.CreatedAt);
        }

        var parameter = Expression.Parameter(typeof(ComputerReadView), "c");
        var property = Expression.Property(parameter, field);
        var lambda = Expression.Lambda(property, parameter);

        var methodName = direction.Equals("asc", StringComparison.OrdinalIgnoreCase)
            ? "OrderBy"
            : "OrderByDescending";

        var resultExpression = Expression.Call(
            typeof(Queryable),
            methodName,
            new[] { typeof(ComputerReadView), property.Type },
            source.Expression,
            Expression.Quote(lambda));

        return source.Provider.CreateQuery<ComputerReadView>(resultExpression);
    }
}
