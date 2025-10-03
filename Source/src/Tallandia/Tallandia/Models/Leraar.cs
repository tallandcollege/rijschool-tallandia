using System.ComponentModel.DataAnnotations;

namespace Tallandia.Models;

public class Leraar
{
    [Key]
    public int Id { get; set; }

    [StringLength(60)]
    public string Naam { get; set; } = string.Empty;

    public virtual ICollection<Les> Lessen { get; set; } = [];
}
