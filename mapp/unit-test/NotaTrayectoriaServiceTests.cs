using mapp.Data;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;
using mapp.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace unit_test;

public class NotaTrayectoriaServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly NotaTrayectoriaService _service;

    public NotaTrayectoriaServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new NotaTrayectoriaService(_context);
    }

    [Fact]
    public async Task GetById_ExistingNota_ReturnsNota()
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

        var nota = new NotaTrayectoriaEntity
        {
            IdUsmya = usmya.Id,
            IdActor = user.Id,
            Titulo = "Test nota",
            Fecha = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now)
        };
        _context.NotasTrayectoria.Add(nota);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(nota.Id);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(nota.Id, result.Data.Id);
    }

    [Fact]
    public async Task GetById_NonExisting_ReturnsError()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrad", result.Error);
    }

    [Fact]
    public async Task GetAll_ReturnsAllNotas()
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

        _context.NotasTrayectoria.AddRange(
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya.Id,
                IdActor = user.Id,
                Titulo = "Nota1",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya.Id,
                IdActor = user.Id,
                Titulo = "Nota2",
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
    public async Task GetByUsmyaId_ReturnsOnlyNotasFromUsmya()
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

        _context.NotasTrayectoria.AddRange(
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya1.Id,
                IdActor = user.Id,
                Titulo = "Nota1",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya1.Id,
                IdActor = user.Id,
                Titulo = "Nota2",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya2.Id,
                IdActor = user.Id,
                Titulo = "Nota3",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByUsmyaIdAsync(usmya1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.All(result.Data, n => Assert.Equal(usmya1.Id, n.IdUsmya));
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
    public async Task GetByActorId_ReturnsOnlyNotasFromActor()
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
        await _context.SaveChangesAsync();

        _context.NotasTrayectoria.AddRange(
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya.Id,
                IdActor = user1.Id,
                Titulo = "Nota1",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya.Id,
                IdActor = user1.Id,
                Titulo = "Nota2",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya.Id,
                IdActor = user2.Id,
                Titulo = "Nota3",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByActorIdAsync(user1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.All(result.Data, n => Assert.Equal(user1.Id, n.IdActor));
    }

    [Fact]
    public async Task GetByActorId_EmptyResults_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetByActorIdAsync(999);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetByUsmyaId_OrderedByDateDescending()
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

        _context.NotasTrayectoria.AddRange(
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya.Id,
                IdActor = user.Id,
                Titulo = "Old",
                Fecha = DateOnly.FromDateTime(DateTime.Now.AddDays(-2)),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            },
            new NotaTrayectoriaEntity
            {
                IdUsmya = usmya.Id,
                IdActor = user.Id,
                Titulo = "New",
                Fecha = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now)
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByUsmyaIdAsync(usmya.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.Equal("New", result.Data.First().Titulo);
        Assert.Equal("Old", result.Data.Last().Titulo);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}

