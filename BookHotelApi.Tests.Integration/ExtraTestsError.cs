using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using BookHotel.IntegrationTests.Helpers;
using BookHotelApi.Models;

namespace BookHotel.IntegrationTests;

public class ExtraTestsError : IAsyncLifetime
{
    private TestDbFixture _fixture = new();
    private HttpClient _client = null!;
    private BookHotelApiContext _context_api = null!;

    public async Task InitializeAsync()
    {
        await _fixture.InitializeAsync();
        _context_api = _fixture.Context;
        _client = TestClientHelper.CreateTestClient(_fixture.Context);
    }

    public async Task DisposeAsync()
    {
        await _fixture.DisposeAsync();
        _client.Dispose();
    }

    [Fact]
    public async void TestReadExtrasNull()
    {
        // Action
        var response = await _client.GetAsync("/extra");

        // Tests

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async void TestAddExtraWithSameName()
    {
        // Initialisation
        var extra1 = DefaultHelper.CreateExtra(_context_api, "Extra With Same Name");

        ExtraReceiveDto extra2 = new ExtraReceiveDto
        {
            ExtraName = extra1.ExtraName,
            ExtraDescription = "Autre description"
        };

        // Action
        var response = await _client.PostAsJsonAsync("/extra", extra2);

        // Tests
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var extras = _context_api.Extras.AsNoTracking().ToList();
        Assert.Single(extras);
    }

    public static IEnumerable<object[]> InvalidExtrasAdd =>
    new List<object[]>
    {
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "", // Nom trop court (min 3)
                ExtraDescription = "Description Valide",
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "AB", // Nom trop court (min 3)
                ExtraDescription = "Description Valide",
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Extra Name So Loooooooooooooooooooooooooooooooooooooooooooooooooooooooooooong",
                    // Nom trop long (max 50)
                ExtraDescription = "Description Valide",
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name (:>)", // Nom mauvais caractères
                ExtraDescription = "",
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "", // Description trop court (min 5)
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "Desc", // Description trop court (min 5)
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "Desciption !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!",
                    // description trop longue (max 100)
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "Desc <>", // Description mauvais caractère
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "Description Valide",
                ExtraPrice = -1 // chiffre négatif
            }
        }
    };
    [Theory]
    [MemberData(nameof(InvalidExtrasAdd))]
    public async void TestAddExtraBadFormat(ExtraReceiveDto invalidExtra)
    {
        // Action
        var response = await _client.PostAsJsonAsync("/extra", invalidExtra);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var extras = _context_api.Extras.AsNoTracking().ToList();
        Assert.Empty(extras);
    }

    [Fact]
    public async void TestUpdateExtraNotExist()
    {
        // Initialisation
        ExtraReceiveDto extraUpdate = new ExtraReceiveDto
        {
            ExtraName = "Petit déjeuner",
            ExtraDescription = "Buffet continental"
        };

        // Action
        var response = await _client.PutAsJsonAsync("/extra/999", extraUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var extras = _context_api.Extras.AsNoTracking().ToList();
        Assert.Empty(extras);
    }

    public static IEnumerable<object[]> InvalidExtrasUpdate =>
    new List<object[]>
    {
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "", // Nom trop court (min 3)
                ExtraDescription = "Description Valide",
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "AB", // Nom trop court (min 3)
                ExtraDescription = "Description Valide",
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Extra Name So Loooooooooooooooooooooooooooooooooooooooooooooooooooooooooooong",
                    // Nom trop long (max 50)
                ExtraDescription = "Description Valide",
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name (:>)", // Nom mauvais caractères
                ExtraDescription = "",
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "", // Description trop court (min 5)
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "Desc", // Description trop court (min 5)
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "Desciption !!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!",
                    // description trop longue (max 100)
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "Desc <>", // Description mauvais caractère
                ExtraPrice = 5
            }
        },
        new object[]
        {
            new ExtraReceiveDto
            {
                ExtraName = "Name Valide",
                ExtraDescription = "Description Valide",
                ExtraPrice = -1 // chiffre négatif
            }
        },
    };
    [Theory]
    [MemberData(nameof(InvalidExtrasUpdate))]
    public async void TestUpdateExtraBadFormat(ExtraReceiveDto invalidExtra)
    {
        // Initialisation
        Extra extra1 =  DefaultHelper.CreateExtra(_context_api);
        
        // Action
        var response = await _client.PostAsJsonAsync($"/extra/{extra1.ExtraId}", invalidExtra);

        // Tests
        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);

        var extras = await _context_api.Extras.AsNoTracking().ToListAsync();
        Assert.Equal(extra1.ExtraName, extras[0].ExtraName);
        Assert.Equal(extra1.ExtraDescription, extras[0].ExtraDescription);
        Assert.Equal(extra1.ExtraPrice, extras[0].ExtraPrice);
    }

    [Fact]
    public async void TestUpdateExtrasOneNotExist()
    {
        // Initialisation
        Extra extra1 = DefaultHelper.CreateExtra(_context_api);
        
        var extrasUpdate = new List<ExtraBatchUpdateDto>
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = extra1.ExtraId,
                ExtraName = "ExtraName Updated",
                ExtraDescription = "ExtraDescription Updated"
            },
            new ExtraBatchUpdateDto
            {
                ExtraId = 999,
                ExtraName = "Extra Not Exist",
                ExtraDescription = "Extra Not Exist"
            },
        };

        // Action
        var response = await _client.PutAsJsonAsync("/extra", extrasUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var updatedExtras = _context_api.Extras.AsNoTracking().ToList();
        
        Assert.Single(updatedExtras);

        Assert.Equal(extra1.ExtraName, updatedExtras[0].ExtraName);
        Assert.Equal(extra1.ExtraDescription, updatedExtras[0].ExtraDescription);
    }

    [Fact]
    public async void TestUpdateExtrasNotExist()
    {
        // Initialisation       
        var extrasUpdate = new List<ExtraBatchUpdateDto>
        {
            new ExtraBatchUpdateDto
            {
                ExtraId = 998,
                ExtraName = "ExtraName Updated",
                ExtraDescription = "ExtraDescription Updated"
            },
            new ExtraBatchUpdateDto
            {
                ExtraId = 999,
                ExtraName = "Extra Not Exist",
                ExtraDescription = "Extra Not Exist"
            },
        };

        // Action
        var response = await _client.PutAsJsonAsync("/extra", extrasUpdate);

        // Tests
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var updatedExtras = _context_api.Extras.AsNoTracking().ToList();
        
        Assert.Empty(updatedExtras);
    }

    [Fact]
    public async void TestDeleteExtraNotExist()
    {
        // Initialisation
        DefaultHelper.CreateExtra(_context_api);

        // Action
        var response = await _client.DeleteAsync($"/extra/999");

        // Tests
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var extras = await _context_api.Extras.AsNoTracking().ToListAsync();
        Assert.Single(extras);
    }

}

