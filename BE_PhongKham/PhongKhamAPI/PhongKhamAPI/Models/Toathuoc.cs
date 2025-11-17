using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("TOATHUOC")]
[Index("Mapk", Name = "UQ__TOATHUOC__603F61CA1BBE3A10", IsUnique = true)]
public partial class Toathuoc
{
    [Key]
    [Column("MATT")]
    [StringLength(20)]
    [Unicode(false)]
    public string Matt { get; set; } = null!;

    [Column("MAPK")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mapk { get; set; }

    [Column("GHICHU")]
    [StringLength(50)]
    public string? Ghichu { get; set; }

    [Column("THANHTIENTT", TypeName = "money")]
    public decimal? Thanhtientt { get; set; }

    [Column("NGAYLAP", TypeName = "datetime")]
    public DateTime? Ngaylap { get; set; }

    [Column("TRANGTHAI")]
    [StringLength(50)]
    public string? Trangthai { get; set; }

    [InverseProperty("MattNavigation")]
    public virtual ICollection<Chitiettoathuoc> Chitiettoathuocs { get; set; } = new List<Chitiettoathuoc>();

    [InverseProperty("MattNavigation")]
    public virtual ICollection<Hoadon> Hoadons { get; set; } = new List<Hoadon>();

    [ForeignKey("Mapk")]
    [InverseProperty("Toathuoc")]
    public virtual Phieukhambenh? MapkNavigation { get; set; }
}
