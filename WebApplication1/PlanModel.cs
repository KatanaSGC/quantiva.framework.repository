using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace subscriptions.api.Model;

[Table("planes")]
public class PlanModel
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required(ErrorMessage = "El código de plan es obligatorio")]
    [MinLength(1, ErrorMessage = "El código de plan debe tener al menos 1 carácter")]
    [MaxLength(6, ErrorMessage = "El código de plan no puede superar los 6 caracteres")]
    public string CodigoPlan { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio")]
    [MaxLength(16, ErrorMessage = "El nombre no puede superar los 16 caracteres")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "La descripción es obligatoria")]
    [MaxLength(256, ErrorMessage = "La descripción no puede superar los 256 caracteres")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(0, double.MaxValue, ErrorMessage = "El precio debe ser mayor o igual a 0")]
    public float Precio { get; set; }

    [Required]
    public Moneda Moneda { get; set; } = Moneda.USD;

    [Range(0, int.MaxValue, ErrorMessage = "Los días de gracia deben ser mayor o igual a 0")]
    public int DiasGracia { get; set; } = 15;

    [Required]
    public TipoPlan Tipo { get; set; } = TipoPlan.BASICO;

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime? FechaCreacion { get; set; }
    
    public bool Activo { get; set; }

    [Required(ErrorMessage = "El país es obligatorio")]
    public int PaisId { get; set; }
}
