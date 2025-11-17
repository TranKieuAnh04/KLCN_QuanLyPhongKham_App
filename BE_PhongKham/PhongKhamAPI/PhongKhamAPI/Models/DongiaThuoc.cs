using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[PrimaryKey("Mathuoc", "Ngcapnhat")]
[Table("DONGIA_THUOC")]
public partial class DongiaThuoc
{
    [Key]
    [Column("MATHUOC")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mathuoc { get; set; } = null!;

    [Key]
    [Column("NGCAPNHAT")]
    public DateOnly Ngcapnhat { get; set; }

    [Column("DONGIATHUOC", TypeName = "money")]
    public decimal? Dongiathuoc { get; set; }

    [ForeignKey("Mathuoc")]
    [InverseProperty("DongiaThuocs")]
    public virtual Danhmucthuoc MathuocNavigation { get; set; } = null!;
}
