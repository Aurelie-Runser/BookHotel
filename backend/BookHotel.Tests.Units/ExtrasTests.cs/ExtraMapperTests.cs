using System.ComponentModel.DataAnnotations;
using BookHotelApi.DTOs;
using BookHotelApi.Models;
using Xunit;

namespace BookHotel.UnitTests;

public class ExtraMapperTests
{
    [Fact]
    public void ToExtraDto_Should_Map_All_Fields()
    {
        // ARRANGE
        var extra = new Extra
        {
            ExtraId = 1,
            ExtraName = "Petit-déjeuner",
            ExtraDescription = "Buffet complet",
            ExtraPrice = 15.5
        };

        // ACT
        var dto = ExtraMapper.ToExtraDto(extra);

        // ASSERT
        Assert.Equal(extra.ExtraId, dto.ExtraId);
        Assert.Equal(extra.ExtraName, dto.ExtraName);
        Assert.Equal(extra.ExtraDescription, dto.ExtraDescription);
        Assert.Equal(extra.ExtraPrice, dto.ExtraPrice);
    }

    [Fact]
    public void ToExtraEntity_Should_Map_All_Fields()
    {
        // ARRANGE
        var dto = new ExtraReceiveDto
        {
            ExtraName = "Spa",
            ExtraDescription = "Accès spa illimité",
            ExtraPrice = 30
        };

        // ACT
        var entity = ExtraMapper.ToExtraEntity(dto);

        // ASSERT
        Assert.Equal(dto.ExtraName, entity.ExtraName);
        Assert.Equal(dto.ExtraDescription, entity.ExtraDescription);
        Assert.Equal(dto.ExtraPrice, entity.ExtraPrice);
    }

    [Fact]
    public void UpdateExtraEntity_Should_Update_All_Fields()
    {
        // ARRANGE
        var entity = new Extra
        {
            ExtraId = 1,
            ExtraName = "Old",
            ExtraDescription = "Old desc",
            ExtraPrice = 10
        };

        var dto = new ExtraReceiveDto
        {
            ExtraName = "New",
            ExtraDescription = "New desc",
            ExtraPrice = 25
        };

        // ACT
        ExtraMapper.UpdateExtraEntity(entity, dto);

        // ASSERT
        Assert.Equal("New", entity.ExtraName);
        Assert.Equal("New desc", entity.ExtraDescription);
        Assert.Equal(25, entity.ExtraPrice);
    }

    private IList<ValidationResult> Validate(object obj)
    {
        var results = new List<ValidationResult>();
        var context = new ValidationContext(obj);

        Validator.TryValidateObject(obj, context, results, true);

        return results;
    }

    [Fact]
    public void ExtraReceiveDto_Should_Be_Invalid_When_Name_Is_Too_Short()
    {
        // ARRANGE
        var dto = new ExtraReceiveDto
        {
            ExtraName = "AB",
            ExtraDescription = "Description valide",
            ExtraPrice = 10
        };

        // ACT
        var result = Validate(dto);

        // ASSERT
        Assert.Contains(result, r =>
            r.ErrorMessage == "Le nom doit contenir entre 3 et 50 caractères.");
    }

    [Fact]
    public void ExtraReceiveDto_Should_Be_Invalid_When_Description_Is_Too_Short()
    {
        // ARRANGE
        var dto = new ExtraReceiveDto
        {
            ExtraName = "Spa Deluxe",
            ExtraDescription = "1234",
            ExtraPrice = 10
        };

        // ACT
        var result = Validate(dto);

        // ASSERT
        Assert.Contains(result, r =>
            r.ErrorMessage == "La description doit contenir entre 5 et 100 caractères.");
    }

    [Fact]
    public void ExtraReceiveDto_Should_Be_Invalid_When_Price_Is_Zero()
    {
        // ARRANGE
        var dto = new ExtraReceiveDto
        {
            ExtraName = "Spa",
            ExtraDescription = "Description valide",
            ExtraPrice = 0
        };

        // ACT
        var result = Validate(dto);

        // ASSERT
        Assert.Contains(result, r =>
            r.ErrorMessage == "Le prix doit être positif");
    }

    [Fact]
    public void Extra_Model_Should_Be_Invalid_When_Name_Is_Invalid()
    {
        // ARRANGE
        var extra = new Extra
        {
            ExtraName = "AB",
            ExtraDescription = "Description valide",
            ExtraPrice = 10
        };

        // ACT
        var result = Validate(extra);

        // ASSERT
        Assert.Contains(result, r =>
            r.ErrorMessage == "Le nom doit contenir entre 3 et 50 charactères.");
    }

    [Fact]
    public void Extra_Model_Should_Be_Invalid_When_Price_Is_Negative()
    {
        // ARRANGE
        var extra = new Extra
        {
            ExtraName = "Spa",
            ExtraDescription = "Description valide",
            ExtraPrice = -5
        };

        // ACT
        var result = Validate(extra);

        // ASSERT
        Assert.Contains(result, r =>
            r.ErrorMessage == "Le prix doit être positif");
    }
}