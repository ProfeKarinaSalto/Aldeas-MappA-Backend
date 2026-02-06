using Xunit;
using Microsoft.EntityFrameworkCore;
using mapp.Data;
using mapp.Services;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;

namespace unit_test;

public class EfectorUsmyaServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly EfectorUsmyaService _service;

    public EfectorUsmyaServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new EfectorUsmyaService(_context);
    }

    [Fact]
    public async Task CreateEfectorUsmya_ValidData_ReturnsSuccess()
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

        var dto = new CreateEfectorUsmyaDto
        {
            IdEfector = 1,
            IdUsmya = usmya.Id
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(dto.IdEfector, result.Data.IdEfector);
        Assert.Equal(dto.IdUsmya, result.Data.IdUsmya);
    }

    [Fact]
    public async Task CreateEfectorUsmya_NonExistingUsmya_ReturnsError()
    {
        // Arrange
        var dto = new CreateEfectorUsmyaDto
        {
            IdEfector = 1,
            IdUsmya = 999
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("Usmya", result.Error);
        Assert.Contains("no existe", result.Error);
    }

    [Fact]
    public async Task CreateEfectorUsmya_DuplicateRelationship_ReturnsError()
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

        var existing = new EfectorUsmyaEntity
        {
            IdEfector = 1,
            IdUsmya = usmya.Id
        };
        _context.EfectorUsmyas.Add(existing);
        await _context.SaveChangesAsync();

        var dto = new CreateEfectorUsmyaDto
        {
            IdEfector = 1,
            IdUsmya = usmya.Id
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("ya existe", result.Error);
    }

    [Fact]
    public async Task GetByUsmyaId_ReturnsCorrectRelationships()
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

        _context.EfectorUsmyas.AddRange(
            new EfectorUsmyaEntity { IdEfector = 1, IdUsmya = usmya.Id },
            new EfectorUsmyaEntity { IdEfector = 2, IdUsmya = usmya.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByUsmyaIdAsync(usmya.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetByEfectorId_ReturnsCorrectRelationships()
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

        _context.EfectorUsmyas.AddRange(
            new EfectorUsmyaEntity { IdEfector = 1, IdUsmya = usmya1.Id },
            new EfectorUsmyaEntity { IdEfector = 1, IdUsmya = usmya2.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByEfectorIdAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetUsmyaUsersByEfectorId_ReturnsUsmyaEntities()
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
            Nombre = "Test Referente 1",
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        var referente2 = new ReferenteAfectivoEntity
        {
            Nombre = "Test Referente 2",
            Telefono = "0987654321",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        _context.Referentes.AddRange(referente1, referente2);
        await _context.SaveChangesAsync();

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

        // Verify both Usmyas were saved
        var savedUsmyas = await _context.Usmyas.CountAsync();
        Assert.Equal(2, savedUsmyas);

        _context.EfectorUsmyas.AddRange(
            new EfectorUsmyaEntity { IdEfector = 1, IdUsmya = usmya1.Id },
            new EfectorUsmyaEntity { IdEfector = 1, IdUsmya = usmya2.Id }
        );
        await _context.SaveChangesAsync();

        // Verify both EfectorUsmyas were saved
        var savedEfectorUsmyas = await _context.EfectorUsmyas.CountAsync();
        Assert.Equal(2, savedEfectorUsmyas);

        // Act
        var result = await _service.GetUsmyaUsersByEfectorIdAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
        Assert.Contains(result.Data, u => u.Nombre == "Usmya 1");
        Assert.Contains(result.Data, u => u.Nombre == "Usmya 2");
    }

    [Fact]
    public async Task DeleteEfectorUsmya_ExistingRelation_ReturnsSuccess()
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

        var relation = new EfectorUsmyaEntity
        {
            IdEfector = 1,
            IdUsmya = usmya.Id
        };
        _context.EfectorUsmyas.Add(relation);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.DeleteAsync(relation.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(await _context.EfectorUsmyas.ToListAsync());
    }

    [Fact]
    public async Task DeleteByIds_ExistingRelation_ReturnsSuccess()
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

        var relation = new EfectorUsmyaEntity
        {
            IdEfector = 1,
            IdUsmya = usmya.Id
        };
        _context.EfectorUsmyas.Add(relation);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.DeleteByIdsAsync(1, usmya.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(await _context.EfectorUsmyas.ToListAsync());
    }

    [Fact]
    public async Task DeleteByIds_NonExistingRelation_ReturnsError()
    {
        // Act
        var result = await _service.DeleteByIdsAsync(999, 999);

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

        _context.EfectorUsmyas.AddRange(
            new EfectorUsmyaEntity { IdEfector = 1, IdUsmya = usmya1.Id },
            new EfectorUsmyaEntity { IdEfector = 2, IdUsmya = usmya2.Id },
            new EfectorUsmyaEntity { IdEfector = 1, IdUsmya = usmya2.Id }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Equal(3, result.Data.Count());
    }

    [Fact]
    public async Task DeleteEfectorUsmya_NonExisting_ReturnsError()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrad", result.Error);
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
    public async Task GetByUsmyaId_EmptyResults_ReturnsEmptyList()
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
        var result = await _service.GetByUsmyaIdAsync(usmya.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetByEfectorId_EmptyResults_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetByEfectorIdAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetUsmyaUsersByEfectorId_EmptyResults_ReturnsEmptyList()
    {
        // Act
        var result = await _service.GetUsmyaUsersByEfectorIdAsync(1);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task CreateEfectorUsmya_MultipleUsmyasForSameEfector_ReturnsSuccess()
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
            Telefono = "1234567890",
            Estado = ApprovalStatusEnum.Pendiente,
            UserId = user.Id
        };
        var referente2 = new ReferenteAfectivoEntity
        {
            Nombre = "Referente 2",
            Telefono = "0987654321",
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

        // Create first relation
        var dto1 = new CreateEfectorUsmyaDto
        {
            IdEfector = 1,
            IdUsmya = usmya1.Id
        };
        await _service.CreateAsync(dto1);

        // Create second relation
        var dto2 = new CreateEfectorUsmyaDto
        {
            IdEfector = 1,
            IdUsmya = usmya2.Id
        };

        // Act
        var result = await _service.CreateAsync(dto2);

        // Assert
        Assert.True(result.Success);
        var allRelations = await _context.EfectorUsmyas.CountAsync();
        Assert.Equal(2, allRelations);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
