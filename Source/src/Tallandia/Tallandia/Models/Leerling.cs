using System.ComponentModel.DataAnnotations;

namespace Tallandia.Models;

public class Leerling
{
    [Key]
    public int Id { get; set; }

    [StringLength(60)]
    public string Naam { get; set; } = string.Empty;

    [StringLength(30)]
    public string Adress { get; set; } = string.Empty;

    [StringLength(50)]
    public string Woonplaats { get; set; } = string.Empty;

    public virtual ICollection<Les> Lessen { get; set; } = [];
}
