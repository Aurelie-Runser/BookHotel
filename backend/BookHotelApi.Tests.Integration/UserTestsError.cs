using Microsoft.EntityFrameworkCore;
using BookHotelApi.Data;
using BookHotelApi.DTOs;
using System.Net.Http.Json;
using System.Net;
using System.Text.Json;
using BookHotel.IntegrationTests.Helpers;
using BookHotelApi.Models;
using Microsoft.IdentityModel.Tokens;

namespace BookHotel.IntegrationTests;

public class UserTestsError : IAsyncLifetime
{
    private TestDbFixture _fixture = new();
    private HttpClient _client = null!;
    private BookHotelApiContext _context_api = null!;
    private User _user = null!;

    public async Task InitializeAsync()
    {
        await _fixture.InitializeAsync();
        _context_api = _fixture.Context;
        _client = TestClientHelper.CreateTestClient(_fixture.Context);
        _user = _fixture.TestUser;
    }

    public async Task DisposeAsync()
    {
        await _fixture.DisposeAsync();
        _client.Dispose();
    }

    public static IEnumerable<object[]> endpoint =>
    new List<object[]>
    {
        new object[] { "GET PROFIL" },
        new object[] { "LOGIN" },
        new object[] { "UPDATE" },
        new object[] { "DELETE" },
    };
    [Theory]
    [MemberData(nameof(endpoint))]
    public async void TestUserNotExist(string endpoint)
    {
        // Initiation
        _context_api.Users.Remove(_user);
        await _context_api.SaveChangesAsync();

        var response = await _client.GetAsync("/user/profil");
        
        // Action
        if(endpoint == "GET PROFIL")
        {
            response = await _client.GetAsync("/user/profil");
        }
        else if(endpoint == "LOGIN")
        {
            var userLogin = new UserLoginDto
            {
                Email = _user.UserEmail,
                Password = "password123!"
            };
            response = await _client.PostAsJsonAsync("/user/login", userLogin);
        }
        else if(endpoint == "UPDATE")
        {
            var userUpdate = new UserUpdateDto
            {
                UserLastname = "LastnameUpdate",
                UserFirstname = "FirstnameUpdate",
                UserEmail = "user@newmail.fr",
                UserPassword = "password Upadated 1!"
            };
            response = await _client.PutAsJsonAsync($"/user", userUpdate);
        }
        else if(endpoint == "DELETE")
        {
            response = await _client.DeleteAsync("/user");
        }

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var usersEmpty = await _context_api.Users.AsNoTracking().ToListAsync();
        Assert.Empty(usersEmpty);
    }

    [Fact]
    public async void TestUserFailLogin()
    {
        // Initiation
        _context_api.Users.Remove(_user);
        await _context_api.SaveChangesAsync();

        
        // Action
        var userLogin = new UserLoginDto
        {
            Email = _user.UserEmail,
            Password = "bad password"
        };
        var response = await _client.PostAsJsonAsync("/user/login", userLogin);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    public static IEnumerable<object[]> InvalidUsersAdd =>
    new List<object[]>
    {
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "", // nom ne peut pas être vide
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "A", // nom trop court (min 2)
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "ABCDEFGHIJKLMNOPQRSTUVWXYZ", // nom trop long (min 20)
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lala ?!:", // caractères non permis
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "", // prenom ne peut pas être vide
                UserEmail = "user.add@mail.fr",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "A", // prenom trop court (min 2)
                UserEmail = "user.add@mail.fr",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "ABCDEFGHIJKLMNOPQRSTUVWXYZ", // prenom trop long (min 20)
                UserEmail = "user.add@mail.fr",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Lala ?!:", // caractères non permis
                UserEmail = "user.add@mail.fr",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "", // email requis
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = null!, // email déjà utilisé (dois être unique)
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "email Non Valide",
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "a@a.d", // email trop court (min 6)
                UserPassword = "password123!"
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "" // mdp requis
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "ab" // mdp trop court (min 12)
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "ABCDEFGHIJKLMNOPQRSTUVWXYZ!" // mdp sans chiffre
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1" // mdp sans caractère spéciaux
            }
        },
        new object[]
        {
            new UserCreateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "1234567890!?" // mdp sans lettre
            }
        },
    };
    [Theory]
    [MemberData(nameof(InvalidUsersAdd))]
    public async Task TestAddUserBadFormat(UserCreateDto userInvalid)
    {
        // Initialisation
        if(userInvalid.UserEmail == null)
            userInvalid.UserEmail = _user.UserEmail;
        
        // Action
        var response = await _client.PostAsJsonAsync("/user", userInvalid);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var userList = await _context_api.Users.AsNoTracking().ToListAsync();
        Assert.Single(userList);
    }

    public static IEnumerable<object[]> InvalidUsersUpdate =>
    new List<object[]>
    {
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "", // nom ne peut pas être vide
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "A", // nom trop court (min 2)
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "ABCDEFGHIJKLMNOPQRSTUVWXYZ", // nom trop long (min 20)
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lala ?!:", // caractères non permis
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "", // prenom ne peut pas être vide
                UserEmail = "user.add@mail.fr",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "A", // prenom trop court (min 2)
                UserEmail = "user.add@mail.fr",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "ABCDEFGHIJKLMNOPQRSTUVWXYZ", // prenom trop long (min 20)
                UserEmail = "user.add@mail.fr",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Lala ?!:", // caractères non permis
                UserEmail = "user.add@mail.fr",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "", // email requis
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = null!, // email déjà utilisé (dois être unique)
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "email Non Valide",
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "a@a.d", // email trop court (min 6)
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "u@a.f", // email trop court (min 6)
                UserPassword = null
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "ab" // mdp trop court (min 12)
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "ABCDEFGHIJKLMNOPQRSTUVWXYZ!" // mdp sans chiffre
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "ABCDEFGHIJKLMNOPQRSTUVWXYZ1" // mdp sans caractère spéciaux
            }
        },
        new object[]
        {
            new UserUpdateDto
            {
                UserLastname = "Lastname Add",
                UserFirstname = "Firstname Add",
                UserEmail = "user.add@mail.fr",
                UserPassword = "1234567890!?" // mdp sans lettre
            }
        },
    };
    [Theory]
    [MemberData(nameof(InvalidUsersUpdate))]
    public async void TestUpdateUserBadFormat(UserUpdateDto userInvalid)
    {
        // Initialisation

        if(userInvalid.UserEmail == null)
        {
            var userOther = DefaultHelper.CreateUser(_context_api);
            userInvalid.UserEmail = userOther.UserEmail;
        }
        
        // Action
        var response = await _client.PutAsJsonAsync("/user", userInvalid);

        // Tests
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var userInDb = await _context_api.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == _user.UserId);
        Assert.NotNull(userInDb);
        Assert.Equal(_user.UserFirstname, userInDb.UserFirstname);
        Assert.Equal(_user.UserLastname, userInDb.UserLastname);
        Assert.Equal(_user.UserEmail, userInDb.UserEmail);
        Assert.Equal(_user.UserPassword, userInDb.UserPassword);
    }

}
