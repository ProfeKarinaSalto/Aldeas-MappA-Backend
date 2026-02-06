using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace mapp.Entities;

public class EventEntity
{
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(255)]
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    [Required]
    public DateTime Dia { get; set; }
    [Required]
    [MaxLength(10)]
    public string HoraInicio { get; set; } = string.Empty;
    [MaxLength(10)]
    public string? HoraFin { get; set; }
    public string? Responsable { get; set; }
    public int EspacioId { get; set; }
    public string? Lugar { get; set; }
    public bool EsFija { get; set; } = false;
    public string? Tipo { get; set; }
    public string? Estado { get; set; }
    public string? Prioridad { get; set; }
    public List<string>? Tags { get; set; }
    public int UserId { get; set; }
    public DateTime CreadaEn { get; set; }
    public DateTime ActualizadaEn { get; set; }
}

