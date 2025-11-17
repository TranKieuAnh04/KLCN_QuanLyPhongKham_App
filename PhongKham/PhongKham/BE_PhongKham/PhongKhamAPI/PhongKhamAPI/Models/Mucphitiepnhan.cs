using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PhongKhamAPI.Models;

[Table("MUCPHITIEPNHAN")]
public partial class Mucphitiepnhan
{
    [Key]
    [Column("MAMUC")]
    [StringLength(10)]
    [Unicode(false)]
    public string Mamuc { get; set; } = null!;

    [Column("SOTIEN", TypeName = "money")]
    public decimal Sotien { get; set; }
}
