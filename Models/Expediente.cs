using System.ComponentModel.DataAnnotations;

namespace ColegioSanJose.Models;

public class Expediente
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Seleccione un alumno.")]
    [Display(Name = "Alumno")]
    public int AlumnoId { get; set; }
    public Alumno? Alumno { get; set; }

    [Required(ErrorMessage = "Seleccione una materia.")]
    [Display(Name = "Materia")]
    public int MateriaId { get; set; }
    public Materia? Materia { get; set; }

    [Required(ErrorMessage = "La nota final es obligatoria.")]
    [Range(0, 10, ErrorMessage = "La nota debe estar entre 0 y 10.")]
    [Display(Name = "Nota Final")]
    public decimal NotaFinal { get; set; }

    [StringLength(500)]
    [Display(Name = "Observaciones")]
    public string? Observaciones { get; set; }

    [Display(Name = "Fecha de Registro")]
    public DateTime FechaRegistro { get; set; } = DateTime.Now;
}
