using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[PrimaryKey("Madonvi", "Maphong")]
[Table("DONVI_PHONG")]
public partial class DonviPhong
{
    [Key]
    [Column("MADONVI")]
    [StringLength(20)]
    [Unicode(false)]
    public string Madonvi { get; set; } = null!;

    [Key]
    [Column("MAPHONG")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maphong { get; set; } = null!;

    [Column("MOTA")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Mota { get; set; }

    [ForeignKey("Madonvi")]
    [InverseProperty("DonviPhongs")]
    public virtual Donvi MadonviNavigation { get; set; } = null!;

    [ForeignKey("Maphong")]
    [InverseProperty("DonviPhongs")]
    public virtual Phongkham MaphongNavigation { get; set; } = null!;
}
