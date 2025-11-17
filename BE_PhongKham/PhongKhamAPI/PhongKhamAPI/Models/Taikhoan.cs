using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("TAIKHOAN")]
public partial class Taikhoan
{
    [Key]
    [Column("MATK")]
    [StringLength(20)]
    [Unicode(false)]
    public string Matk { get; set; } = null!;

    [Column("MABS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabs { get; set; }

    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Manv { get; set; }

    [Column("TENDN")]
    [StringLength(50)]
    public string Tendn { get; set; } = null!;

    [Column("MATKHAU")]
    [StringLength(50)]
    [Unicode(false)]
    public string Matkhau { get; set; } = null!;

    [Column("NGAYTAO", TypeName = "datetime")]
    public DateTime? Ngaytao { get; set; }

    [Column("MAQUYEN")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maquyen { get; set; } = null!;

    [StringLength(10)]
    public string? ResetCode { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ResetExpiry { get; set; }

    [ForeignKey("Mabs")]
    [InverseProperty("Taikhoans")]
    public virtual Bacsi? MabsNavigation { get; set; }

    [ForeignKey("Manv")]
    [InverseProperty("Taikhoans")]
    public virtual Nhanvien? ManvNavigation { get; set; }

    [ForeignKey("Maquyen")]
    [InverseProperty("Taikhoans")]
    public virtual Quyen MaquyenNavigation { get; set; } = null!;
}
