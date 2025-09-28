using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("sold_item", Schema = "hebermart01")]
[Index("sale_id", Name = "idx_sold_item_sale")]
[Index("sku", Name = "idx_sold_item_sku")]
public partial class sold_item
{
    [Key]
    public long sold_item_id { get; set; }

    public long sale_id { get; set; }

    [StringLength(20)]
    public string sku { get; set; } = null!;

    public int qty { get; set; }

    [Precision(12, 2)]
    public decimal price_each { get; set; }

    [Precision(12, 4)]
    public decimal sales_tax { get; set; }

    [ForeignKey("sale_id")]
    [InverseProperty("sold_items")]
    public virtual sale sale { get; set; } = null!;

    [ForeignKey("sku")]
    [InverseProperty("sold_items")]
    public virtual item skuNavigation { get; set; } = null!;
}
