using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class PaymentReceiptRepository(RangoJaDbContext context) : Repository<PaymentReceipt>(context), IPaymentReceiptRepository
{
}
