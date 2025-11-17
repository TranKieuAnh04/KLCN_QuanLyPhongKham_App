using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("CT_DICHVU")]
public partial class CtDichvu
{
    [Key]
    [Column("MACTDV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mactdv { get; set; } = null!;

    [Column("MADV")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Madv { get; set; }

    [Column("TEN_CTDV")]
    public string? TenCtdv { get; set; }

    [Column("MAPHONG")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Maphong { get; set; }

    [InverseProperty("MactdvNavigation")]
    public virtual ICollection<Chitietcd> Chitietcds { get; set; } = new List<Chitietcd>();

    [ForeignKey("Madv")]
    [InverseProperty("CtDichvus")]
    public virtual Danhmucdichvu? MadvNavigation { get; set; }

    [ForeignKey("Maphong")]
    [InverseProperty("CtDichvus")]
    public virtual Phongkham? MaphongNavigation { get; set; }
}
