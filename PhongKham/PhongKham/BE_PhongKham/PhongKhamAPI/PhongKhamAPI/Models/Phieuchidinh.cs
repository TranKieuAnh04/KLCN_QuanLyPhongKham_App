using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("PHIEUCHIDINH")]
[Index("Mapk", Name = "UQ__PHIEUCHI__603F61CAE9638464", IsUnique = true)]
public partial class Phieuchidinh
{
    [Key]
    [Column("MAPCD")]
    [StringLength(20)]
    [Unicode(false)]
    public string Mapcd { get; set; } = null!;

    [Column("MAPK")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mapk { get; set; }

    [Column("THANHTIENCD", TypeName = "money")]
    public decimal? Thanhtiencd { get; set; }

    [Column("NGAYLAP", TypeName = "datetime")]
    public DateTime? Ngaylap { get; set; }

    [Column("TRANGTHAI")]
    [StringLength(50)]
    public string? Trangthai { get; set; }

    [InverseProperty("MapcdNavigation")]
    public virtual ICollection<Chitietcd> Chitietcds { get; set; } = new List<Chitietcd>();

    [InverseProperty("MapcdNavigation")]
    public virtual ICollection<Hoadon> Hoadons { get; set; } = new List<Hoadon>();

    [ForeignKey("Mapk")]
    [InverseProperty("Phieuchidinh")]
    public virtual Phieukhambenh? MapkNavigation { get; set; }
}
