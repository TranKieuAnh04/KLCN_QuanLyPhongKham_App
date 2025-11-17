using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("MUCBHYT")]
public partial class Mucbhyt
{
    [Key]
    [Column("MAMUC")]
    [StringLength(10)]
    [Unicode(false)]
    public string Mamuc { get; set; } = null!;

    [Column("TENMUC")]
    [StringLength(100)]
    public string? Tenmuc { get; set; }

    [Column("TILECHIETKHAU", TypeName = "decimal(5, 2)")]
    public decimal? Tilechietkhau { get; set; }

    [Column("GHICHU")]
    [StringLength(200)]
    public string? Ghichu { get; set; }
}
