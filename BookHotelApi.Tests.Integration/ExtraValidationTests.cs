using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;

namespace IntegrationTests;

public class ExtraValidationTests
{
    // test validation
    public static IEnumerable<object[]> InvalidExtrasCreate =>
    new List<object[]>
    {
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "AB", // nom trop court (min 3)
                ExtraDescription = "Description valide pour le test"
            },
            "Le nom doit contenir entre 3 et 50 caractères."
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Nom qui est beaucoup beaucoup trop long pour validation de 50 caractères maximum ici", // nom trop long (max 50)
                ExtraDescription = "Description valide pour le test"
            },
            "Le nom doit contenir entre 3 et 50 caractères."
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "", // nom vide
                ExtraDescription = "Description valide pour le test"
            },
            "Le nom est requis."
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Nom valide",
                ExtraDescription = "Desc" // description trop courte (min 5)
            },
            "La description doit contenir entre 5 et 100 caractères."
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Nom valide",
                ExtraDescription = "" // description vide
            },
            "La description est requise."
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Nom valide",
                ExtraDescription = new string('x', 101) // description trop longue (max 100)
            },
            "La description doit contenir entre 5 et 100 caractères."
        },
    };

    [Theory]
    [MemberData(nameof(InvalidExtrasCreate))]
    public void TestAddExtraBadFormat(ExtraReceiveDto invalidExtra, string expectedErrorMessage)
    {
        var ctx = new ValidationContext(invalidExtra);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(invalidExtra, ctx, results, true);

        Assert.False(isValid);
        Assert.NotEmpty(results);
        
        var errMsg = results.First().ErrorMessage;
        Assert.NotNull(errMsg);
        Assert.Contains(expectedErrorMessage, errMsg);
    }

    public static IEnumerable<object[]> InvalidExtrasUpdate =>
    new List<object[]>
    {
        new object[]
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 1,
                ExtraName = "AB", // nom trop court (min 3)
                ExtraDescription = "Description valide pour le test"
            },
            "Le nom doit contenir entre 3 et 50 caractères."
        },
        new object[]
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 1,
                ExtraName = "Nom qui est beaucoup beaucoup trop long pour validation de 50 caractères maximum ici", // nom trop long (max 50)
                ExtraDescription = "Description valide pour le test"
            },
            "Le nom doit contenir entre 3 et 50 caractères."
        },
        new object[]
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 1,
                ExtraName = "", // nom vide
                ExtraDescription = "Description valide pour le test"
            },
            "Le nom est requis."
        },
        new object[]
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 1,
                ExtraName = "Nom valide",
                ExtraDescription = "Desc" // description trop courte (min 5)
            },
            "La description doit contenir entre 5 et 100 caractères."
        },
        new object[]
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 1,
                ExtraName = "Nom valide",
                ExtraDescription = "" // description vide
            },
            "La description est requise."
        },
        new object[]
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 1,
                ExtraName = "Nom valide",
                ExtraDescription = new string('x', 101) // description trop longue (max 100)
            },
            "La description doit contenir entre 5 et 100 caractères."
        },
    };

    [Theory]
    [MemberData(nameof(InvalidExtrasUpdate))]
    public void TestUpdateExtraBadFormat(ExtraBatchUpdateDto invalidExtra, string expectedErrorMessage)
    {
        var ctx = new ValidationContext(invalidExtra);
        var results = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(invalidExtra, ctx, results, true);

        Assert.False(isValid);
        Assert.NotEmpty(results);
        var errMsg = results.First().ErrorMessage;
        Assert.NotNull(errMsg);
        Assert.Contains(expectedErrorMessage, errMsg);
    }
}

