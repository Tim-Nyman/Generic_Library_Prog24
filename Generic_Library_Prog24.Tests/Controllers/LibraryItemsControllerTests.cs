using Generic_Library_Prog24.Controllers;
using Generic_Library_Prog24.Dtos;
using Generic_Library_Prog24.Models;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Generic_Library_Prog24.Tests.Controllers
{
    public class LibraryItemsControllerTests
    {
        // -----------------------------
        // Existing positive tests
        // -----------------------------

        [Theory]
        [MemberData(nameof(TestData.NewTitles100), MemberType = typeof(TestData))]
        public async Task Post_NewTitle_CreatesItem(string titleName, string content)
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var controller = new LibraryItemsController(db);

            var dto = new LibraryItemCreateDto { UserId = user.Id, TitleName = titleName, Content = content };
            var action = await controller.Post(dto);

            var readDto = TestHelpers.ExtractCreatedValue(action);
            Assert.Equal(titleName, readDto.TitleName);
            Assert.Equal(content, readDto.Content);
            Assert.Equal(user.Id, readDto.UserId);

            var titleInDb = db.TitleTypes.FirstOrDefault(t => t.Id == readDto.TitleTypeId);
            Assert.NotNull(titleInDb);
            Assert.Equal(titleName, titleInDb.Name);
        }

        [Theory]
        [MemberData(nameof(TestData.ExistingTitles100), MemberType = typeof(TestData))]
        public async Task Post_ExistingTitle_UsesExistingTitleType(string titleName, string content)
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var existing = TestHelpers.CreateTitle(db, titleName);

            var controller = new LibraryItemsController(db);
            var dto = new LibraryItemCreateDto { UserId = user.Id, TitleName = titleName, Content = content };
            var action = await controller.Post(dto);

            var readDto = TestHelpers.ExtractCreatedValue(action);
            Assert.Equal(existing.Id, readDto.TitleTypeId);
            Assert.Equal(1, db.TitleTypes.Count());
        }

        [Theory]
        [MemberData(nameof(TestData.NegTitles50), MemberType = typeof(TestData))]
        public async Task Post_UserNotFound_ReturnsBadRequest(string titleName, string content)
        {
            using var db = TestHelpers.CreateContext();
            var controller = new LibraryItemsController(db);
            var dto = new LibraryItemCreateDto { UserId = Guid.NewGuid(), TitleName = titleName, Content = content };
            var action = await controller.Post(dto);

            var bad = action.Result as BadRequestObjectResult;
            Assert.NotNull(bad);
        }

        [Fact]
        public async Task Post_TitleNameCaseInsensitive_ReusesExistingTitleType()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            TestHelpers.CreateTitle(db, "MyBook");

            var controller = new LibraryItemsController(db);
            var dto = new LibraryItemCreateDto { UserId = user.Id, TitleName = "mybook", Content = "content" };

            var result = await controller.Post(dto);
            var created = TestHelpers.ExtractCreatedValue(result);

            Assert.Single(db.TitleTypes); // Should not create a duplicate
            Assert.Equal("MyBook", db.TitleTypes.First().Name); // Keeps original casing
        }

        [Fact]
        public async Task GetById_Existing_ReturnsCorrectItem()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db, "Alice");
            var title = TestHelpers.CreateTitle(db, "Book");
            var item = TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "Some content");

            var controller = new LibraryItemsController(db);
            var result = await controller.Get(item.Id);

            var dto = Assert.IsType<LibraryItemReadDto>(result.Value);
            Assert.Equal(item.Id, dto.Id);
            Assert.Equal("Book", dto.TitleName);
            Assert.Equal("Alice", dto.UserName);
        }

        [Fact]
        public async Task Put_NewTitleType_CreatesAndAssignsIt()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var oldTitle = TestHelpers.CreateTitle(db, "OldTitle");
            var item = TestHelpers.CreateLibraryItem(db, user.Id, oldTitle.Id, "old content");

            var controller = new LibraryItemsController(db);
            var dto = new LibraryItemUpdateDto
            {
                UserId = user.Id,
                TitleName = "NewTitle",
                Content = "updated"
            };

            var result = await controller.Put(item.Id, dto);
            Assert.IsType<NoContentResult>(result);
            Assert.NotNull(db.TitleTypes.FirstOrDefault(t => t.Name == "NewTitle"));
        }

        [Fact]
        public async Task Put_SameTitleName_ReusesExistingTitleType()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var title = TestHelpers.CreateTitle(db, "Book");
            var item = TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "old");

            var controller = new LibraryItemsController(db);
            var dto = new LibraryItemUpdateDto
            {
                UserId = user.Id,
                TitleName = "Book",
                Content = "updated"
            };

            var result = await controller.Put(item.Id, dto);
            Assert.IsType<NoContentResult>(result);
            Assert.Single(db.TitleTypes); // No duplicate title created
        }

        [Fact]
        public async Task Delete_OnlyRemovesLibraryItem_NotUserOrTitleType()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var title = TestHelpers.CreateTitle(db, "Book");
            var item = TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "content");

            var controller = new LibraryItemsController(db);
            await controller.Delete(item.Id);

            Assert.Null(db.LibraryItems.Find(item.Id));
            Assert.NotNull(db.Users.Find(user.Id)); // User should still exist
            Assert.NotNull(db.TitleTypes.Find(title.Id)); // TitleType should still exist
        }

        [Fact]
        public async Task Post_CreatesTitleTypeAndLibraryItemTogether()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var controller = new LibraryItemsController(db);

            var dto = new LibraryItemCreateDto
            {
                UserId = user.Id,
                TitleName = "AtomicTitle",
                Content = "AtomicContent"
            };

            var result = await controller.Post(dto);
            var created = TestHelpers.ExtractCreatedValue(result);

            Assert.True(db.LibraryItems.Any(li => li.Id == created.Id));
            Assert.True(db.TitleTypes.Any(tt => tt.Id == created.TitleTypeId));
        }

        [Fact]
        public async Task GetAll_LargeDataset_ReturnsAll()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var title = TestHelpers.CreateTitle(db, "Book");

            for (int i = 0; i < 500; i++)
                TestHelpers.CreateLibraryItem(db, user.Id, title.Id, $"Content {i}");

            var controller = new LibraryItemsController(db);
            var result = await controller.Get();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<List<LibraryItemReadDto>>(ok.Value);
            Assert.Equal(500, list.Count);
        }



        [Fact]
        public async Task GetAll_ReturnsAllItems()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var title = TestHelpers.CreateTitle(db, "T1");
            TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "c1");
            TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "c2");

            var controller = new LibraryItemsController(db);
            var action = await controller.Get();

            var ok = action.Result as OkObjectResult;
            Assert.NotNull(ok);

            var list = ok.Value as List<LibraryItemReadDto>;
            Assert.Equal(2, list.Count);
        }

        [Fact]
        public async Task Put_Update_Succeeds()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var title = TestHelpers.CreateTitle(db, "T1");
            var item = TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "original");

            var controller = new LibraryItemsController(db);
            var dto = new LibraryItemUpdateDto { UserId = user.Id, TitleName = "T1", Content = "updated" };
            var result = await controller.Put(item.Id, dto);

            Assert.IsType<NoContentResult>(result);
            var updated = db.LibraryItems.Find(item.Id);
            Assert.Equal("updated", updated.Content);
        }

        [Fact]
        public async Task Delete_Succeeds()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var title = TestHelpers.CreateTitle(db, "T1");
            var item = TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "c1");

            var controller = new LibraryItemsController(db);
            var result = await controller.Delete(item.Id);

            Assert.IsType<NoContentResult>(result);
            Assert.Null(db.LibraryItems.Find(item.Id));
        }

        // -----------------------------
        // New tests for remaining coverage
        // -----------------------------

        [Fact]
        public async Task GetAll_Empty_ReturnsOkEmptyList()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new LibraryItemsController(db);

            var result = await controller.Get();
            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<LibraryItemReadDto>>(ok.Value);

            Assert.Empty(list);
        }

        [Fact]
        public async Task GetById_NonExisting_ReturnsNotFound()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new LibraryItemsController(db);

            var result = await controller.Get(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result.Result);
        }      

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Post_TitleNameNullOrWhitespace_ReturnsBadRequest(string titleName)
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var controller = new LibraryItemsController(db);

            var dto = new LibraryItemCreateDto
            {
                UserId = user.Id,
                TitleName = titleName,
                Content = "c"
            };

            var result = await controller.Post(dto);
            var bad = Assert.IsType<BadRequestObjectResult>(result.Result);
            Assert.Contains("TitleName", bad.Value.ToString());
        }

        [Fact]
        public async Task Put_ItemNotFound_ReturnsNotFound()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new LibraryItemsController(db);

            var dto = new LibraryItemUpdateDto
            {
                UserId = Guid.NewGuid(),
                TitleName = "T1",
                Content = "c"
            };

            var result = await controller.Put(Guid.NewGuid(), dto);
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Put_UserNotFound_ReturnsBadRequest()
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var title = TestHelpers.CreateTitle(db, "T1");
            var item = TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "c");

            var controller = new LibraryItemsController(db);

            var dto = new LibraryItemUpdateDto
            {
                UserId = Guid.NewGuid(),
                TitleName = "T1",
                Content = "updated"
            };

            var result = await controller.Put(item.Id, dto);
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("User", bad.Value.ToString());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Put_TitleNameNullOrWhitespace_ReturnsBadRequest(string titleName)
        {
            using var db = TestHelpers.CreateContext();
            var user = TestHelpers.CreateUser(db);
            var title = TestHelpers.CreateTitle(db, "T1");
            var item = TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "c");

            var controller = new LibraryItemsController(db);

            var dto = new LibraryItemUpdateDto
            {
                UserId = user.Id,
                TitleName = titleName,
                Content = "updated"
            };

            var result = await controller.Put(item.Id, dto);
            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Contains("TitleName", bad.Value.ToString());
        }

        [Fact]
        public async Task Delete_ItemNotFound_ReturnsNotFound()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new LibraryItemsController(db);

            var result = await controller.Delete(Guid.NewGuid());
            Assert.IsType<NotFoundResult>(result);
        }     

        // -----------------------------
        // Note: DbUpdateConcurrencyException in PUT
        // -----------------------------
        // This is difficult to reproduce using InMemory DB, so we can't test it reliably here.
        // In a real project, a mocking framework would be required.
    }
}
