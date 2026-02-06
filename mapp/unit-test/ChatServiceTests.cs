using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace unit_test;

public class ChatServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ChatService _service;

    public ChatServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new ChatService(_context);
    }

    [Fact]
    public async Task GetById_ExistingChat_ReturnsChat()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var referente = new ReferenteAfectivoEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test",
            Dni = "12345678",
            Telefono = "0987654321",
            FechaNacimiento = DateTime.Now.AddYears(-10),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        var chat = new ChatEntity
        {
            IdUsmya = usmya.Id,
            Tipo = ChatTipoEnum.General
        };
        _context.Chats.Add(chat);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(chat.Id);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(chat.Id, result.Data.Id);
    }

    [Fact]
    public async Task GetById_NonExisting_ReturnsError()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrado", result.Error);
    }

    [Fact]
    public async Task GetAll_ReturnsAllChats()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var referente = new ReferenteAfectivoEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test",
            Dni = "12345678",
            Telefono = "0987654321",
            FechaNacimiento = DateTime.Now.AddYears(-10),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        _context.Chats.AddRange(
            new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.General },
            new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.Tratante }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetAll_EmptyDatabase_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetByUsmyaId_ReturnsOnlyChatsFromUsmya()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var referente1 = new ReferenteAfectivoEntity
        {
            Nombre = "Ref1",
            Telefono = "1111111111",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        var referente2 = new ReferenteAfectivoEntity
        {
            Nombre = "Ref2",
            Telefono = "2222222222",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.AddRange(referente1, referente2);

        var usmya1 = new UsmyaEntity
        {
            Nombre = "Usmya1",
            Dni = "11111111",
            Telefono = "1111111111",
            FechaNacimiento = DateTime.Now.AddYears(-10),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente1.Id,
            CreadoPorUserId = user.Id
        };
        var usmya2 = new UsmyaEntity
        {
            Nombre = "Usmya2",
            Dni = "22222222",
            Telefono = "2222222222",
            FechaNacimiento = DateTime.Now.AddYears(-12),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente2.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.AddRange(usmya1, usmya2);
        await _context.SaveChangesAsync();

        _context.Chats.AddRange(
            new ChatEntity { IdUsmya = usmya1.Id, Tipo = ChatTipoEnum.General },
            new ChatEntity { IdUsmya = usmya1.Id, Tipo = ChatTipoEnum.Tratante },
            new ChatEntity { IdUsmya = usmya2.Id, Tipo = ChatTipoEnum.General }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByUsmyaIdAsync(usmya1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.All(result.Data, c => Assert.Equal(usmya1.Id, c.IdUsmya));
    }

    [Fact]
    public async Task GetByUsmyaId_EmptyResults_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetByUsmyaIdAsync(999);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetByTipo_ReturnsOnlyChatsOfTipo()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var referente = new ReferenteAfectivoEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test",
            Dni = "12345678",
            Telefono = "0987654321",
            FechaNacimiento = DateTime.Now.AddYears(-10),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        _context.Chats.AddRange(
            new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.General },
            new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.General },
            new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.Tratante }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByTipoAsync("general");

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.All(result.Data, c => Assert.Equal("general", c.Tipo));
    }

    [Fact]
    public async Task GetByTipo_InvalidTipo_ReturnsError()
    {
        // Act
        var result = await _service.GetByTipoAsync("invalid");

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválido", result.Error);
    }

    [Fact]
    public async Task GetByTipo_EmptyResults_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetByTipoAsync("general");

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
