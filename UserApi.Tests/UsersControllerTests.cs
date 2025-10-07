
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using UserApi.Controllers;
using UserApi.Database;
using UserApi.Dtos.UserDtos;
using UserApi.Models;
using Xunit;

namespace UserApi.Tests
{
    public class UsersControllerTests
    {
        private DbContextOptions<AppDbContext> _dbContextOptions;

        public UsersControllerTests()
        {
            _dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        private AppDbContext CreateContext() => new AppDbContext(_dbContextOptions);

        private UsersController CreateController(AppDbContext context) => new UsersController(context, new NullLogger<UsersController>());

        [Fact]
        public async Task GetUser_ReturnsAllUsers()
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);
            var users = new List<User>
            {
                new User { Firstname = "John", Lastname = "Doe" },
                new User { Firstname = "Jane", Lastname = "Doe" }
            };
            context.Users.AddRange(users);
            await context.SaveChangesAsync();

            // Act
            var result = await controller.GetUser(null, null, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedUsers = Assert.IsAssignableFrom<IEnumerable<UserDto>>(okResult.Value);
            Assert.Equal(2, returnedUsers.Count());
        }

        [Fact]
        public async Task GetUser_WithValidId_ReturnsUser()
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);
            var user = new User { Firstname = "John", Lastname = "Doe" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            var result = await controller.GetUser(user.Id, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedUser = Assert.IsType<UserDto>(okResult.Value);
            Assert.Equal(user.Id, returnedUser.Id);
        }

        [Fact]
        public async Task GetUser_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);

            // Act
            var result = await controller.GetUser(Guid.NewGuid(), CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task PostUser_CreatesUser()
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);
            var createUserDto = new CreateUserDto { Firstname = "John", Lastname = "Doe" };

            // Act
            var result = await controller.PostUser(createUserDto, CancellationToken.None);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedUser = Assert.IsType<UserDto>(createdAtActionResult.Value);
            Assert.Equal("John", returnedUser.Firstname);
            Assert.Equal("Doe", returnedUser.Lastname);
            Assert.Equal(1, await context.Users.CountAsync());
        }

        [Fact]
        public async Task PutUser_UpdatesUser()
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);
            var user = new User { Firstname = "John", Lastname = "Doe" };
            context.Users.Add(user);
            await context.SaveChangesAsync();
            var updateUserDto = new UpdateUserDto { Firstname = "Jane", Lastname = "Smith" };

            // Act
            var result = await controller.PutUser(user.Id, updateUserDto, CancellationToken.None);

            // Assert
            Assert.IsType<NoContentResult>(result);
            var updatedUser = await context.Users.FindAsync(user.Id);
            Assert.NotNull(updatedUser);
            Assert.Equal("Jane", updatedUser.Firstname);
            Assert.Equal("Smith", updatedUser.Lastname);
        }

        [Fact]
        public async Task PutUser_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);
            var updateUserDto = new UpdateUserDto { Firstname = "Jane", Lastname = "Smith" };

            // Act
            var result = await controller.PutUser(Guid.NewGuid(), updateUserDto, CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteUser_DeletesUser()
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);
            var user = new User { Firstname = "John", Lastname = "Doe" };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            var result = await controller.DeleteUser(user.Id, CancellationToken.None);

            // Assert
            Assert.IsType<NoContentResult>(result);
            Assert.Equal(0, await context.Users.CountAsync());
        }

        [Fact]
        public async Task DeleteUser_WithInvalidId_ReturnsNotFound()
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);

            // Act
            var result = await controller.DeleteUser(Guid.NewGuid(), CancellationToken.None);

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Theory]
        [InlineData("  John  ", "Doe", "jo", "", true)]
        [InlineData("John", "  Doe  ", "", "do", true)]
        [InlineData("John", "Doe", "hn", "", true)]
        [InlineData("John", "Doe", "", "oe", true)]
        [InlineData("John", "Doe", "jane", "", false)]
        public async Task GetUser_WithFilter_ReturnsFilteredUsers(string userFirstname, string userLastname, string? searchFirstname, string? searchLastname, bool shouldBeFound)
        {
            // Arrange
            var context = CreateContext();
            var controller = CreateController(context);
            var user = new User { Firstname = userFirstname, Lastname = userLastname };
            context.Users.Add(user);
            await context.SaveChangesAsync();

            // Act
            var result = await controller.GetUser(searchFirstname, searchLastname, CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedUsers = Assert.IsAssignableFrom<IEnumerable<UserDto>>(okResult.Value);
            Assert.Equal(shouldBeFound ? 1 : 0, returnedUsers.Count());
        }
    }
}
