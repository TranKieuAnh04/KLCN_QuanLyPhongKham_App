using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("DONVI")]
public partial class Donvi
{
    [Key]
    [Column("MADONVI")]
    [StringLength(20)]
    [Unicode(false)]
    public string Madonvi { get; set; } = null!;

    [Column("TENDONVI")]
    [StringLength(50)]
    public string? Tendonvi { get; set; }

    [InverseProperty("MadonviNavigation")]
    public virtual ICollection<Bacsi> Bacsis { get; set; } = new List<Bacsi>();

    [InverseProperty("MadonviNavigation")]
    public virtual ICollection<DonviPhong> DonviPhongs { get; set; } = new List<DonviPhong>();

    [InverseProperty("MadonviNavigation")]
    public virtual ICollection<Nhanvien> Nhanviens { get; set; } = new List<Nhanvien>();

    [InverseProperty("MadonviNavigation")]
    public virtual ICollection<Phieuhenlichkham> Phieuhenlichkhams { get; set; } = new List<Phieuhenlichkham>();
}
