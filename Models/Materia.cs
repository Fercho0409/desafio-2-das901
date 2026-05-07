using System.ComponentModel.DataAnnotations;

namespace ColegioSanJose.Models;

public class Materia
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(150)]
    [Display(Name = "Nombre de la Materia")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(10)]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Descripción")]
    public string? Descripcion { get; set; }

    public ICollection<Expediente> Expedientes { get; set; } = new List<Expediente>();
}
