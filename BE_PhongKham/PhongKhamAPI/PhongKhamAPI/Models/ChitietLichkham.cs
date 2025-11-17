using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("CHITIET_LICHKHAM")]
public partial class ChitietLichkham
{
    [Key]
    [Column("MAPTN")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maptn { get; set; } = null!;

    [Column("MABN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabn { get; set; }

    [Column("STT")]
    public int? Stt { get; set; }

    [Column("TRIEUCHUNG")]
    [StringLength(50)]
    public string? Trieuchung { get; set; }

    [Column("MAPHONG")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Maphong { get; set; }

    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Manv { get; set; }

    [Column("NGAYTIEPNHAN", TypeName = "datetime")]
    public DateTime? Ngaytiepnhan { get; set; }

    [Column("THANHTIENTN", TypeName = "money")]
    public decimal? Thanhtientn { get; set; }

    [Column("TRANGTHAI")]
    [StringLength(50)]
    public string? Trangthai { get; set; }

    [InverseProperty("MaptnNavigation")]
    public virtual ICollection<Hoadon> Hoadons { get; set; } = new List<Hoadon>();

    [ForeignKey("Mabn")]
    [InverseProperty("ChitietLichkhams")]
    public virtual Benhnhan? MabnNavigation { get; set; }

    [ForeignKey("Manv")]
    [InverseProperty("ChitietLichkhams")]
    public virtual Nhanvien? ManvNavigation { get; set; }

    [ForeignKey("Maphong")]
    [InverseProperty("ChitietLichkhams")]
    public virtual Phongkham? MaphongNavigation { get; set; }
}
