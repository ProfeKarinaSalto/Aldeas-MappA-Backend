using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace unit_test;

public class IntegrantesChatServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly IntegrantesChatService _service;

    public IntegrantesChatServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new IntegrantesChatService(_context);
    }

    [Fact]
    public async Task GetById_ExistingIntegrante_ReturnsIntegrante()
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

        var chat = new ChatEntity
        {
            IdUsmya = usmya.Id,
            Tipo = ChatTipoEnum.General
        };
        _context.Chats.Add(chat);
        await _context.SaveChangesAsync();

        var integrante = new IntegranteChatEntity
        {
            ChatId = chat.Id,
            UserId = user.Id
        };
        _context.IntegrantesChat.Add(integrante);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(integrante.Id);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(integrante.Id, result.Data.Id);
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
    public async Task GetAll_ReturnsAllIntegrantes()
    {
        // Arrange
        var user1 = new UserEntity
        {
            Email = "user1@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        var user2 = new UserEntity
        {
            Email = "user2@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.AddRange(user1, user2);

        var referente = new ReferenteAfectivoEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user1.Id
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
            CreadoPorUserId = user1.Id
        };
        _context.Usmyas.Add(usmya);

        var chat = new ChatEntity
        {
            IdUsmya = usmya.Id,
            Tipo = ChatTipoEnum.General
        };
        _context.Chats.Add(chat);
        await _context.SaveChangesAsync();

        _context.IntegrantesChat.AddRange(
            new IntegranteChatEntity { ChatId = chat.Id, UserId = user1.Id },
            new IntegranteChatEntity { ChatId = chat.Id, UserId = user2.Id }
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
    public async Task GetByChatId_ReturnsOnlyIntegrantesFromChat()
    {
        // Arrange
        var user1 = new UserEntity
        {
            Email = "user1@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        var user2 = new UserEntity
        {
            Email = "user2@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.AddRange(user1, user2);

        var referente = new ReferenteAfectivoEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user1.Id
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
            CreadoPorUserId = user1.Id
        };
        _context.Usmyas.Add(usmya);

        var chat1 = new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.General };
        var chat2 = new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.Tratante };
        _context.Chats.AddRange(chat1, chat2);
        await _context.SaveChangesAsync();

        _context.IntegrantesChat.AddRange(
            new IntegranteChatEntity { ChatId = chat1.Id, UserId = user1.Id },
            new IntegranteChatEntity { ChatId = chat1.Id, UserId = user2.Id },
            new IntegranteChatEntity { ChatId = chat2.Id, UserId = user1.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByChatIdAsync(chat1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.All(result.Data, i => Assert.Equal(chat1.Id, i.IdChat));
    }

    [Fact]
    public async Task GetByChatId_EmptyResults_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetByChatIdAsync(999);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetByUserId_ReturnsOnlyIntegrantesFromUser()
    {
        // Arrange
        var user1 = new UserEntity
        {
            Email = "user1@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        var user2 = new UserEntity
        {
            Email = "user2@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.AddRange(user1, user2);

        var referente = new ReferenteAfectivoEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user1.Id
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
            CreadoPorUserId = user1.Id
        };
        _context.Usmyas.Add(usmya);

        var chat1 = new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.General };
        var chat2 = new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.Tratante };
        _context.Chats.AddRange(chat1, chat2);
        await _context.SaveChangesAsync();

        _context.IntegrantesChat.AddRange(
            new IntegranteChatEntity { ChatId = chat1.Id, UserId = user1.Id },
            new IntegranteChatEntity { ChatId = chat2.Id, UserId = user1.Id },
            new IntegranteChatEntity { ChatId = chat1.Id, UserId = user2.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByUserIdAsync(user1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.All(result.Data, i => Assert.Equal(user1.Id, i.IdUser));
    }

    [Fact]
    public async Task GetByUserId_EmptyResults_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetByUserIdAsync(999);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task Exists_ExistingIntegrante_ReturnsTrue()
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

        var chat = new ChatEntity
        {
            IdUsmya = usmya.Id,
            Tipo = ChatTipoEnum.General
        };
        _context.Chats.Add(chat);
        await _context.SaveChangesAsync();

        var integrante = new IntegranteChatEntity
        {
            ChatId = chat.Id,
            UserId = user.Id
        };
        _context.IntegrantesChat.Add(integrante);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.ExistsAsync(chat.Id, user.Id);

        // Assert
        Assert.True(result.Success);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task Exists_NonExisting_ReturnsFalse()
    {
        // Act
        var result = await _service.ExistsAsync(999, 999);

        // Assert
        Assert.True(result.Success);
        Assert.False(result.Data);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
