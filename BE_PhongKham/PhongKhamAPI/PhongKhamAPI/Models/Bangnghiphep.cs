using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("BANGNGHIPHEP")]
public partial class Bangnghiphep
{
    [Key]
    [Column("MANGHIPHEP")]
    [StringLength(20)]
    [Unicode(false)]
    public string Manghiphep { get; set; } = null!;

    [Column("MABS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabs { get; set; }

    [Column("MANV")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Manv { get; set; }

    [Column("NGAYBATDAU")]
    public DateOnly? Ngaybatdau { get; set; }

    [Column("NGAYKETTHUC")]
    public DateOnly? Ngayketthuc { get; set; }

    [Column("LYDO")]
    [StringLength(255)]
    public string? Lydo { get; set; }

    [Column("TRANGTHAI")]
    [StringLength(50)]
    public string? Trangthai { get; set; }

    [ForeignKey("Mabs")]
    [InverseProperty("Bangnghipheps")]
    public virtual Bacsi? MabsNavigation { get; set; }
}
