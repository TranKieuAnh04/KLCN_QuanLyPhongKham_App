using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[PrimaryKey("Matt", "Mathuoc")]
[Table("CHITIETTOATHUOC")]
public partial class Chitiettoathuoc
{
    [Key]
    [Column("MATT")]
    [StringLength(20)]
    [Unicode(false)]
    public string Matt { get; set; } = null!;

    [Key]
    [Column("MATHUOC")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mathuoc { get; set; } = null!;

    [Column("DVT")]
    [StringLength(50)]
    public string? Dvt { get; set; }

    [Column("SONGAYUONG")]
    public int? Songayuong { get; set; }

    [Column("SANG")]
    public int? Sang { get; set; }

    [Column("TRUA")]
    public int? Trua { get; set; }

    [Column("TOI")]
    public int? Toi { get; set; }

    [Column("TONGSOLUONG")]
    public int? Tongsoluong { get; set; }

    [ForeignKey("Mathuoc")]
    [InverseProperty("Chitiettoathuocs")]
    public virtual Danhmucthuoc MathuocNavigation { get; set; } = null!;

    [ForeignKey("Matt")]
    [InverseProperty("Chitiettoathuocs")]
    public virtual Toathuoc MattNavigation { get; set; } = null!;
}
