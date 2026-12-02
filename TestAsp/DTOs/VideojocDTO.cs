using System;
using System.ComponentModel.DataAnnotations;

namespace TestAsp.DTOs;

public class VideojocDTO {
    [Required, MaxLength(100)]
    public required string Titol { get; set; }

    [Range(0, 100)]
    public decimal Preu { get; set; }

    public required string Plataforma { get; set; }

    public DateTime DataLlancament { get; set; }

    public int EstudiID { get; set; }
}
