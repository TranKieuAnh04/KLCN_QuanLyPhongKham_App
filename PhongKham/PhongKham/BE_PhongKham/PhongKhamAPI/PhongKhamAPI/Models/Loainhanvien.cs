using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("LOAINHANVIEN")]
public partial class Loainhanvien
{
    [Key]
    [Column("MALOAINV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maloainv { get; set; } = null!;

    [Column("TENLOAINV")]
    [StringLength(50)]
    public string? Tenloainv { get; set; }

    [InverseProperty("MaloainvNavigation")]
    public virtual ICollection<Nhanvien> Nhanviens { get; set; } = new List<Nhanvien>();
}
