namespace ColegioSanJose.Models;

public class PromedioAlumnoViewModel
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Carne { get; set; } = string.Empty;
    public decimal Promedio { get; set; }
    public int TotalMaterias { get; set; }
}
