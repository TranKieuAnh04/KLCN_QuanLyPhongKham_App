using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("BANGPHANCONG")]
public partial class Bangphancong
{
    [Key]
    [Column("MAPC")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mapc { get; set; } = null!;

    [Column("MABS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabs { get; set; }

    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Manv { get; set; }

    [Column("MAPHONG")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maphong { get; set; } = null!;

    [Column("NGAYLAM")]
    public DateOnly Ngaylam { get; set; }

    [Column("MACA")]
    [StringLength(10)]
    [Unicode(false)]
    public string Maca { get; set; } = null!;

    [Column("TRANGTHAI")]
    [StringLength(50)]
    public string? Trangthai { get; set; }

    [Column("NGUOITHAY")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Nguoithay { get; set; }

    [Column("GHI_CHU")]
    [StringLength(255)]
    public string? GhiChu { get; set; }

    [ForeignKey("Mabs")]
    [InverseProperty("BangphancongMabsNavigations")]
    public virtual Bacsi? MabsNavigation { get; set; }

    [ForeignKey("Maca")]
    [InverseProperty("Bangphancongs")]
    public virtual CaLamviec MacaNavigation { get; set; } = null!;

    [ForeignKey("Manv")]
    [InverseProperty("Bangphancongs")]
    public virtual Nhanvien? ManvNavigation { get; set; }

    [ForeignKey("Maphong")]
    [InverseProperty("Bangphancongs")]
    public virtual Phongkham MaphongNavigation { get; set; } = null!;

    [ForeignKey("Nguoithay")]
    [InverseProperty("BangphancongNguoithayNavigations")]
    public virtual Bacsi? NguoithayNavigation { get; set; }
}
