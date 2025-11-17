using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("DANHMUCDICHVU")]
public partial class Danhmucdichvu
{
    [Key]
    [Column("MADV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Madv { get; set; } = null!;

    [Column("TENDV")]
    [StringLength(50)]
    public string? Tendv { get; set; }

    [InverseProperty("MadvNavigation")]
    public virtual ICollection<Chitietcd> Chitietcds { get; set; } = new List<Chitietcd>();

    [InverseProperty("MadvNavigation")]
    public virtual ICollection<CtDichvu> CtDichvus { get; set; } = new List<CtDichvu>();

    [InverseProperty("MadvNavigation")]
    public virtual ICollection<DongiaDichvu> DongiaDichvus { get; set; } = new List<DongiaDichvu>();
}
