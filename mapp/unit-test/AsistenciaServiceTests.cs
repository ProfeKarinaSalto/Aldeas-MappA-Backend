using Xunit;
using Microsoft.EntityFrameworkCore;
using mapp.Data;
using mapp.Services;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;

namespace unit_test;

public class AsistenciaServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly AsistenciaService _service;

    public AsistenciaServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new AsistenciaService(_context);
    }

    [Fact]
    public async Task CreateAsistencia_ValidData_ReturnsSuccess()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);

        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var dto = new CreateAsistenciaDto
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = "presente",
            Observacion = "Participó activamente"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("presente", result.Data.Estado);
    }

    [Fact]
    public async Task CreateAsistencia_NonExistingActividad_ReturnsError()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);
        await _context.SaveChangesAsync();

        var dto = new CreateAsistenciaDto
        {
            IdActividad = 999,
            IdUser = user.Id,
            Estado = "presente",
            Observacion = "Test"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("actividad", result.Error?.ToLower());
    }

    [Fact]
    public async Task CreateAsistencia_NonExistingUser_ReturnsError()
    {
        // Arrange
        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var dto = new CreateAsistenciaDto
        {
            IdActividad = actividad.Id,
            IdUser = 999,
            Estado = "presente",
            Observacion = "Test"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("usuario", result.Error?.ToLower());
    }

    [Fact]
    public async Task CreateAsistencia_InvalidEstado_ReturnsError()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var dto = new CreateAsistenciaDto
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = "invalid_estado",
            Observacion = "Test"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválido", result.Error);
    }

    [Fact]
    public async Task GetByActividadId_ReturnsOnlyAsistenciasFromActividad()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad1 = new ActividadEntity
        {
            Nombre = "Act 1",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        var actividad2 = new ActividadEntity
        {
            Nombre = "Act 2",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.AddRange(actividad1, actividad2);
        await _context.SaveChangesAsync();

        _context.Asistencias.AddRange(
            new AsistenciaEntity
            {
                IdActividad = actividad1.Id,
                IdUser = user.Id,
                Estado = EstadoAsistenciaEnum.Presente,
                Observacion = "Test 1"
            },
            new AsistenciaEntity
            {
                IdActividad = actividad1.Id,
                IdUser = user.Id,
                Estado = EstadoAsistenciaEnum.Ausente,
                Observacion = "Test 2"
            },
            new AsistenciaEntity
            {
                IdActividad = actividad2.Id,
                IdUser = user.Id,
                Estado = EstadoAsistenciaEnum.Presente,
                Observacion = "Test 3"
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByActividadIdAsync(actividad1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetByUserId_ReturnsOnlyAsistenciasFromUser()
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

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        _context.Asistencias.AddRange(
            new AsistenciaEntity
            {
                IdActividad = actividad.Id,
                IdUser = user1.Id,
                Estado = EstadoAsistenciaEnum.Presente,
                Observacion = "Test 1"
            },
            new AsistenciaEntity
            {
                IdActividad = actividad.Id,
                IdUser = user1.Id,
                Estado = EstadoAsistenciaEnum.Ausente,
                Observacion = "Test 2"
            },
            new AsistenciaEntity
            {
                IdActividad = actividad.Id,
                IdUser = user2.Id,
                Estado = EstadoAsistenciaEnum.Presente,
                Observacion = "Test 3"
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByUserIdAsync(user1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task UpdateAsistencia_PartialUpdate_UpdatesOnlyProvidedFields()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var asistencia = new AsistenciaEntity
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = EstadoAsistenciaEnum.Ausente,
            Observacion = "Original"
        };
        _context.Asistencias.Add(asistencia);
        await _context.SaveChangesAsync();

        var updateDto = new UpdateAsistenciaDto
        {
            Estado = "presente",
            Observacion = "Updated observation"
        };

        // Act
        var result = await _service.UpdateAsync(asistencia.Id, updateDto);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("presente", result.Data!.Estado);
        Assert.Equal("Updated observation", result.Data.Observacion);
    }

    [Fact]
    public async Task GetAll_ReturnsAllAsistencias()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var asistencia1 = new AsistenciaEntity
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = EstadoAsistenciaEnum.Presente,
            Observacion = "Test"
        };
        var asistencia2 = new AsistenciaEntity
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = EstadoAsistenciaEnum.Ausente,
            Observacion = "Test"
        };
        _context.Asistencias.AddRange(asistencia1, asistencia2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetById_NonExistingAsistencia_ReturnsError()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrada", result.Error);
    }

    [Fact]
    public async Task GetById_ExistingAsistencia_ReturnsAsistencia()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var asistencia = new AsistenciaEntity
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = EstadoAsistenciaEnum.Presente,
            Observacion = "Test"
        };
        _context.Asistencias.Add(asistencia);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(asistencia.Id);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("presente", result.Data.Estado);
    }

    [Fact]
    public async Task DeleteAsistencia_ExistingAsistencia_ReturnsSuccess()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var asistencia = new AsistenciaEntity
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = EstadoAsistenciaEnum.Presente,
            Observacion = "Test"
        };
        _context.Asistencias.Add(asistencia);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.DeleteAsync(asistencia.Id);

        // Assert
        Assert.True(result.Success);
        var deleted = await _context.Asistencias.FindAsync(asistencia.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteAsistencia_NonExistingAsistencia_ReturnsError()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrada", result.Error);
    }

    [Fact]
    public async Task UpdateAsistencia_NonExistingAsistencia_ReturnsError()
    {
        // Arrange
        var dto = new UpdateAsistenciaDto
        {
            Estado = "presente"
        };

        // Act
        var result = await _service.UpdateAsync(999, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrada", result.Error);
    }

    [Fact]
    public async Task UpdateAsistencia_InvalidEstado_ReturnsError()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var asistencia = new AsistenciaEntity
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = EstadoAsistenciaEnum.Presente,
            Observacion = "Test"
        };
        _context.Asistencias.Add(asistencia);
        await _context.SaveChangesAsync();

        var dto = new UpdateAsistenciaDto
        {
            Estado = "invalid_estado"
        };

        // Act
        var result = await _service.UpdateAsync(asistencia.Id, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválido", result.Error);
    }

    [Fact]
    public async Task GetByActividadId_EmptyResults_ReturnsEmptyList()
    {
        // Arrange
        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByActividadIdAsync(actividad.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task GetByUserId_EmptyResults_ReturnsEmptyList()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByUserIdAsync(user.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task CreateAsistencia_AusenteEstado_ReturnsSuccess()
    {
        // Arrange
        var user = new UserEntity
        {
            Email = "test@test.com",
            PasswordHash = "hash",
            Role = UserRoleEnum.DefaultUser
        };
        _context.Usuarios.Add(user);

        var espacio = new EspacioEntity
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var actividad = new ActividadEntity
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = TimeOnly.FromDateTime(DateTime.Now),
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var dto = new CreateAsistenciaDto
        {
            IdActividad = actividad.Id,
            IdUser = user.Id,
            Estado = "ausente",
            Observacion = "Test"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("ausente", result.Data.Estado);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
