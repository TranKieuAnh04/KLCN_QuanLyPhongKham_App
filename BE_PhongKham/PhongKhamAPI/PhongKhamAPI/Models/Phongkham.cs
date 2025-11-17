using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("PHONGKHAM")]
public partial class Phongkham
{
    [Key]
    [Column("MAPHONG")]
    [StringLength(20)]
    [Unicode(false)]
    public string Maphong { get; set; } = null!;

    [Column("TENPHONG")]
    [StringLength(50)]
    public string? Tenphong { get; set; }

    [InverseProperty("MaphongNavigation")]
    public virtual ICollection<Bangphancong> Bangphancongs { get; set; } = new List<Bangphancong>();

    [InverseProperty("MaphongNavigation")]
    public virtual ICollection<ChitietLichkham> ChitietLichkhams { get; set; } = new List<ChitietLichkham>();

    [InverseProperty("MaphongNavigation")]
    public virtual ICollection<CtDichvu> CtDichvus { get; set; } = new List<CtDichvu>();

    [InverseProperty("MaphongNavigation")]
    public virtual ICollection<DonviPhong> DonviPhongs { get; set; } = new List<DonviPhong>();
}
