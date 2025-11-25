using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.Services;
using BookHotelApi.Repository;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;

namespace IntegrationTests;

public class ExtraIntegrationTestsError : IClassFixture<DatabaseFixture>, IDisposable
{
    private readonly BookHotelApiContext _context_api;
    private readonly ExtraService _service;
    private readonly ExtraRepo _repository;

    public ExtraIntegrationTestsError(DatabaseFixture fixture)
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
    public void TestReadOneExtraNotExist()
    {
        // Initialisation
        int nonExistentId = 9999;

        // Action & Tests
        var result = _repository.GetExtraById(nonExistentId);

        // Le repository retourne null si l'extra n'existe pas
        Assert.Null(result);
    }

    [Fact]
    public void TestAddExtraWithSameName()
    {
        // Initialisation
        var extra1 = new Extra { ExtraName = "Petit déjeuner", ExtraDescription = "Buffet continental" };
        _context_api.Extras.Add(extra1);
        _context_api.SaveChanges();

        var duplicateExtra = new Extra
        {
            ExtraName = "Petit déjeuner",
            ExtraDescription = "Autre description"
        };

        // Action & Tests
        var exception = Assert.Throws<InvalidOperationException>(
            () => _service.AddExtra(duplicateExtra)
        );

        Assert.NotNull(exception.InnerException);
        Assert.IsType<ValidationException>(exception.InnerException);
        Assert.Contains("un extra avec le même nom existe déjà", exception.InnerException.Message.ToLower());
    }

    [Fact]
    public void TestUpdateExtraNotExist()
    {
        // Initialisation
        int nonExistentId = 9999;
        var updateDto = new ExtraReceiveDto
        {
            ExtraName = "Petit déjeuner",
            ExtraDescription = "Buffet continental"
        };

        // Action & Tests
        var exception = Assert.Throws<InvalidOperationException>(
            () => _service.UpdateExtra(nonExistentId, updateDto)
        );

        Assert.NotNull(exception.InnerException);
        Assert.IsType<KeyNotFoundException>(exception.InnerException);
        Assert.Equal("L'extra n'existe pas.", exception.InnerException.Message);
    }

    [Fact]
    public void TestDeleteExtraNotExist()
    {
        // Initialisation
        int nonExistentId = 9999;

        // Action & Tests
        var exception = Assert.Throws<KeyNotFoundException>(
            () => _service.DeleteExtra(nonExistentId)
        );

        Assert.NotNull(exception);
        Assert.Equal("L'extra n'existe pas.", exception.Message);
    }

    [Fact]
    public void TestBatchUpdateExtraNotExist()
    {
        // Initialisation
        var updates = new List<ExtraBatchUpdateDto>
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 9999,
                ExtraName = "Petit déjeuner",
                ExtraDescription = "Buffet continental"
            }
        };

        // Action & Tests
        var exception = Assert.Throws<KeyNotFoundException>(
            () => _service.UpdateExtras(updates)
        );

        Assert.NotNull(exception);
        Assert.Contains("L'extra avec l'ID 9999 n'existe pas.", exception.Message);
    }

    [Fact]
    public void TestBatchUpdateWithDuplicateIds()
    {
        // Initialisation
        var extra1 = new Extra { ExtraName = "Petit déjeuner", ExtraDescription = "Buffet continental" };
        _context_api.Extras.Add(extra1);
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
                ExtraId = extra1.ExtraId, // ID dupliqué
                ExtraName = "Autre nom",
                ExtraDescription = "Autre description"
            }
        };

        // Action
        // La logique actuelle ne vérifie pas les doublons, donc le dernier écrase le premier
        // On teste que cela fonctionne mais vérifie la dernière valeur
        _service.UpdateExtras(updates);

        // Tests
        var updatedExtra = _context_api.Extras.Find(extra1.ExtraId);
        Assert.NotNull(updatedExtra);
        // La dernière mise à jour devrait être appliquée
        Assert.Equal("Autre nom", updatedExtra.ExtraName);
    }

}

