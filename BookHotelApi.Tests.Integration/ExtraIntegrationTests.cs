using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;

namespace IntegrationTests;

public class ExtraIntegrationTests : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly ExtraService _service;
    private readonly ExtraRepo _repository;

    public ExtraIntegrationTests(DatabaseFixture fixture)
    {
        var options = new DbContextOptionsBuilder<BookHotelApiContext>()
            .UseNpgsql(fixture._connectionString)
            .Options;

        _context_api = new BookHotelApiContext(options);
        _repository = new ExtraRepo(_context_api);
        _service = new ExtraService(_repository);
    }

    public void Dispose()
    {
        _context_api.Extras.RemoveRange(_context_api.Extras.ToList());
        _context_api.SaveChanges();
    }

    [Fact]
    public void TestAddExtra()
    {
        var extra = new Extra
        {
            ExtraName = "Petit déjeuner",
            ExtraDescription = "Buffet continental avec viennoiseries"
        };

        _service.AddExtra(extra);

        // verif que l'extra a bien été ajouté
        var extras = _context_api.Extras.ToList();
        Assert.Single(extras);
        Assert.Equal("Petit déjeuner", extras[0].ExtraName);
        Assert.Equal("Buffet continental avec viennoiseries", extras[0].ExtraDescription);
    }

    [Fact]
    public void TestReadExtras()
    {
        // Initialisation
        var extra1 = new Extra { ExtraName = "Petit déjeuner", ExtraDescription = "Buffet continental" };
        var extra2 = new Extra { ExtraName = "Parking", ExtraDescription = "Place de parking privée" };
        _context_api.Extras.AddRange(extra1, extra2);
        _context_api.SaveChanges();

        // Action
        var result = _service.GetExtras();

        // Tests
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void TestReadOneExtra()
    {
        // Initialisation
        var extra = new Extra { ExtraName = "Petit déjeuner", ExtraDescription = "Buffet continental" };
        _context_api.Extras.Add(extra);
        _context_api.SaveChanges();

        // Action
        var result = _repository.GetExtraById(extra.ExtraId);

        // Tests
        Assert.NotNull(result);
        Assert.Equal("Petit déjeuner", result.ExtraName);
        Assert.Equal("Buffet continental", result.ExtraDescription);
    }

    [Fact]
    public void TestUpdateExtra()
    {
        // Initialisation
        var extra = new Extra { ExtraName = "Petit déjeuner", ExtraDescription = "Buffet continental" };
        _context_api.Extras.Add(extra);
        _context_api.SaveChanges();

        var updateDto = new ExtraReceiveDto
        {
            ExtraName = "Petit déjeuner complet",
            ExtraDescription = "Buffet continental avec œufs et bacon"
        };

        // Action
        _service.UpdateExtra(extra.ExtraId, updateDto);

        // Tests
        var updatedExtra = _context_api.Extras.Find(extra.ExtraId);
        Assert.NotNull(updatedExtra);
        Assert.Equal("Petit déjeuner complet", updatedExtra.ExtraName);
        Assert.Equal("Buffet continental avec œufs et bacon", updatedExtra.ExtraDescription);
    }

    [Fact]
    public void TestDeleteExtra()
    {
        // Initialisation
        var extra = new Extra { ExtraName = "Petit déjeuner", ExtraDescription = "Buffet continental" };
        _context_api.Extras.Add(extra);
        _context_api.SaveChanges();

        // Action
        _service.DeleteExtra(extra.ExtraId);

        // Tests
        var extras = _context_api.Extras.ToList();
        Assert.Empty(extras);
    }

    [Fact]
    public void TestBatchUpdateExtras()
    {
        // Initialisation
        var extra1 = new Extra { ExtraName = "Petit déjeuner", ExtraDescription = "Buffet continental" };
        var extra2 = new Extra { ExtraName = "Parking", ExtraDescription = "Place de parking privée" };
        _context_api.Extras.AddRange(extra1, extra2);
        _context_api.SaveChanges();

        var updates = new List<ExtraBatchUpdateDto>
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = extra1.ExtraId,
                ExtraName = "Petit déjeuner complet",
                ExtraDescription = "Buffet continental avec œufs"
            },
            new ExtraBatchUpdateDto
            {
                ExtraId = extra2.ExtraId,
                ExtraName = "Parking sécurisé",
                ExtraDescription = "Place de parking privée et sécurisée"
            }
        };

        // Action
        _service.UpdateExtras(updates);

        // Tests
        var updatedExtras = _context_api.Extras.ToList();
        Assert.Equal(2, updatedExtras.Count);
        Assert.Contains(updatedExtras, e => e.ExtraName == "Petit déjeuner complet");
        Assert.Contains(updatedExtras, e => e.ExtraName == "Parking sécurisé");
    }
}

