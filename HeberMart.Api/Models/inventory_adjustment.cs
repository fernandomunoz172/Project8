using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("inventory_adjustment", Schema = "hebermart01")]
[Index("sku", Name = "idx_invadj_sku")]
public partial class inventory_adjustment
{
    [Key]
    public long adjustment_id { get; set; }

    public DateOnly adjust_date { get; set; }

    [StringLength(20)]
    public string sku { get; set; } = null!;

    public int adjustment_qty { get; set; }

    public string? comment { get; set; }

    [ForeignKey("sku")]
    [InverseProperty("inventory_adjustments")]
    public virtual item skuNavigation { get; set; } = null!;
}
