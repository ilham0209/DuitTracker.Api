using DuitTracker.Api.Shared.Infrastructure.Persistence;
using DuitTracker.Api.Shared.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DuitTracker.Api.Features.PaymentMethods;

public record GetByIdPaymentMethodQuery(Guid Id) : IRequest<GetByIdPaymentMethodResponse>;

public record GetByIdPaymentMethodResponse(Guid Id, string Name);

public class GetByIdPaymentMethodHandler(DuitDbContext db, ICurrentUserService currentUser) : IRequestHandler<GetByIdPaymentMethodQuery, GetByIdPaymentMethodResponse>
{
    public async Task<GetByIdPaymentMethodResponse> Handle(GetByIdPaymentMethodQuery request, CancellationToken ct)
    {
        var paymentMethod = await db.PaymentMethods
            .FirstOrDefaultAsync(x => x.Id == request.Id && x.UserId == currentUser.UserId, ct)
            ?? throw new KeyNotFoundException($"Payment method with ID {request.Id} not found.");

        return new GetByIdPaymentMethodResponse(paymentMethod.Id, paymentMethod.Name);
    }
}