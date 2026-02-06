using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace unit_test;

public class MensajesServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly MensajesService _service;

    public MensajesServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new MensajesService(_context);
    }

    [Fact]
    public async Task GetById_ExistingMensaje_ReturnsMensaje()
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

        var mensaje = new MensajeEntity
        {
            ChatId = chat.Id,
            IdEmisor = user.Id,
            Descripcion = "Test message",
            Fecha = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now)
        };
        _context.Mensajes.Add(mensaje);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(mensaje.Id);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(mensaje.Id, result.Data.Id);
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
    public async Task GetAll_ReturnsAllMensajes()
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

        _context.Mensajes.AddRange(
            new MensajeEntity
            {
                ChatId = chat.Id,
                IdEmisor = user.Id,
                Descripcion = "Msg1",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new MensajeEntity
            {
                ChatId = chat.Id,
                IdEmisor = user.Id,
                Descripcion = "Msg2",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            }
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
    public async Task GetByChatId_ReturnsOnlyMensajesFromChat()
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

        var chat1 = new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.General };
        var chat2 = new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.Tratante };
        _context.Chats.AddRange(chat1, chat2);
        await _context.SaveChangesAsync();

        _context.Mensajes.AddRange(
            new MensajeEntity
            {
                ChatId = chat1.Id,
                IdEmisor = user.Id,
                Descripcion = "Msg1",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new MensajeEntity
            {
                ChatId = chat1.Id,
                IdEmisor = user.Id,
                Descripcion = "Msg2",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new MensajeEntity
            {
                ChatId = chat2.Id,
                IdEmisor = user.Id,
                Descripcion = "Msg3",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByChatIdAsync(chat1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.All(result.Data, m => Assert.Equal(chat1.Id, m.IdChat));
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
    public async Task GetByChatIdOrdenados_ReturnsOrderedMensajes()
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

        var chat = new ChatEntity { IdUsmya = usmya.Id, Tipo = ChatTipoEnum.General };
        _context.Chats.Add(chat);
        await _context.SaveChangesAsync();

        _context.Mensajes.AddRange(
            new MensajeEntity
            {
                ChatId = chat.Id,
                IdEmisor = user.Id,
                Descripcion = "Old",
                Fecha = DateOnly.FromDateTime(DateTime.Now.AddDays(-2)),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new MensajeEntity
            {
                ChatId = chat.Id,
                IdEmisor = user.Id,
                Descripcion = "New",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByChatIdOrdenadosAsync(chat.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.Equal("New", result.Data.First().Descripcion);
        Assert.Equal("Old", result.Data.Last().Descripcion);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}

