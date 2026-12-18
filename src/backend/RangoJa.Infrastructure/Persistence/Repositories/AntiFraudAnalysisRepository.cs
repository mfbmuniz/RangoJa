using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class AntiFraudAnalysisRepository(RangoJaDbContext context) : Repository<AntiFraudAnalysis>(context), IAntiFraudAnalysisRepository
{
}
