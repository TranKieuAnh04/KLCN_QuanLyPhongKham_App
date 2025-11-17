using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("BACSI")]
[Index("Tenbs", Name = "UQ__BACSI__A58D67466EEE05A8", IsUnique = true)]
public partial class Bacsi
{
    [Key]
    [Column("MABS")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mabs { get; set; } = null!;

    [Column("MADONVI")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Madonvi { get; set; }

    [Column("TENBS")]
    [StringLength(50)]
    public string? Tenbs { get; set; }

    [Column("GIOITINH")]
    [StringLength(50)]
    public string? Gioitinh { get; set; }

    [Column("NGAYSINH")]
    public DateOnly? Ngaysinh { get; set; }

    [Column("SDT")]
    [StringLength(11)]
    [Unicode(false)]
    public string? Sdt { get; set; }

    [Column("MOTA")]
    [StringLength(255)]
    [Unicode(false)]
    public string? Mota { get; set; }

    [Column("HINHANH")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Hinhanh { get; set; }

    [Column("MAQUYEN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Maquyen { get; set; }

    [Column("EMAIL")]
    [StringLength(50)]
    [Unicode(false)]
    public string? Email { get; set; }

    [Column("MATRUONGKHOA")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Matruongkhoa { get; set; }

    [InverseProperty("MabsNavigation")]
    public virtual ICollection<Bangnghiphep> Bangnghipheps { get; set; } = new List<Bangnghiphep>();

    [InverseProperty("MabsNavigation")]
    public virtual ICollection<Bangphancong> BangphancongMabsNavigations { get; set; } = new List<Bangphancong>();

    [InverseProperty("NguoithayNavigation")]
    public virtual ICollection<Bangphancong> BangphancongNguoithayNavigations { get; set; } = new List<Bangphancong>();

    [InverseProperty("MatruongkhoaNavigation")]
    public virtual ICollection<Bacsi> InverseMatruongkhoaNavigation { get; set; } = new List<Bacsi>();

    [ForeignKey("Madonvi")]
    [InverseProperty("Bacsis")]
    public virtual Donvi? MadonviNavigation { get; set; }

    [ForeignKey("Maquyen")]
    [InverseProperty("Bacsis")]
    public virtual Quyen? MaquyenNavigation { get; set; }

    [ForeignKey("Matruongkhoa")]
    [InverseProperty("InverseMatruongkhoaNavigation")]
    public virtual Bacsi? MatruongkhoaNavigation { get; set; }

    [InverseProperty("MabsNavigation")]
    public virtual ICollection<Phieuhenlichkham> Phieuhenlichkhams { get; set; } = new List<Phieuhenlichkham>();

    [InverseProperty("MabsNavigation")]
    public virtual ICollection<Phieukhambenh> Phieukhambenhs { get; set; } = new List<Phieukhambenh>();

    [InverseProperty("MabsNavigation")]
    public virtual ICollection<Taikhoan> Taikhoans { get; set; } = new List<Taikhoan>();
}
