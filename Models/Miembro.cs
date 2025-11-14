namespace LamaMembers.App.Models;

public class Miembro
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public int? NumeroMiembro { get; set; }
    public string? Cargo { get; set; }
    public string? CorreoElectronico { get; set; }
    public string? Celular { get; set; }
    public DateTime? FechaIngreso { get; set; }
    public DateTime? FechaNacimiento { get; set; }
    public string? Direccion { get; set; }
    public string? Cedula { get; set; }
    public string? RH { get; set; }
    public string? EPS { get; set; }
    public string? Padrino { get; set; }
    public string? FotoUrl { get; set; }
    public string? ContactoEmergenciaNombre { get; set; }
    public string? ContactoEmergenciaTelefono { get; set; }
    public string? ContactoEmergenciaRelacion { get; set; }
    public string? Ciudad { get; set; }
    public string? Rango { get; set; }
    public string? Estatus { get; set; }
    public string? PlacaMatricula { get; set; }
    public string? Moto { get; set; }
    public int? AnoModelo { get; set; }
    public string? Marca { get; set; }
    public int? CilindrajeCC { get; set; }
    public DateTime? FechaExpedicionLicenciaConduccion { get; set; }
    public DateTime? FechaExpedicionSOAT { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}
