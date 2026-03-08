using Data.Contexts;
using Data.Repositories;
using Tests.Data.Helpers;
using Microsoft.EntityFrameworkCore;

namespace Tests.Data.Repositories;

public class UserRepositoryTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly UserRepository _userRepository;

    #region SQLite

        // public UserRepositoryTests()
        // {
        //     // SQLite DB
        //     var options = new DbContextOptionsBuilder<AppDbContext>()
        //         .UseSqlite("Filename=:memory:")
        //         .UseLazyLoadingProxies()
        //         .Options;
        //
        //     _context = new AppDbContext(options);
        //     _context.Database.OpenConnection();  // Required for SQLite in-memory
        //     _context.Database.EnsureCreated();
        //     
        //     _userRepository = new UserRepository(_context);
        // }    

    #endregion

    #region InMemory

        public UserRepositoryTests()
        {
            // var options = new DbContextOptionsBuilder<AppDbContext>()
            //     .UseInMemoryDatabase(Guid.NewGuid().ToString())
            //     .UseLazyLoadingProxies()
            //     .Options;
            
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}")
                .UseLazyLoadingProxies()
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            _userRepository = new UserRepository(_context);
        }

    #endregion
    

    // CREATE
    [Fact]
    public async Task AddAsync_ShouldReturnEntityWithSuccess()
    {
        var entity = TestData.MakeTestUser();

        var result = await _userRepository.AddAsync(entity);

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Result);
        Assert.Equal(entity.Email, result.Result!.Email);
    }

    // READ - GetAll
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllEntities()
    {
        var users = new[]
        {
            TestData.MakeTestUser1(),
            TestData.MakeTestUser2(),
            TestData.MakeTestUser3(),
            TestData.MakeTestUser4()
        };

        foreach (var u in users)
            await _userRepository.AddAsync(u);

        var result = await _userRepository.GetAllAsync();

        Assert.True(result.Succeeded);
        var emails = result.Result!.Select(u => u.Email).ToList();
        foreach (var u in users)
            Assert.Contains(u.Email, emails);
    }

    // READ - Get by Email
    [Fact]
    public async Task GetByEmailAsync_ShouldReturnCorrectUser()
    {
        var user = TestData.MakeTestUser3();
        await _userRepository.AddAsync(user);

        var result = await _userRepository.GetByEmailAsync(user.Email!);

        Assert.True(result.Succeeded);
        Assert.NotNull(result.Result);
        Assert.Equal(user.FirstName, result.Result!.FirstName);
        Assert.Equal(user.LastName, result.Result.LastName);
        Assert.Equal(user.Email, result.Result.Email);
    }
    
    // READ - Get by id
    [Fact]
    public async Task GetByIdAsync_ShouldReturnCorrectUser()
    {
        // Arrange
        var user = TestData.MakeTestUser3();
        var created = await _userRepository.AddAsync(user);

        // Act
        var result = await _userRepository.GetEntityAsync(u => u.Id == created.Result!.Id);

        // Assert
        Assert.True(result.Succeeded);
        Assert.NotNull(result.Result);
        Assert.Equal(user.FirstName, result.Result!.FirstName);
        Assert.Equal(user.LastName, result.Result.LastName);
        Assert.Equal(user.Email, result.Result.Email);
    }


    // UPDATE
    [Fact]
    public async Task UpdateAsync_ShouldModifyEntity()
    {
        var user = TestData.MakeTestUser1();
        await _userRepository.AddAsync(user);

        user.FirstName = "UpdatedName";
        var updateResult = await _userRepository.UpdateAsync(user);

        Assert.True(updateResult.Succeeded);

        var fetched = await _userRepository.GetByEmailAsync(user.Email!);
        Assert.NotNull(fetched.Result);
        Assert.Equal("UpdatedName", fetched.Result!.FirstName);
    }

    // DELETE
    [Fact]
    public async Task DeleteAsync_ShouldRemoveEntity()
    {
        var user = TestData.MakeTestUser2();
        await _userRepository.AddAsync(user);

        var deleteResult = await _userRepository.DeleteAsync(user);
        Assert.True(deleteResult.Succeeded);

        var check = await _userRepository.GetByEmailAsync(user.Email!);
        Assert.False(check.Succeeded);
        Assert.Null(check.Result);
    }

    // EXISTS - True
    [Fact]
    public async Task ExistsAsync_ShouldReturnTrue_WhenEntityExists()
    {
        var user = TestData.MakeTestUser1();
        await _userRepository.AddAsync(user);

        var exists = await _userRepository.ExistsAsync(u => u.Email == user.Email);

        Assert.True(exists.Succeeded);
        Assert.True(exists.Result);
    }

    // EXISTS - False
    [Fact]
    public async Task ExistsAsync_ShouldReturnFalse_WhenEntityDoesNotExist()
    {
        var exists = await _userRepository.ExistsAsync(u => u.Email == "nonexistent@domain.com");

        Assert.True(exists.Succeeded);
        Assert.False(exists.Result);
    }

    // COUNT
    [Fact]
    public async Task GetUserCountAsync_ShouldReturnCorrectCount()
    {
        var users = new[]
        {
            TestData.MakeTestUser1(),
            TestData.MakeTestUser2()
        };

        foreach (var u in users)
            await _userRepository.AddAsync(u);

        var count = await _userRepository.GetUserCountAsync();

        Assert.Equal(users.Length, count);
    }
    
    [Fact]
    public async Task CountAsync_ShouldReturnCorrectNumber()
    {
        await _userRepository.AddAsync(TestData.MakeTestUser1());
        await _userRepository.AddAsync(TestData.MakeTestUser2());

        var totalCount = await _userRepository.CountAsync();
        var filteredCount = await _userRepository.CountAsync(u => u.FirstName!.Contains("Slisk"));

        Assert.Equal(2, totalCount);
        Assert.Equal(1, filteredCount);
    }

    #region Sqlite dependent tests. InMemory does not support transactions.

        [Fact]
        public async Task BeginTransactionAsync_ShouldStartTransaction()
        {
            var result = await _userRepository.BeginTransactionAsync();
            Assert.True(result.Succeeded);
        }

        [Fact]
        public async Task CommitTransactionAsync_ShouldCommitSuccessfully()
        {
            await _userRepository.BeginTransactionAsync();
            var user = TestData.MakeTestUser();
            await _userRepository.AddAsync(user);

            var commitResult = await _userRepository.CommitTransactionAsync();
            Assert.True(commitResult.Succeeded);

            var exists = await _userRepository.ExistsAsync(u => u.Email == user.Email);
            Assert.True(exists.Result);
        }

        
        [Fact]
        public async Task RollbackTransactionAsync_ShouldRollbackSuccessfully()
        {
            await _userRepository.BeginTransactionAsync();
            var user = TestData.MakeTestUser();
            await _userRepository.AddAsync(user);

            var rollbackResult = await _userRepository.RollbackTransactionAsync();
            Assert.True(rollbackResult.Succeeded);

            var exists = await _userRepository.ExistsAsync(u => u.Email == user.Email);
            Assert.False(exists.Result);
        }

    #endregion

    public void Dispose()
    {
        _context.Dispose();
    }
}
