using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tallandia.Models;

public class Les
{
    public int Id { get; set; }

    [DataType(DataType.Date)]
    public DateOnly Datum { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly Tijd { get; set; }

    public int LeerlingId { get; set; }

    [ForeignKey(nameof(LeerlingId))]
    public virtual Leerling? Leerling { get; set; }

    public int LeraarId { get; set; }

    [ForeignKey(nameof(LeraarId))]
    public virtual Leraar? Leraar { get; set; }

    public int AutoId { get; set; }

    [ForeignKey(nameof(AutoId))]
    public virtual Auto? Auto { get; set; }
}