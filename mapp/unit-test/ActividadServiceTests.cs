using Xunit;
using Microsoft.EntityFrameworkCore;
using mapp.Data;
using mapp.Services;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;

namespace unit_test;

public class ActividadServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly ActividadService _service;

    public ActividadServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new ActividadService(_context);
    }

    [Fact]
    public async Task CreateActividad_ValidData_ReturnsSuccess()
    {
        // Arrange
        var espacio = new EspacioEntity
        {
            Nombre = "Test Espacio",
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

        var dto = new CreateActividadDto
        {
            Nombre = "Taller de Arte",
            Descripcion = "Taller de pintura para niños",
            Dia = "2025-12-01",
            Hora = "10:00",
            HoraFin = "12:00",
            Responsable = "María López",
            EspacioId = espacio.Id,
            Lugar = "Sala Principal",
            EsFija = true
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(dto.Nombre, result.Data.Nombre);
        Assert.Equal("10:00", result.Data.Hora);
        Assert.Equal("12:00", result.Data.HoraFin);
    }

    [Fact]
    public async Task CreateActividad_NonExistingEspacio_ReturnsError()
    {
        // Arrange
        var dto = new CreateActividadDto
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = "2025-12-01",
            Hora = "10:00",
            Responsable = "Test",
            EspacioId = 999,
            Lugar = "Test",
            EsFija = false
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no existe", result.Error);
    }

    [Fact]
    public async Task CreateActividad_InvalidDateFormat_ReturnsError()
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

        var dto = new CreateActividadDto
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = "invalid-date",
            Hora = "10:00",
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("fecha inválido", result.Error);
    }

    [Fact]
    public async Task CreateActividad_InvalidHoraFormat_ReturnsError()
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

        var dto = new CreateActividadDto
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = "2025-12-01",
            Hora = "invalid-time",
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("hora inválido", result.Error);
    }

    [Fact]
    public async Task CreateActividad_HoraFinBeforeHora_ReturnsError()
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

        var dto = new CreateActividadDto
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = "2025-12-01",
            Hora = "14:00",
            HoraFin = "10:00",
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("mayor o igual", result.Error);
    }

    [Fact]
    public async Task UpdateActividad_PartialUpdate_UpdatesOnlyProvidedFields()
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
            Nombre = "Original",
            Descripcion = "Original Desc",
            Dia = DateOnly.FromDateTime(DateTime.Now),
            Hora = new TimeOnly(10, 0),
            Responsable = "Original",
            EspacioId = espacio.Id,
            Lugar = "Original",
            EsFija = false
        };
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();

        var updateDto = new UpdateActividadDto
        {
            Nombre = "Updated Name",
            Hora = "14:00"
        };

        // Act
        var result = await _service.UpdateAsync(actividad.Id, updateDto);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Updated Name", result.Data!.Nombre);
        Assert.Equal("14:00", result.Data.Hora);
        Assert.Equal("Original Desc", result.Data.Descripcion);
    }

    [Fact]
    public async Task GetByEspacioId_ReturnsOnlyActividadesFromEspacio()
    {
        // Arrange
        var espacio1 = new EspacioEntity
        {
            Nombre = "Espacio 1",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        var espacio2 = new EspacioEntity
        {
            Nombre = "Espacio 2",
            Telefono = "0987654321",
            TipoOrganizacion = TipoOrganizacionEnum.Deportiva,
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.AddRange(espacio1, espacio2);
        await _context.SaveChangesAsync();

        _context.Actividades.AddRange(
            new ActividadEntity
            {
                Nombre = "Act 1",
                Descripcion = "Test",
                Dia = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now),
                Responsable = "Test",
                EspacioId = espacio1.Id,
                Lugar = "Test",
                EsFija = false
            },
            new ActividadEntity
            {
                Nombre = "Act 2",
                Descripcion = "Test",
                Dia = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now),
                Responsable = "Test",
                EspacioId = espacio1.Id,
                Lugar = "Test",
                EsFija = false
            },
            new ActividadEntity
            {
                Nombre = "Act 3",
                Descripcion = "Test",
                Dia = DateOnly.FromDateTime(DateTime.Now),
                Hora = TimeOnly.FromDateTime(DateTime.Now),
                Responsable = "Test",
                EspacioId = espacio2.Id,
                Lugar = "Test",
                EsFija = false
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByEspacioIdAsync(espacio1.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetAll_ReturnsAllActividades()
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

        var actividad1 = new ActividadEntity
        {
            Nombre = "Test 1",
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
            Nombre = "Test 2",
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

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task GetById_NonExistingActividad_ReturnsError()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrada", result.Error);
    }

    [Fact]
    public async Task GetById_ExistingActividad_ReturnsActividad()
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
        var result = await _service.GetByIdAsync(actividad.Id);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(actividad.Nombre, result.Data.Nombre);
    }

    [Fact]
    public async Task DeleteActividad_ExistingActividad_ReturnsSuccess()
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
        var result = await _service.DeleteAsync(actividad.Id);

        // Assert
        Assert.True(result.Success);
        var deleted = await _context.Actividades.FindAsync(actividad.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteActividad_NonExistingActividad_ReturnsError()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrada", result.Error);
    }

    [Fact]
    public async Task UpdateActividad_NonExistingActividad_ReturnsError()
    {
        // Arrange
        var dto = new UpdateActividadDto
        {
            Nombre = "Updated"
        };

        // Act
        var result = await _service.UpdateAsync(999, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrada", result.Error);
    }

    [Fact]
    public async Task UpdateActividad_InvalidDia_ReturnsError()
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

        var dto = new UpdateActividadDto
        {
            Dia = "invalid-date"
        };

        // Act
        var result = await _service.UpdateAsync(actividad.Id, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválido", result.Error);
    }

    [Fact]
    public async Task UpdateActividad_InvalidHora_ReturnsError()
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

        var dto = new UpdateActividadDto
        {
            Hora = "invalid-time"
        };

        // Act
        var result = await _service.UpdateAsync(actividad.Id, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválido", result.Error);
    }

    [Fact]
    public async Task GetByEspacioId_EmptyResults_ReturnsEmptyList()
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

        // Act
        var result = await _service.GetByEspacioIdAsync(espacio.Id);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(result.Data);
    }

    [Fact]
    public async Task CreateActividad_WithoutHoraFin_ReturnsSuccess()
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

        var dto = new CreateActividadDto
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = "2025-12-01",
            Hora = "10:00",
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = false
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Null(result.Data.HoraFin);
    }

    [Fact]
    public async Task CreateActividad_EsFijaTrue_ReturnsSuccess()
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

        var dto = new CreateActividadDto
        {
            Nombre = "Test",
            Descripcion = "Test",
            Dia = "2025-12-01",
            Hora = "10:00",
            Responsable = "Test",
            EspacioId = espacio.Id,
            Lugar = "Test",
            EsFija = true
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.True(result.Data.EsFija);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
