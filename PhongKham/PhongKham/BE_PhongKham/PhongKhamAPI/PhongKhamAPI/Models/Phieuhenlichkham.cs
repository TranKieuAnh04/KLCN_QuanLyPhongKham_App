using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("PHIEUHENLICHKHAM")]
public partial class Phieuhenlichkham
{
    [Key]
    [Column("MADK")]
    [StringLength(20)]
    [Unicode(false)]
    public string Madk { get; set; } = null!;

    [Column("MABN")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabn { get; set; }

    [Column("MABS")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Mabs { get; set; }

    [Column("MADONVI")]
    [StringLength(20)]
    [Unicode(false)]
    public string? Madonvi { get; set; }

    [Column("TRIEUCHUNG")]
    [StringLength(255)]
    public string? Trieuchung { get; set; }

    [Column("NGAYGIOKHAM", TypeName = "datetime")]
    public DateTime? Ngaygiokham { get; set; }

    [Column("NGAYGIODK")]
    public DateTime? Ngaygiodk { get; set; }

    [Column("TRANGTHAI")]
    [StringLength(50)]
    public string? Trangthai { get; set; }

    [ForeignKey("Mabn")]
    [InverseProperty("Phieuhenlichkhams")]
    public virtual Benhnhan? MabnNavigation { get; set; }

    [ForeignKey("Mabs")]
    [InverseProperty("Phieuhenlichkhams")]
    public virtual Bacsi? MabsNavigation { get; set; }

    [ForeignKey("Madonvi")]
    [InverseProperty("Phieuhenlichkhams")]
    public virtual Donvi? MadonviNavigation { get; set; }
}
