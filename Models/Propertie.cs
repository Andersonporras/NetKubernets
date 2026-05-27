using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NetKubernets.Model;

public class Propertie{
    [Key]
    [Required]
    public int Id { get; set; }

    public string? Name { get; set; }

    public String? Address { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,4)")]
    public decimal price { get; set; }

    public string? Picture { get; set; }

    public DateTime? DateCreation { get; set; }

    public Guid? UserId { get; set; }
}