using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("HOADON")]
public partial class Hoadon
{
    [Key]
    [Column("MAHD")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mahd { get; set; } = null!;

    [Column("MABN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabn { get; set; }

    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Manv { get; set; }

    [Column("MAPTN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Maptn { get; set; }

    [Column("MAPCD")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mapcd { get; set; }

    [Column("MATT")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Matt { get; set; }

    [Column("THANHTIENHD", TypeName = "money")]
    public decimal? Thanhtienhd { get; set; }

    [ForeignKey("Mabn")]
    [InverseProperty("Hoadons")]
    public virtual Benhnhan? MabnNavigation { get; set; }

    [ForeignKey("Manv")]
    [InverseProperty("Hoadons")]
    public virtual Nhanvien? ManvNavigation { get; set; }

    [ForeignKey("Mapcd")]
    [InverseProperty("Hoadons")]
    public virtual Phieuchidinh? MapcdNavigation { get; set; }

    [ForeignKey("Maptn")]
    [InverseProperty("Hoadons")]
    public virtual ChitietLichkham? MaptnNavigation { get; set; }

    [ForeignKey("Matt")]
    [InverseProperty("Hoadons")]
    public virtual Toathuoc? MattNavigation { get; set; }
}
