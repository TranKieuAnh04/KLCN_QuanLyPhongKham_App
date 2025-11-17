using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("CA_LAMVIEC")]
public partial class CaLamviec
{
    [Key]
    [Column("MACA")]
    [StringLength(10)]
    [Unicode(false)]
    public string Maca { get; set; } = null!;

    [Column("TENCA")]
    [StringLength(20)]
    public string? Tenca { get; set; }

    [Column("GIOBATDAU")]
    public TimeOnly? Giobatdau { get; set; }

    [Column("GIOKETTHUC")]
    public TimeOnly? Gioketthuc { get; set; }

    [InverseProperty("MacaNavigation")]
    public virtual ICollection<Bangphancong> Bangphancongs { get; set; } = new List<Bangphancong>();
}
