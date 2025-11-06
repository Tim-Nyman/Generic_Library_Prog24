using Generic_Library_Prog24.Dtos;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;
using Xunit;
using Generic_Library_Prog24;

namespace Generic_Library_Prog24.Tests.Integration
{
    public class UsersApiTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;

        public UsersApiTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task CreateUser_And_GetUserById_Works()
        {
            // Arrange
            var dto = new UserCreateDto { Name = "IntegrationTestUser" };

            // Act - skapa user
            var postResponse = await _client.PostAsJsonAsync("/api/users", dto);
            postResponse.EnsureSuccessStatusCode();

            var createdUser = await postResponse.Content.ReadFromJsonAsync<UserReadDto>();

            // Act - hämta user by id
            var getResponse = await _client.GetAsync($"/api/users/{createdUser.Id}");
            getResponse.EnsureSuccessStatusCode();

            var fetchedUser = await getResponse.Content.ReadFromJsonAsync<UserReadDto>();

            // Assert
            Assert.Equal("IntegrationTestUser", fetchedUser.Name);
            Assert.Equal(createdUser.Id, fetchedUser.Id);
        }
        [Fact]
        public async Task GetAllUsers_ReturnsUsers()
        {
            // Arrange - skapa två användare
            var user1 = new UserCreateDto { Name = "Alice" };
            var user2 = new UserCreateDto { Name = "Bob" };

            var post1 = await _client.PostAsJsonAsync("/api/users", user1);
            post1.EnsureSuccessStatusCode();
            var post2 = await _client.PostAsJsonAsync("/api/users", user2);
            post2.EnsureSuccessStatusCode();

            // Act
            var response = await _client.GetAsync("/api/users");
            response.EnsureSuccessStatusCode();

            var users = await response.Content.ReadFromJsonAsync<UserReadDto[]>();

            // Assert
            Assert.Contains(users, u => u.Name == "Alice");
            Assert.Contains(users, u => u.Name == "Bob");
        }

        [Fact]
        public async Task GetUserById_NonExisting_ReturnsNotFound()
        {
            // Arrange
            var fakeId = Guid.NewGuid();

            // Act
            var response = await _client.GetAsync($"/api/users/{fakeId}");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteUser_NoLibraryItems_ReturnsNoContent()
        {
            // Arrange
            var dto = new UserCreateDto { Name = "DeleteMe" };
            var post = await _client.PostAsJsonAsync("/api/users", dto);
            post.EnsureSuccessStatusCode();
            var createdUser = await post.Content.ReadFromJsonAsync<UserReadDto>();

            // Act
            var deleteResponse = await _client.DeleteAsync($"/api/users/{createdUser.Id}");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.NoContent, deleteResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteUser_WithLibraryItems_ReturnsBadRequest()
        {
            // Arrange
            // Skapa användare
            var userDto = new UserCreateDto { Name = "Owner" };
            var postUser = await _client.PostAsJsonAsync("/api/users", userDto);
            postUser.EnsureSuccessStatusCode();
            var createdUser = await postUser.Content.ReadFromJsonAsync<UserReadDto>();

            // Skapa ett LibraryItem via LibraryItemsController
            var itemDto = new LibraryItemCreateDto
            {
                UserId = createdUser.Id,
                TitleName = "Book1",
                Content = "Content"
            };
            var postItem = await _client.PostAsJsonAsync("/api/libraryitems", itemDto);
            postItem.EnsureSuccessStatusCode();

            // Act
            var deleteResponse = await _client.DeleteAsync($"/api/users/{createdUser.Id}");

            // Assert
            Assert.Equal(System.Net.HttpStatusCode.BadRequest, deleteResponse.StatusCode);
        }
    }
}
