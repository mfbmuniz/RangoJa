using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.Core.Services;

public sealed class GlobalConfigurationService : IGlobalConfigurationService
{
    private readonly IGlobalConfigurationRepository _repository;

    public GlobalConfigurationService(IGlobalConfigurationRepository repository)
    {
        _repository = repository;
    }

    public async Task<GlobalConfigurationResponse> GetAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var configurations = await _repository.GetAllAsync(
            cancellationToken: cancellationToken);
        var configuration = configurations.FirstOrDefault();

        if (configuration is null)
        {
            throw new KeyNotFoundException("A configuração global não foi encontrada.");
        }

        return new GlobalConfigurationResponse
        {
            Id = configuration.Id,
            ServiceTax = configuration.ServiceTax,
            MaxDeliveryRadius = configuration.MaxDeliveryRadius,
            CreatedAt = configuration.CreatedAt,
            ModifiedAt = configuration.ModifiedAt,
            DeletedAt = configuration.DeletedAt
        };
    }

    public Task<GlobalConfigurationResponse> UpdateAsync(
        UpdateGlobalConfigurationRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException(
            "A atualização da configuração global está reservada à implementação manual do Singleton do RF03.");
    }
}
