using PropertyRentalSystem.Domain.Models;
using PropertyRentalSystem.Persistence.Repositories;

namespace PropertyRentalSystem.Persistence.Tests.Repositories;

public class InMemoryPropertyRepositoryTests
{
    private readonly InMemoryPropertyRepository _repository = new();

    private static Property BuildProperty() => new()
    {
        Id = Guid.NewGuid(),
        Title = "Test Property",
        AddressLine = "123 Main St",
        City = "Springfield",
        State = "IL",
        ZipCode = "62701",
        Country = "USA",
        PricePerNight = 100m,
        MaxGuests = 4,
        IsActive = true,
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    // ── GetAllAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsEmpty_WhenNoPropertiesAdded()
    {
        var result = await _repository.GetAllAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllAddedProperties()
    {
        var p1 = BuildProperty();
        var p2 = BuildProperty();
        var p3 = BuildProperty();

        await _repository.CreateAsync(p1);
        await _repository.CreateAsync(p2);
        await _repository.CreateAsync(p3);

        var result = (await _repository.GetAllAsync()).ToList();

        Assert.Equal(3, result.Count);
        Assert.Contains(result, p => p.Id == p1.Id);
        Assert.Contains(result, p => p.Id == p2.Id);
        Assert.Contains(result, p => p.Id == p3.Id);
    }

    // ── GetByIdAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenPropertyDoesNotExist()
    {
        var result = await _repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProperty_WhenPropertyExists()
    {
        var property = BuildProperty();
        await _repository.CreateAsync(property);

        var result = await _repository.GetByIdAsync(property.Id);

        Assert.NotNull(result);
        Assert.Equal(property.Id, result.Id);
        Assert.Equal(property.Title, result.Title);
        Assert.Equal(property.City, result.City);
        Assert.Equal(property.PricePerNight, result.PricePerNight);
    }

    // ── CreateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ReturnsCreatedProperty()
    {
        var property = BuildProperty();

        var result = await _repository.CreateAsync(property);

        Assert.Equal(property.Id, result.Id);
        Assert.Equal(property.Title, result.Title);
    }

    [Fact]
    public async Task CreateAsync_MakesPropertyRetrievableById()
    {
        var property = BuildProperty();
        await _repository.CreateAsync(property);

        var found = await _repository.GetByIdAsync(property.Id);

        Assert.NotNull(found);
        Assert.Equal(property.Id, found.Id);
    }

    [Fact]
    public async Task CreateAsync_OverwritesExistingEntry_WhenSameIdUsed()
    {
        var property = BuildProperty();
        await _repository.CreateAsync(property);

        property.Title = "Overwritten Title";
        await _repository.CreateAsync(property);

        var all = (await _repository.GetAllAsync()).ToList();
        Assert.Single(all);
        Assert.Equal("Overwritten Title", all[0].Title);
    }

    // ── UpdateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedProperty()
    {
        var property = BuildProperty();
        await _repository.CreateAsync(property);

        property.Title = "Updated Title";
        property.PricePerNight = 250m;

        var result = await _repository.UpdateAsync(property);

        Assert.Equal("Updated Title", result.Title);
        Assert.Equal(250m, result.PricePerNight);
    }

    [Fact]
    public async Task UpdateAsync_PersistsChanges_WhenRetrievedAgain()
    {
        var property = BuildProperty();
        await _repository.CreateAsync(property);

        property.Title = "Persisted Update";
        await _repository.UpdateAsync(property);

        var updated = await _repository.GetByIdAsync(property.Id);
        Assert.NotNull(updated);
        Assert.Equal("Persisted Update", updated.Title);
    }

    // ── DeleteAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_RemovesProperty_WhenPropertyExists()
    {
        var property = BuildProperty();
        await _repository.CreateAsync(property);

        await _repository.DeleteAsync(property.Id);

        var result = await _repository.GetByIdAsync(property.Id);
        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_DoesNotThrow_WhenPropertyDoesNotExist()
    {
        var exception = await Record.ExceptionAsync(
            () => _repository.DeleteAsync(Guid.NewGuid()));

        Assert.Null(exception);
    }

    [Fact]
    public async Task DeleteAsync_OnlyRemovesSpecifiedProperty()
    {
        var p1 = BuildProperty();
        var p2 = BuildProperty();

        await _repository.CreateAsync(p1);
        await _repository.CreateAsync(p2);

        await _repository.DeleteAsync(p1.Id);

        var remaining = (await _repository.GetAllAsync()).ToList();
        Assert.Single(remaining);
        Assert.Equal(p2.Id, remaining[0].Id);
    }
}
