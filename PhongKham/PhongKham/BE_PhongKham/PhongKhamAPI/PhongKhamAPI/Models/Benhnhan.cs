using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("BENHNHAN")]
public partial class Benhnhan
{
    [Key]
    [Column("MABN")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mabn { get; set; } = null!;

    [Column("TENBN")]
    [StringLength(50)]
    public string? Tenbn { get; set; }

    [Column("NGAYSINH")]
    public DateOnly? Ngaysinh { get; set; }

    [Column("CCCD")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Cccd { get; set; }

    [Column("GIOITINH")]
    [StringLength(10)]
    public string? Gioitinh { get; set; }

    [Column("DIACHI")]
    [StringLength(50)]
    public string? Diachi { get; set; }

    [Column("SDT")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Sdt { get; set; }

    [Column("EMAIL")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("THEBHYT")]
    [StringLength(15)]
    [Unicode(false)]
    public string? Thebhyt { get; set; }

    [InverseProperty("MabnNavigation")]
    public virtual ICollection<ChitietLichkham> ChitietLichkhams { get; set; } = new List<ChitietLichkham>();

    [InverseProperty("MabnNavigation")]
    public virtual ICollection<Hoadon> Hoadons { get; set; } = new List<Hoadon>();

    [InverseProperty("MabnNavigation")]
    public virtual ICollection<Phieuhenlichkham> Phieuhenlichkhams { get; set; } = new List<Phieuhenlichkham>();

    [InverseProperty("MabnNavigation")]
    public virtual ICollection<Phieukhambenh> Phieukhambenhs { get; set; } = new List<Phieukhambenh>();
}
