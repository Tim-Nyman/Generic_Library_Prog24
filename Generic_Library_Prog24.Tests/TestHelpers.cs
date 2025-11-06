using Generic_Library_Prog24.Data;
using Generic_Library_Prog24.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Generic_Library_Prog24.Tests
{
    public static class TestHelpers
    {
        public static ApplicationDbContext CreateContext(string dbName = null)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName ?? Guid.NewGuid().ToString())
                .Options;
            return new ApplicationDbContext(options);
        }

        public static User CreateUser(ApplicationDbContext db, string name = null)
        {
            var u = new User { Id = Guid.NewGuid(), Name = name ?? $"User_{Guid.NewGuid():N}" };
            db.Users.Add(u);
            db.SaveChanges();
            return u;
        }

        public static TitleType CreateTitle(ApplicationDbContext db, string name)
        {
            var t = new TitleType { Id = Guid.NewGuid(), Name = name };
            db.TitleTypes.Add(t);
            db.SaveChanges();
            return t;
        }

        public static LibraryItem CreateLibraryItem(ApplicationDbContext db, Guid userId, Guid titleTypeId, string content = "content")
        {
            var item = new LibraryItem { Id = Guid.NewGuid(), UserId = userId, TitleTypeId = titleTypeId, Content = content };
            db.LibraryItems.Add(item);
            db.SaveChanges();
            return item;
        }

        public static T ExtractCreatedValue<T>(ActionResult<T> action)
        {
            if (action.Result is CreatedAtActionResult created && created.Value is T createdValue)
                return createdValue;
            if (action.Value is T value)
                return value;
            throw new InvalidOperationException("Action did not return a created value.");
        }
    }
}
