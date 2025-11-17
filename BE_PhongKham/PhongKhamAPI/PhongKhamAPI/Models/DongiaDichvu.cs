using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[PrimaryKey("Madv", "Ngcapnhat")]
[Table("DONGIA_DICHVU")]
public partial class DongiaDichvu
{
    [Key]
    [Column("MADV")]
    [StringLength(20)]
    [Unicode(false)]
    public string Madv { get; set; } = null!;

    [Key]
    [Column("NGCAPNHAT")]
    public DateOnly Ngcapnhat { get; set; }

    [Column("DONGIADV", TypeName = "money")]
    public decimal? Dongiadv { get; set; }

    [ForeignKey("Madv")]
    [InverseProperty("DongiaDichvus")]
    public virtual Danhmucdichvu MadvNavigation { get; set; } = null!;
}
