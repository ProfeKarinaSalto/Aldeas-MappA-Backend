using Xunit;
using Microsoft.EntityFrameworkCore;
using mapp.Data;
using mapp.Services;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;

namespace unit_test;

public class ReferenteUsmyaServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ReferenteUsmyaService _service;

    public ReferenteUsmyaServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new ReferenteUsmyaService(_context);
    }

    [Fact]
    public async Task CreateReferenteUsmya_ValidData_ReturnsSuccess()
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
            Nombre = "Test Referente",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test Usmya",
            Dni = "12345678",
            Telefono = "0987654321",
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        var dto = new CreateReferenteUsmyaDto
        {
            IdUsmya = usmya.Id,
            IdReferente = referente.Id
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(dto.IdUsmya, result.Data.IdUsmya);
        Assert.Equal(dto.IdReferente, result.Data.IdReferente);
    }

    [Fact]
    public async Task CreateReferenteUsmya_NonExistingUsmya_ReturnsError()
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
            Nombre = "Test Referente",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);
        await _context.SaveChangesAsync();

        var dto = new CreateReferenteUsmyaDto
        {
            IdUsmya = 999,
            IdReferente = referente.Id
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Usmya", result.Error);
        Assert.Contains("no existe", result.Error);
    }

    [Fact]
    public async Task CreateReferenteUsmya_NonExistingReferente_ReturnsError()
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
            Nombre = "Test Referente",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test Usmya",
            Dni = "12345678",
            Telefono = "0987654321",
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        var dto = new CreateReferenteUsmyaDto
        {
            IdUsmya = usmya.Id,
            IdReferente = 999
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Referente", result.Error);
        Assert.Contains("no existe", result.Error);
    }

    [Fact]
    public async Task CreateReferenteUsmya_DuplicateRelationship_ReturnsError()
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
            Nombre = "Test Referente",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test Usmya",
            Dni = "12345678",
            Telefono = "0987654321",
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        var existing = new ReferenteUsmyaEntity
        {
            IdUsmya = usmya.Id,
            IdReferente = referente.Id
        };
        _context.ReferenteUsmyas.Add(existing);
        await _context.SaveChangesAsync();

        var dto = new CreateReferenteUsmyaDto
        {
            IdUsmya = usmya.Id,
            IdReferente = referente.Id
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("ya existe", result.Error);
    }

    [Fact]
    public async Task GetByIdReferente_ReturnsCorrectRelationships()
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
            Nombre = "Test Referente",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);

        var usmya1 = new UsmyaEntity
        {
            Nombre = "Usmya 1",
            Dni = "11111111",
            Telefono = "1111111111",
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        var usmya2 = new UsmyaEntity
        {
            Nombre = "Usmya 2",
            Dni = "22222222",
            Telefono = "2222222222",
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.AddRange(usmya1, usmya2);
        await _context.SaveChangesAsync();

        _context.ReferenteUsmyas.AddRange(
            new ReferenteUsmyaEntity { IdUsmya = usmya1.Id, IdReferente = referente.Id },
            new ReferenteUsmyaEntity { IdUsmya = usmya2.Id, IdReferente = referente.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdReferenteAsync(referente.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetByIdUsmya_ReturnsCorrectRelationships()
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
            Nombre = "Referente 1",
            Telefono = "1111111111",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        var referente2 = new ReferenteAfectivoEntity
        {
            Nombre = "Referente 2",
            Telefono = "2222222222",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.AddRange(referente1, referente2);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test Usmya",
            Dni = "12345678",
            Telefono = "0987654321",
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente1.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        _context.ReferenteUsmyas.AddRange(
            new ReferenteUsmyaEntity { IdUsmya = usmya.Id, IdReferente = referente1.Id },
            new ReferenteUsmyaEntity { IdUsmya = usmya.Id, IdReferente = referente2.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdUsmyaAsync(usmya.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task UpdateReferenteUsmya_PartialUpdate_UpdatesOnlyProvidedFields()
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
            Nombre = "Referente 1",
            Telefono = "1111111111",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        var referente2 = new ReferenteAfectivoEntity
        {
            Nombre = "Referente 2",
            Telefono = "2222222222",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.AddRange(referente1, referente2);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test Usmya",
            Dni = "12345678",
            Telefono = "0987654321",
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente1.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        var relation = new ReferenteUsmyaEntity
        {
            IdUsmya = usmya.Id,
            IdReferente = referente1.Id
        };
        _context.ReferenteUsmyas.Add(relation);
        await _context.SaveChangesAsync();

        var updateDto = new UpdateReferenteUsmyaDto
        {
            IdReferente = referente2.Id
        };

        // Act
        var result = await _service.UpdateAsync(relation.Id, updateDto);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(usmya.Id, result.Data!.IdUsmya);
        Assert.Equal(referente2.Id, result.Data.IdReferente);
    }

    [Fact]
    public async Task DeleteReferenteUsmya_ExistingRelation_ReturnsSuccess()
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
            Nombre = "Test Referente",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente);

        var usmya = new UsmyaEntity
        {
            Nombre = "Test Usmya",
            Dni = "12345678",
            Telefono = "0987654321",
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.Add(usmya);
        await _context.SaveChangesAsync();

        var relation = new ReferenteUsmyaEntity
        {
            IdUsmya = usmya.Id,
            IdReferente = referente.Id
        };
        _context.ReferenteUsmyas.Add(relation);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.DeleteAsync(relation.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(await _context.ReferenteUsmyas.ToListAsync());
    }

    [Fact]
    public async Task DeleteReferenteUsmya_NonExisting_ReturnsError()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrad", result.Error);
    }

    [Fact]
    public async Task GetAll_ReturnsAllRelationships()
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
            Nombre = "Referente 1",
            Telefono = "1111111111",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        var referente2 = new ReferenteAfectivoEntity
        {
            Nombre = "Referente 2",
            Telefono = "2222222222",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.AddRange(referente1, referente2);

        var usmya1 = new UsmyaEntity
        {
            Nombre = "Usmya 1",
            Dni = "11111111",
            Telefono = "1111111111",
            FechaNacimiento = DateTime.Now.AddYears(-10),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente1.Id,
            CreadoPorUserId = user.Id
        };
        var usmya2 = new UsmyaEntity
        {
            Nombre = "Usmya 2",
            Dni = "22222222",
            Telefono = "2222222222",
            FechaNacimiento = DateTime.Now.AddYears(-12),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente2.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.AddRange(usmya1, usmya2);
        await _context.SaveChangesAsync();

        _context.ReferenteUsmyas.AddRange(
            new ReferenteUsmyaEntity { IdUsmya = usmya1.Id, IdReferente = referente1.Id },
            new ReferenteUsmyaEntity { IdUsmya = usmya2.Id, IdReferente = referente2.Id }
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
    public async Task GetById_ExistingRelationship_ReturnsRelationship()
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

        var relation = new ReferenteUsmyaEntity
        {
            IdUsmya = usmya.Id,
            IdReferente = referente.Id
        };
        _context.ReferenteUsmyas.Add(relation);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(relation.Id);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(usmya.Id, result.Data.IdUsmya);
        Assert.Equal(referente.Id, result.Data.IdReferente);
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
    public async Task GetByIdReferente_EmptyResults_ReturnsEmptyList()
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
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdReferenteAsync(referente.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetByIdUsmya_EmptyResults_ReturnsEmptyList()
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

        // Act
        var result = await _service.GetByIdUsmyaAsync(usmya.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task UpdateReferenteUsmya_NonExisting_ReturnsError()
    {
        // Arrange
        var dto = new UpdateReferenteUsmyaDto
        {
            IdReferente = 1
        };

        // Act
        var result = await _service.UpdateAsync(999, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrad", result.Error);
    }

    [Fact]
    public async Task UpdateReferenteUsmya_OnlyIdUsmya_UpdatesIdUsmya()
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

        var usmya1 = new UsmyaEntity
        {
            Nombre = "Usmya 1",
            Dni = "11111111",
            Telefono = "1111111111",
            FechaNacimiento = DateTime.Now.AddYears(-10),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente.Id,
            CreadoPorUserId = user.Id
        };
        var referente2 = new ReferenteAfectivoEntity
        {
            Nombre = "Referente 2",
            Telefono = "0987654321",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.Add(referente2);
        var usmya2 = new UsmyaEntity
        {
            Nombre = "Usmya 2",
            Dni = "22222222",
            Telefono = "2222222222",
            FechaNacimiento = DateTime.Now.AddYears(-12),
            Estado = ApprovalStatusEnum.Pendiente,
            ReferenteId = referente2.Id,
            CreadoPorUserId = user.Id
        };
        _context.Usmyas.AddRange(usmya1, usmya2);
        await _context.SaveChangesAsync();

        var relation = new ReferenteUsmyaEntity
        {
            IdUsmya = usmya1.Id,
            IdReferente = referente.Id
        };
        _context.ReferenteUsmyas.Add(relation);
        await _context.SaveChangesAsync();

        var dto = new UpdateReferenteUsmyaDto
        {
            IdUsmya = usmya2.Id
        };

        // Act
        var result = await _service.UpdateAsync(relation.Id, dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(usmya2.Id, result.Data.IdUsmya);
        Assert.Equal(referente.Id, result.Data.IdReferente);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
