using DuitTracker.Api.Shared.Infrastructure.Persistence;
using DuitTracker.Api.Shared.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DuitTracker.Api.Features.Budgets;

public record GetAllBudgetQuery : IRequest<List<GetAllBudgetResponse>>;

public record GetAllBudgetResponse(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    string CategoryType,
    decimal Amount,
    int Month,
    int Year,
    decimal TotalSpent,
    decimal Remaining,
    decimal PercentageUsed);

public class GetAllBudgetHandler(DuitDbContext db, ICurrentUserService currentUser) : IRequestHandler<GetAllBudgetQuery, List<GetAllBudgetResponse>>
{
    public async Task<List<GetAllBudgetResponse>> Handle(GetAllBudgetQuery request, CancellationToken ct)
    {
        var budgets = await db.Budgets
            .Where(x => x.UserId == currentUser.UserId)
            .Select(x => new
            {
                x.Id,
                x.CategoryId,
                CategoryName = x.Category.Name,
                CategoryType = x.Category.Type,
                x.Amount,
                x.Month,
                x.Year,
                TotalSpent = db.Transactions
                    .Where(t => t.UserId == x.UserId
                        && t.CategoryId == x.CategoryId
                        && t.TransactionDate.Month == x.Month
                        && t.TransactionDate.Year == x.Year)
                    .Sum(t => t.Amount)
            })
            .ToListAsync(ct);

        return budgets
            .Select(x => new GetAllBudgetResponse(
                x.Id,
                x.CategoryId,
                x.CategoryName,
                x.CategoryType,
                x.Amount,
                x.Month,
                x.Year,
                x.TotalSpent,
                x.Amount - x.TotalSpent,
                Math.Round(x.TotalSpent / x.Amount * 100, 2)))
            .ToList();
    }
}