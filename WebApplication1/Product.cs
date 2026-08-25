using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace subscriptions.api.Model;

[Table("Products")]
public class Product
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int idProducto { get; set; }

    [Required]
    [MaxLength(50)]
    public string internalCode { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? partNumber { get; set; }

    public string? descripcion { get; set; }
}
