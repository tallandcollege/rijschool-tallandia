using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Tallandia.Models;

public class Auto
{
    [Key]
    public int Id { get; set; }

    [StringLength(6)]
    public string Kenteken { get; set; } = string.Empty;

    [StringLength(50)]
    public string Merk { get; set; } = string.Empty;

    [Display(Name = "Heeft een automatische versnelling")]
    public bool Automaat { get; set; } = false;

    public virtual ICollection<Les> Lessen { get; set; } = [];
}
