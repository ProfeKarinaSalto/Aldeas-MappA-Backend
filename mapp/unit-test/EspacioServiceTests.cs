using Xunit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using mapp.Data;
using mapp.Services;
using mapp.DTOs;
using mapp.Entities;
using mapp.Entities.Enums;

namespace unit_test;

public class EspacioServiceTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly EspacioService _service;

    public EspacioServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(warnings => warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new EspacioService(_context);
    }

    [Fact]
    public async Task CreateEspacio_ValidData_ReturnsSuccess()
    {
        // Arrange
        var dto = new CreateEspacioDto
        {
            Nombre = "Centro Comunitario Test",
            Telefono = "1234567890",
            TipoOrganizacion = "comunitario",
            Direccion = "Calle Test 123",
            Barrio = "Barrio Test",
            Encargado = "Juan Pérez",
            PoblacionVinculada = new List<string> { "ninos", "adolescentes" },
            DiasHorarios = "Lunes a Viernes 9-17",
            ActividadesPrincipales = "Educación y recreación",
            ActividadesSecundarias = "Deportes",
            Coordenadas = new CoordenadasDto { Lat = -34.603722, Lng = -58.381592 }
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(dto.Nombre, result.Data.Nombre);
        Assert.Equal(2, result.Data.PoblacionVinculada.Count);
    }

    [Fact]
    public async Task CreateEspacio_InvalidTipoOrganizacion_ReturnsError()
    {
        // Arrange
        var dto = new CreateEspacioDto
        {
            Nombre = "Centro Test",
            Telefono = "1234567890",
            TipoOrganizacion = "invalid_type",
            Direccion = "Calle Test 123",
            Barrio = "Barrio Test",
            Encargado = "Juan Pérez",
            PoblacionVinculada = new List<string> { "ninos" },
            DiasHorarios = "Lunes a Viernes",
            ActividadesPrincipales = "Educación"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválido", result.Error);
    }

    [Fact]
    public async Task GetById_ExistingEspacio_ReturnsEspacio()
    {
        // Arrange
        var espacio = new EspacioEntity
        {
            Nombre = "Test Espacio",
            Telefono = "1234567890",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test 123",
            Barrio = "Test Barrio",
            Encargado = "Test Encargado",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetByIdAsync(espacio.Id);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(espacio.Nombre, result.Data.Nombre);
    }

    [Fact]
    public async Task GetById_NonExistingEspacio_ReturnsError()
    {
        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrado", result.Error);
    }

    [Fact]
    public async Task UpdateEspacio_PartialUpdate_UpdatesOnlyProvidedFields()
    {
        // Arrange
        var espacio = new EspacioEntity
        {
            Nombre = "Original",
            Telefono = "1111111111",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Original Address",
            Barrio = "Original Barrio",
            Encargado = "Original Encargado",
            DiasHorarios = "Original",
            ActividadesPrincipales = "Original"
        };
        _context.Espacios.Add(espacio);
        await _context.SaveChangesAsync();

        var updateDto = new UpdateEspacioDto
        {
            Nombre = "Updated Name",
            Telefono = "2222222222"
        };

        // Act
        var result = await _service.UpdateAsync(espacio.Id, updateDto);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Updated Name", result.Data!.Nombre);
        Assert.Equal("2222222222", result.Data.Telefono);
        Assert.Equal("Original Address", result.Data.Direccion);
    }

    [Fact]
    public async Task DeleteEspacio_WithActividades_WithoutForce_ReturnsConflict()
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
        var result = await _service.DeleteAsync(espacio.Id, force: false);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("actividades asociadas", result.Error);
    }

    [Fact]
    public async Task DeleteEspacio_WithActividades_WithForce_DeletesEverything()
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
        var result = await _service.DeleteAsync(espacio.Id, force: true);

        // Assert
        Assert.True(result.Success);
        Assert.Empty(await _context.Espacios.ToListAsync());
        Assert.Empty(await _context.Actividades.ToListAsync());
    }

    [Fact]
    public async Task GetAll_ReturnsAllEspacios()
    {
        // Arrange
        var espacio1 = new EspacioEntity
        {
            Nombre = "Espacio 1",
            Telefono = "1111111111",
            TipoOrganizacion = TipoOrganizacionEnum.Comunitario,
            Direccion = "Test 1",
            Barrio = "Barrio 1",
            Encargado = "Encargado 1",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        var espacio2 = new EspacioEntity
        {
            Nombre = "Espacio 2",
            Telefono = "2222222222",
            TipoOrganizacion = TipoOrganizacionEnum.Educacion,
            Direccion = "Test 2",
            Barrio = "Barrio 2",
            Encargado = "Encargado 2",
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };
        _context.Espacios.AddRange(espacio1, espacio2);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.True(result.Success);
        Assert.Equal(2, result.Data.Count());
    }

    [Fact]
    public async Task DeleteEspacio_NonExisting_ReturnsError()
    {
        // Act
        var result = await _service.DeleteAsync(999);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrado", result.Error);
    }

    [Fact]
    public async Task DeleteEspacio_NoActividades_ReturnsSuccess()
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
        var result = await _service.DeleteAsync(espacio.Id);

        // Assert
        Assert.True(result.Success);
        var deleted = await _context.Espacios.FindAsync(espacio.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task UpdateEspacio_NonExisting_ReturnsError()
    {
        // Arrange
        var dto = new UpdateEspacioDto
        {
            Nombre = "Updated"
        };

        // Act
        var result = await _service.UpdateAsync(999, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("no encontrado", result.Error);
    }

    [Fact]
    public async Task UpdateEspacio_InvalidTipoOrganizacion_ReturnsError()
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

        var dto = new UpdateEspacioDto
        {
            TipoOrganizacion = "invalid_type"
        };

        // Act
        var result = await _service.UpdateAsync(espacio.Id, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválido", result.Error);
    }

    [Fact]
    public async Task UpdateEspacio_InvalidPoblacion_ReturnsError()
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

        var dto = new UpdateEspacioDto
        {
            PoblacionVinculada = new List<string> { "invalid_poblacion" }
        };

        // Act
        var result = await _service.UpdateAsync(espacio.Id, dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválida", result.Error);
    }

    [Fact]
    public async Task CreateEspacio_InvalidPoblacion_ReturnsError()
    {
        // Arrange
        var dto = new CreateEspacioDto
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = "comunitario",
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            PoblacionVinculada = new List<string> { "invalid_poblacion" },
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("inválida", result.Error);
    }

    [Fact]
    public async Task CreateEspacio_WithCoordenadas_ReturnsSuccess()
    {
        // Arrange
        var dto = new CreateEspacioDto
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = "comunitario",
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            PoblacionVinculada = new List<string> { "ninos" },
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test",
            Coordenadas = new CoordenadasDto { Lat = -34.603722, Lng = -58.381592 }
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.Coordenadas);
        Assert.Equal(-34.603722, result.Data.Coordenadas.Lat);
        Assert.Equal(-58.381592, result.Data.Coordenadas.Lng);
    }

    [Fact]
    public async Task CreateEspacio_WithoutCoordenadas_ReturnsSuccess()
    {
        // Arrange
        var dto = new CreateEspacioDto
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = "comunitario",
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            PoblacionVinculada = new List<string> { "ninos" },
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Null(result.Data.Coordenadas);
    }

    [Fact]
    public async Task CreateEspacio_MultiplePoblaciones_ReturnsSuccess()
    {
        // Arrange
        var dto = new CreateEspacioDto
        {
            Nombre = "Test",
            Telefono = "1234567890",
            TipoOrganizacion = "comunitario",
            Direccion = "Test",
            Barrio = "Test",
            Encargado = "Test",
            PoblacionVinculada = new List<string> { "ninos", "adolescentes", "adultos" },
            DiasHorarios = "Test",
            ActividadesPrincipales = "Test"
        };

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(3, result.Data.PoblacionVinculada.Count);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
