using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("QUYEN")]
[Index("Motaquyen", Name = "UQ__QUYEN__EED9D16F7C514155", IsUnique = true)]
public partial class Quyen
{
    [Key]
    [Column("MAQUYEN")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maquyen { get; set; } = null!;

    [Column("MOTAQUYEN")]
    [StringLength(50)]
    public string? Motaquyen { get; set; }

    [InverseProperty("MaquyenNavigation")]
    public virtual ICollection<Bacsi> Bacsis { get; set; } = new List<Bacsi>();

    [InverseProperty("MaquyenNavigation")]
    public virtual ICollection<Nhanvien> Nhanviens { get; set; } = new List<Nhanvien>();

    [InverseProperty("MaquyenNavigation")]
    public virtual ICollection<Taikhoan> Taikhoans { get; set; } = new List<Taikhoan>();
}
