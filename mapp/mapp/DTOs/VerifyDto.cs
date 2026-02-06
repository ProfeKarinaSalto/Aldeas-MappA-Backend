using System.ComponentModel.DataAnnotations;

namespace mapp.DTOs;

public class VerifyDto
{
    [Required]
    public int Id { get; set; }
}