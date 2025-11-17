using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("NHANVIEN")]
[Index("Tennv", Name = "UQ__NHANVIEN__A58D47C83804BFD7", IsUnique = true)]
public partial class Nhanvien
{
    [Key]
    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Manv { get; set; } = null!;

    [Column("MADONVI")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Madonvi { get; set; }

    [Column("TENNV")]
    [StringLength(50)]
    public string? Tennv { get; set; }

    [Column("GIOITINH")]
    [StringLength(50)]
    public string? Gioitinh { get; set; }

    [Column("NGAYSINH")]
    public DateOnly? Ngaysinh { get; set; }

    [Column("SDT")]
    [StringLength(11)]
    [Unicode(false)]
    public string? Sdt { get; set; }

    [Column("EMAIL")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("HINHANH")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Hinhanh { get; set; }

    [Column("MAQUYEN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Maquyen { get; set; }

    [Column("MALOAINV")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Maloainv { get; set; }

    [Column("MANVQL")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Manvql { get; set; }

    [InverseProperty("ManvNavigation")]
    public virtual ICollection<Bangphancong> Bangphancongs { get; set; } = new List<Bangphancong>();

    [InverseProperty("ManvNavigation")]
    public virtual ICollection<ChitietLichkham> ChitietLichkhams { get; set; } = new List<ChitietLichkham>();

    [InverseProperty("ManvNavigation")]
    public virtual ICollection<Hoadon> Hoadons { get; set; } = new List<Hoadon>();

    [InverseProperty("ManvqlNavigation")]
    public virtual ICollection<Nhanvien> InverseManvqlNavigation { get; set; } = new List<Nhanvien>();

    [ForeignKey("Madonvi")]
    [InverseProperty("Nhanviens")]
    public virtual Donvi? MadonviNavigation { get; set; }

    [ForeignKey("Maloainv")]
    [InverseProperty("Nhanviens")]
    public virtual Loainhanvien? MaloainvNavigation { get; set; }

    [ForeignKey("Manvql")]
    [InverseProperty("InverseManvqlNavigation")]
    public virtual Nhanvien? ManvqlNavigation { get; set; }

    [ForeignKey("Maquyen")]
    [InverseProperty("Nhanviens")]
    public virtual Quyen? MaquyenNavigation { get; set; }

    [InverseProperty("ManvNavigation")]
    public virtual ICollection<Taikhoan> Taikhoans { get; set; } = new List<Taikhoan>();
}
