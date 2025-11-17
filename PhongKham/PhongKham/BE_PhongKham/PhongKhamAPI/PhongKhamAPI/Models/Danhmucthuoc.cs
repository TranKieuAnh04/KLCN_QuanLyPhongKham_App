using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("DANHMUCTHUOC")]
public partial class Danhmucthuoc
{
    [Key]
    [Column("MATHUOC")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mathuoc { get; set; } = null!;

    [Column("TENTHUOC")]
    [StringLength(50)]
    public string? Tenthuoc { get; set; }

    [Column("HSD")]
    [StringLength(50)]
    public string? Hsd { get; set; }

    [Column("SOLUONGTON")]
    public int? Soluongton { get; set; }

    [Column("DONVITINH")]
    [StringLength(20)]
    public string? Donvitinh { get; set; }

    [InverseProperty("MathuocNavigation")]
    public virtual ICollection<Chitiettoathuoc> Chitiettoathuocs { get; set; } = new List<Chitiettoathuoc>();

    [InverseProperty("MathuocNavigation")]
    public virtual ICollection<DongiaThuoc> DongiaThuocs { get; set; } = new List<DongiaThuoc>();
}
