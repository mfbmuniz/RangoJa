using System;
using System.Collections.Generic;
using System.Text;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Services;

public class HealthService : IHealthService
{
    private readonly IHealthRepository _repository;

    public HealthService(IHealthRepository repository)
    {
        _repository = repository;
    }

    public HealthTestResponse Insert(HealthTestRequest request)
    {
        var entity = new HealthTest
        {
            Mensagem = request.Mensagem
                .Trim()
                .ToUpperInvariant()
        };

        var result = _repository.Insert(entity);

        return new HealthTestResponse
        {
            Id = result.Id,
            Mensagem = result.Mensagem
        };
    }

    public IEnumerable<HealthTestResponse> GetAll()
    {
        return _repository.GetAll()
            .Select(entity => new HealthTestResponse
            {
                Id = entity.Id,
                Mensagem = entity.Mensagem
            })
            .ToList();
    }
}
