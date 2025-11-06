using Generic_Library_Prog24.Controllers;
using Generic_Library_Prog24.Dtos;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Generic_Library_Prog24.Tests.Controllers
{
    public class UsersControllerTests
    {
        // -----------------------------
        // Existing tests
        // -----------------------------
        [Theory]
        [MemberData(nameof(TestData.UserNames50), MemberType = typeof(TestData))]
        public async Task CreateUser_ReturnsCreated(string name)
        {
            using var db = TestHelpers.CreateContext();
            var controller = new UsersController(db);

            var dto = new UserCreateDto { Name = name };
            var action = await controller.Post(dto);

            var created = Assert.IsType<CreatedAtActionResult>(action.Result);
            var read = Assert.IsType<UserReadDto>(created.Value);
            Assert.Equal(name, read.Name);
        }

        [Fact]
        public async Task DeleteUser_NoItems_Succeeds()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db, "deleteme");

            var controller = new UsersController(db);
            var result = await controller.Delete(user.Id);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteUser_WithItems_ReturnsBadRequest()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db, "owner");
            var title = TestHelpers.CreateTitle(db, "T1");
            TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "c");

            var controller = new UsersController(db);
            var result = await controller.Delete(user.Id);

            Assert.IsType<BadRequestObjectResult>(result);
        }

        // -----------------------------
        // New tests for remaining coverage
        // -----------------------------

        [Fact]
        public async Task GetAllUsers_ReturnsAllUsers()
        {
            using var db = TestHelpers.CreateContext();
            var u1 = TestHelpers.CreateUser(db, "Alice");
            var u2 = TestHelpers.CreateUser(db, "Bob");

            var controller = new UsersController(db);
            var result = await controller.Get();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var users = Assert.IsAssignableFrom<IEnumerable<UserReadDto>>(ok.Value);

            Assert.Contains(users, u => u.Name == "Alice");
            Assert.Contains(users, u => u.Name == "Bob");
        }

        [Fact]
        public async Task GetUserById_ExistingUser_ReturnsUser()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db, "Charlie");

            var controller = new UsersController(db);
            var result = await controller.Get(user.Id);

            var dto = Assert.IsType<UserReadDto>(result.Value);
            Assert.Equal("Charlie", dto.Name);
        }

        [Fact]
        public async Task GetUserById_NonExistingUser_ReturnsNotFound()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new UsersController(db);

            var result = await controller.Get(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task DeleteUser_NonExisting_ReturnsNotFound()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new UsersController(db);

            var result = await controller.Delete(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateUser_NameNull_ReturnsCreatedWithEmptyName()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new UsersController(db);

            var dto = new UserCreateDto { Name = null };
            var action = await controller.Post(dto);

            var created = Assert.IsType<CreatedAtActionResult>(action.Result);
            var read = Assert.IsType<UserReadDto>(created.Value);

            Assert.Equal(string.Empty, read.Name);
        }

        [Fact]
        public async Task GetUserById_UserWithNullLibraryItems_ReturnsUserWithZeroCount()
        {
            using var db = TestHelpers.CreateContext();
            var user = new Generic_Library_Prog24.Models.User
            {
                Id = Guid.NewGuid(),
                Name = "NullLibraryUser",
                LibraryItems = null
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();

            var controller = new UsersController(db);
            var result = await controller.Get(user.Id);

            var dto = Assert.IsType<UserReadDto>(result.Value);
            Assert.Equal("NullLibraryUser", dto.Name);
            Assert.Equal(0, dto.LibraryItemsCount);
        }

        [Fact]
        public async Task GetAllUsers_UserWithNullNameAndNullLibraryItems_ReturnsSafeDto()
        {
            using var db = TestHelpers.CreateContext();
            var user = new Generic_Library_Prog24.Models.User
            {
                Id = Guid.NewGuid(),
                Name = null,
                LibraryItems = null
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();

            var controller = new UsersController(db);
            var result = await controller.Get();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var users = Assert.IsAssignableFrom<IEnumerable<UserReadDto>>(ok.Value);

            var dto = users.First(u => u.Id == user.Id);
            Assert.Equal(string.Empty, dto.Name);
            Assert.Equal(0, dto.LibraryItemsCount);
        }

        [Fact]
        public async Task DeleteUser_LibraryItemsNull_Succeeds()
        {
            using var db = TestHelpers.CreateContext();
            var user = new Generic_Library_Prog24.Models.User
            {
                Id = Guid.NewGuid(),
                Name = "NullItems",
                LibraryItems = null
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();

            var controller = new UsersController(db);
            var result = await controller.Delete(user.Id);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteUser_LibraryItemsEmpty_Succeeds()
        {
            using var db = TestHelpers.CreateContext();
            var user = new Generic_Library_Prog24.Models.User
            {
                Id = Guid.NewGuid(),
                Name = "EmptyItems",
                LibraryItems = new List<Generic_Library_Prog24.Models.LibraryItem>()
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();

            var controller = new UsersController(db);
            var result = await controller.Delete(user.Id);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteUser_LibraryItemsNotEmpty_ReturnsBadRequest()
        {
            using var db = TestHelpers.CreateContext();
            var user = new Generic_Library_Prog24.Models.User
            {
                Id = Guid.NewGuid(),
                Name = "Owner",
                LibraryItems = new List<Generic_Library_Prog24.Models.LibraryItem>
                {
                    new Generic_Library_Prog24.Models.LibraryItem()
                }
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();

            var controller = new UsersController(db);
            var result = await controller.Delete(user.Id);

            var badRequest = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("library items", badRequest.Value.ToString(), StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task CreateUser_NameEmpty_ReturnsCreatedWithEmptyString()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new UsersController(db);

            var dto = new UserCreateDto { Name = string.Empty };
            var action = await controller.Post(dto);

            var created = Assert.IsType<CreatedAtActionResult>(action.Result);
            var read = Assert.IsType<UserReadDto>(created.Value);

            Assert.Equal(string.Empty, read.Name);
            Assert.Equal(0, read.LibraryItemsCount);
        }

        // Kommentar: Vi kan inte direkt testa EF Core Include() eller intern DbContext logik.
        // Vi testar istället effekten via LibraryItemsCount och säkerställer att CRUD fungerar.
    }
}
