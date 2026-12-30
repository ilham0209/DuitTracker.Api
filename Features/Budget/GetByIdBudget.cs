using DuitTracker.Api.Shared.Infrastructure.Persistence;
using DuitTracker.Api.Shared.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DuitTracker.Api.Features.Budgets;

public record GetByIdBudgetQuery(Guid Id) : IRequest<GetByIdBudgetResponse>;

public record GetByIdBudgetResponse(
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

public class GetByIdBudgetHandler(DuitDbContext db, ICurrentUserService currentUser) : IRequestHandler<GetByIdBudgetQuery, GetByIdBudgetResponse>
{
    public async Task<GetByIdBudgetResponse> Handle(GetByIdBudgetQuery request, CancellationToken ct)
    {
        var budget = await db.Budgets
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == currentUser.UserId, ct)
            ?? throw new KeyNotFoundException($"Budget with ID {request.Id} not found.");

        var totalSpent = await db.Transactions
            .Where(x => x.UserId == budget.UserId
                && x.CategoryId == budget.CategoryId
                && x.TransactionDate.Month == budget.Month
                && x.TransactionDate.Year == budget.Year)
            .SumAsync(x => x.Amount, ct);

        return new GetByIdBudgetResponse(
            budget.Id,
            budget.CategoryId,
            budget.Category.Name,
            budget.Category.Type,
            budget.Amount,
            budget.Month,
            budget.Year,
            totalSpent,
            budget.Amount - totalSpent,
            Math.Round(totalSpent / budget.Amount * 100, 2));
    }
}