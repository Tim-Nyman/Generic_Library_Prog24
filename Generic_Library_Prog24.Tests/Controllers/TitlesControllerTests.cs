using Generic_Library_Prog24.Controllers;
using Generic_Library_Prog24.Dtos;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using System;
using System.Linq;
using System.Collections.Generic;

namespace Generic_Library_Prog24.Tests.Controllers
{
    public class TitlesControllerTests
    {
        [Fact]
        public async Task GetAll_ReturnsTitles()
        {
            using var db = TestHelpers.CreateContext();
            TestHelpers.CreateTitle(db, "Alpha");
            TestHelpers.CreateTitle(db, "Beta");

            var controller = new TitlesController(db);
            var action = await controller.Get();

            var ok = Assert.IsType<OkObjectResult>(action.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<TitleTypeReadDto>>(ok.Value).ToList();

            Assert.Equal(2, list.Count);
            Assert.Contains(list, t => t.Name == "Alpha");
            Assert.Contains(list, t => t.Name == "Beta");
        }

        [Fact]
        public async Task GetById_ReturnsNotFoundWhenMissing()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new TitlesController(db);

            var action = await controller.Get(Guid.NewGuid());

            Assert.IsType<NotFoundResult>(action.Result);
        }

        [Fact]
        public async Task GetById_ReturnsTitle_WhenExists()
        {
            using var db = TestHelpers.CreateContext();
            var title = TestHelpers.CreateTitle(db, "Gamma");

            var controller = new TitlesController(db);
            var action = await controller.Get(title.Id);

            var ok = Assert.IsType<OkObjectResult>(action.Result);
            var dto = Assert.IsType<TitleTypeReadDto>(ok.Value);

            Assert.Equal(title.Id, dto.Id);
            Assert.Equal("Gamma", dto.Name);
            Assert.Equal(0, dto.LibraryItemsCount); // initial, inga items
        }

        [Fact]
        public async Task GetAll_NoTitles_ReturnsEmptyList()
        {
            using var db = TestHelpers.CreateContext();
            var controller = new TitlesController(db);

            var action = await controller.Get();
            var ok = Assert.IsType<OkObjectResult>(action.Result);
            var list = Assert.IsAssignableFrom<IEnumerable<TitleTypeReadDto>>(ok.Value).ToList();

            Assert.Empty(list);
        }

        [Fact]
        public async Task GetById_TitleWithLibraryItems_ReturnsCorrectCount()
        {
            using var db = TestHelpers.CreateContext();
            var title = TestHelpers.CreateTitle(db, "Delta");
            var user = TestHelpers.CreateUser(db);
            TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "Content1");
            TestHelpers.CreateLibraryItem(db, user.Id, title.Id, "Content2");

            var controller = new TitlesController(db);
            var action = await controller.Get(title.Id);

            var ok = Assert.IsType<OkObjectResult>(action.Result);
            var dto = Assert.IsType<TitleTypeReadDto>(ok.Value);

            Assert.Equal(2, dto.LibraryItemsCount);
        }

        // Kommentar: Vi kan inte testa att Include() anropet i EF Core fungerar exakt
        // eftersom det är en ORM-intern implementation. Vi testar dock effekten via 
        // LibraryItemsCount och ser att antalet library items är korrekt.
    }
}
