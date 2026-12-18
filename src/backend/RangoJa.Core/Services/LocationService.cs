using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Services;

public sealed class LocationService : ILocationService
{
    private readonly ICountryRepository countries;
    private readonly IStateRepository states;
    private readonly ICityRepository cities;
    private readonly IUnitOfWork work;

    public LocationService(
        ICountryRepository countries,
        IStateRepository states,
        ICityRepository cities,
        IUnitOfWork work)
    {
        this.countries = countries;
        this.states = states;
        this.cities = cities;
        this.work = work;
    }
    public async Task<IReadOnlyList<CountryResponse>> GetCountryAsync()
    {
        return (await countries.GetAllAsync()).Select(x => new CountryResponse
        {
            Id = x.Id,
            Name = x.Name,
            Acronym = x.Acronym,
            Description = x.Description,
            CreatedAt = x.CreatedAt,
            ModifiedAt = x.ModifiedAt
        })
            .ToList();
    }

    public async Task<long> CreateCountryAsync(CreateCountryRequest request)
    {
        var entity = new Country();
        entity.Name = request.Name;
        entity.Acronym = request.Acronym;
        entity.Description = request.Description;
        countries.Insert(entity);
        await work.SaveAsync();
        return entity.Id;
    }

    public async Task<bool> UpdateCountryAsync(long id, UpdateCountryRequest request)
    {
        var entity = await countries.GetByIdAsync(id);
        if (entity is null)
        {
            return false;
        }

        entity.Name = request.Name;
        entity.Acronym = request.Acronym;
        entity.Description = request.Description;
        countries.Update(entity);
        await work.SaveAsync();
        return true;
    }

    public async Task<bool> DeleteCountryAsync(long id)
    {
        var x = await countries.GetByIdAsync(id);
        if (x is null)
        {
            return false;
        }

        countries.SoftDelete(x);
        await work.SaveAsync();
        return true;
    }

    public async Task<IReadOnlyList<StateResponse>> GetStateAsync(long? parentId)
    {
        return (await states.GetAllAsync()).Where(x => parentId == null || x.CountryId == parentId)
            .Select(x => new StateResponse
            {
                Id = x.Id,
                Name = x.Name,
                Acronym = x.Acronym,
                Description = x.Description,
                CountryId = x.CountryId,
                CreatedAt = x.CreatedAt,
                ModifiedAt = x.ModifiedAt
            })
            .ToList();
    }

    public async Task<long> CreateStateAsync(CreateStateRequest request)
    {
        if (await countries.GetByIdAsync(request.CountryId) is null)
        {
            throw new ArgumentException("Localidade pai não encontrada.");
        }

        var entity = new State();
        entity.Name = request.Name;
        entity.Acronym = request.Acronym;
        entity.Description = request.Description;
        entity.CountryId = request.CountryId;
        states.Insert(entity);
        await work.SaveAsync();
        return entity.Id;
    }

    public async Task<bool> UpdateStateAsync(long id, UpdateStateRequest request)
    {
        if (await countries.GetByIdAsync(request.CountryId) is null)
        {
            throw new ArgumentException("Localidade pai não encontrada.");
        }

        var entity = await states.GetByIdAsync(id);
        if (entity is null)
        {
            return false;
        }

        entity.Name = request.Name;
        entity.Acronym = request.Acronym;
        entity.Description = request.Description;
        entity.CountryId = request.CountryId;
        states.Update(entity);
        await work.SaveAsync();
        return true;
    }

    public async Task<bool> DeleteStateAsync(long id)
    {
        var x = await states.GetByIdAsync(id);
        if (x is null)
        {
            return false;
        }

        states.SoftDelete(x);
        await work.SaveAsync();
        return true;
    }

    public async Task<IReadOnlyList<CityResponse>> GetCityAsync(long? parentId)
    {
        return (await cities.GetAllAsync()).Where(x => parentId == null || x.StateId == parentId)
            .Select(x => new CityResponse
            {
                Id = x.Id,
                Name = x.Name,
                Acronym = x.Acronym,
                Description = x.Description,
                StateId = x.StateId,
                IBGE = x.IBGE,
                CreatedAt = x.CreatedAt,
                ModifiedAt = x.ModifiedAt
            })
            .ToList();
    }

    public async Task<long> CreateCityAsync(CreateCityRequest request)
    {
        if (await states.GetByIdAsync(request.StateId) is null)
        {
            throw new ArgumentException("Localidade pai não encontrada.");
        }

        var entity = new City();
        entity.Name = request.Name;
        entity.Acronym = request.Acronym;
        entity.Description = request.Description;
        entity.StateId = request.StateId;
        entity.IBGE = request.IBGE;
        cities.Insert(entity);
        await work.SaveAsync();
        return entity.Id;
    }

    public async Task<bool> UpdateCityAsync(long id, UpdateCityRequest request)
    {
        if (await states.GetByIdAsync(request.StateId) is null)
        {
            throw new ArgumentException("Localidade pai não encontrada.");
        }

        var entity = await cities.GetByIdAsync(id);
        if (entity is null)
        {
            return false;
        }

        entity.Name = request.Name;
        entity.Acronym = request.Acronym;
        entity.Description = request.Description;
        entity.StateId = request.StateId;
        entity.IBGE = request.IBGE;
        cities.Update(entity);
        await work.SaveAsync();
        return true;
    }

    public async Task<bool> DeleteCityAsync(long id)
    {
        var x = await cities.GetByIdAsync(id);
        if (x is null)
        {
            return false;
        }

        cities.SoftDelete(x);
        await work.SaveAsync();
        return true;
    }
}
