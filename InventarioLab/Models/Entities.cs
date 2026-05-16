using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventarioLab.Models;

public class Laboratorio
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Ubicacion { get; set; }

    [StringLength(120)]
    public string? Area { get; set; }

    [StringLength(120)]
    public string? Responsable { get; set; }

    public int? Capacidad { get; set; }

    [StringLength(500)]
    public string? Notas { get; set; }

    public virtual List<Equipo>? Equipos { get; set; } = new();
}

public class Equipo
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Tipo { get; set; } = "PC";

    [StringLength(80)]
    public string? Marca { get; set; }

    [StringLength(80)]
    public string? Modelo { get; set; }

    [Required]
    [StringLength(80)]
    public string NumeroSerie { get; set; } = string.Empty;

    [StringLength(80)]
    public string? EtiquetaInterna { get; set; }

    [StringLength(40)]
    public string Estado { get; set; } = "operativo";

    public DateTime? FechaAdquisicion { get; set; }

    [StringLength(120)]
    public string? Proveedor { get; set; }

    public DateTime? GarantiaHasta { get; set; }

    [StringLength(80)]
    public string? Cpu { get; set; }

    [StringLength(40)]
    public string? Ram { get; set; }

    [StringLength(80)]
    public string? Almacenamiento { get; set; }

    [StringLength(80)]
    public string? SistemaOperativo { get; set; }

    public int? LaboratorioId { get; set; }

    [ForeignKey("LaboratorioId")]
    public virtual Laboratorio? Laboratorio { get; set; }
}

public class Periferico
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(40)]
    public string Tipo { get; set; } = "teclado";

    [StringLength(80)]
    public string? Marca { get; set; }

    [StringLength(80)]
    public string? Modelo { get; set; }

    [StringLength(80)]
    public string? NumeroSerie { get; set; }

    public int Cantidad { get; set; } = 1;

    [StringLength(40)]
    public string Estado { get; set; } = "operativo";

    public int? EquipoId { get; set; }
    [ForeignKey("EquipoId")]
    public virtual Equipo? Equipo { get; set; }

    public int? LaboratorioId { get; set; }
    [ForeignKey("LaboratorioId")]
    public virtual Laboratorio? Laboratorio { get; set; }
}

public class Software
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(40)]
    public string? Version { get; set; }

    [StringLength(40)]
    public string Licencia { get; set; } = "libre";

    [StringLength(120)]
    public string? ClaveLicencia { get; set; }

    public DateTime? FechaVencimiento { get; set; }

    public int? CantidadLicencias { get; set; }

    [StringLength(300)]
    public string? Notas { get; set; }
}

public class Prestamo
{
    [Key]
    public int Id { get; set; }

    public int EquipoId { get; set; }
    [ForeignKey("EquipoId")]
    public virtual Equipo? Equipo { get; set; }

    [Required]
    [StringLength(120)]
    public string Solicitante { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Curso { get; set; }

    public DateTime FechaSalida { get; set; } = DateTime.Now;

    public DateTime? FechaDevolucion { get; set; }

    [StringLength(20)]
    public string Estado { get; set; } = "activo";

    [StringLength(300)]
    public string? Notas { get; set; }
}

public class Mantenimiento
{
    [Key]
    public int Id { get; set; }

    public int EquipoId { get; set; }
    [ForeignKey("EquipoId")]
    public virtual Equipo? Equipo { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;

    [Required]
    [StringLength(40)]
    public string Tipo { get; set; } = "preventivo";

    [Required]
    [StringLength(500)]
    public string Descripcion { get; set; } = string.Empty;

    [StringLength(120)]
    public string? Tecnico { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal? Costo { get; set; }

    [StringLength(40)]
    public string Estado { get; set; } = "completado";
}

// --- NUEVOS MODELOS AGREGADOS ---

public class Alquiler
{
    [Key]
    public int Id { get; set; }

    public int EquipoId { get; set; }
    [ForeignKey("EquipoId")]
    public virtual Equipo? Equipo { get; set; }

    [Required(ErrorMessage = "El nombre del estudiante es obligatorio")]
    [StringLength(120)]
    public string NombreEstudiante { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de carnet es obligatorio")]
    [StringLength(50)]
    public string CarnetEstudiante { get; set; } = string.Empty;

    public DateTime FechaAlquiler { get; set; } = DateTime.Now;

    public DateTime? FechaEntregaPrevista { get; set; }

    [StringLength(20)]
    public string Estado { get; set; } = "en uso";

    [StringLength(300)]
    public string? Notas { get; set; }
}

public class Configuracion
{
    [Key]
    public int Id { get; set; }

    [StringLength(200)]
    public string? NombreInstitucion { get; set; }

    [StringLength(300)]
    public string? Direccion { get; set; }

    [StringLength(50)]
    public string? Telefono { get; set; }

    [StringLength(100)]
    public string? Email { get; set; }
}