using System.Collections.Concurrent;
using PropertyRentalSystem.Application.Repositories;
using PropertyRentalSystem.Domain.Models;

namespace PropertyRentalSystem.Persistence.Repositories;

public class InMemoryPropertyRepository : IPropertyRepository
{
    private readonly ConcurrentDictionary<Guid, Property> _store = new();

    public Task<IEnumerable<Property>> GetAllAsync()
        => Task.FromResult<IEnumerable<Property>>(_store.Values.ToList());

    public Task<Property?> GetByIdAsync(Guid id)
    {
        _store.TryGetValue(id, out var property);
        return Task.FromResult(property);
    }

    public Task<Property> CreateAsync(Property property)
    {
        _store[property.Id] = property;
        return Task.FromResult(property);
    }

    public Task<Property> UpdateAsync(Property property)
    {
        _store[property.Id] = property;
        return Task.FromResult(property);
    }

    public Task DeleteAsync(Guid id)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
