using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.Core.Services;

public sealed class SalesChannelService : ISalesChannelService
{
    private readonly ISalesChannelRepository _repository;

    public SalesChannelService(ISalesChannelRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<SalesChannelResponse>> GetAllAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var channels = await _repository.GetAllAsync(
            cancellationToken: cancellationToken);

        return channels.Select(channel => new SalesChannelResponse
        {
            Id = channel.Id,
            Name = channel.Name,
            CreatedAt = channel.CreatedAt,
            ModifiedAt = channel.ModifiedAt,
            DeletedAt = channel.DeletedAt
        }).ToList();
    }

    public async Task<IReadOnlyList<SalesChannelResponse>> GetAvailableAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return await GetAllAsync(callerUserId, cancellationToken);
    }

    public async Task<SalesChannelResponse> GetByIdAsync(
        long id,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var channel = await _repository.GetByIdAsync(
            id,
            cancellationToken: cancellationToken);

        if (channel is null)
        {
            throw new KeyNotFoundException($"Canal de venda {id} não encontrado.");
        }

        return new SalesChannelResponse
        {
            Id = channel.Id,
            Name = channel.Name,
            CreatedAt = channel.CreatedAt,
            ModifiedAt = channel.ModifiedAt,
            DeletedAt = channel.DeletedAt
        };
    }
}
