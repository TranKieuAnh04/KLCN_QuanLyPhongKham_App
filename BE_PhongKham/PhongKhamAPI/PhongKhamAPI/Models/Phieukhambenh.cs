using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("PHIEUKHAMBENH")]
public partial class Phieukhambenh
{
    [Key]
    [Column("MAPK")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mapk { get; set; } = null!;

    [Column("MABN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabn { get; set; }

    [Column("MABS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabs { get; set; }

    [Column("CHANDOAN")]
    [StringLength(50)]
    public string? Chandoan { get; set; }

    [Column("KETLUAN")]
    [StringLength(50)]
    public string? Ketluan { get; set; }

    [Column("NGAYKHAM", TypeName = "datetime")]
    public DateTime? Ngaykham { get; set; }

    [ForeignKey("Mabn")]
    [InverseProperty("Phieukhambenhs")]
    public virtual Benhnhan? MabnNavigation { get; set; }

    [ForeignKey("Mabs")]
    [InverseProperty("Phieukhambenhs")]
    public virtual Bacsi? MabsNavigation { get; set; }

    [InverseProperty("MapkNavigation")]
    public virtual Phieuchidinh? Phieuchidinh { get; set; }

    [InverseProperty("MapkNavigation")]
    public virtual Toathuoc? Toathuoc { get; set; }
}
