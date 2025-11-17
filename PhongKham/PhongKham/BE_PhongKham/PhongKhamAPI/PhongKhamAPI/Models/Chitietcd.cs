using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[PrimaryKey("Mapcd", "Mactdv", "Madv")]
[Table("CHITIETCD")]
public partial class Chitietcd
{
    [Key]
    [Column("MAPCD")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mapcd { get; set; } = null!;

    [Key]
    [Column("MADV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Madv { get; set; } = null!;

    [Key]
    [Column("MACTDV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mactdv { get; set; } = null!;

    [Column("MOTA")]
    public string? Mota { get; set; }

    [Column("KETQUA")]
    public string? Ketqua { get; set; }

    [Column("HINHANH")]
    public string? Hinhanh { get; set; }

    [ForeignKey("Mactdv")]
    [InverseProperty("Chitietcds")]
    public virtual CtDichvu MactdvNavigation { get; set; } = null!;

    [ForeignKey("Madv")]
    [InverseProperty("Chitietcds")]
    public virtual Danhmucdichvu MadvNavigation { get; set; } = null!;

    [ForeignKey("Mapcd")]
    [InverseProperty("Chitietcds")]
    public virtual Phieuchidinh MapcdNavigation { get; set; } = null!;
}
