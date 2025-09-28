using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("purchase_item", Schema = "hebermart01")]
[Index("purchase_id", Name = "idx_purchase_item_purchase")]
[Index("sku", Name = "idx_purchase_item_sku")]
public partial class purchase_item
{
    [Key]
    public int purchase_item_id { get; set; }

    [StringLength(20)]
    public string purchase_id { get; set; } = null!;

    [StringLength(20)]
    public string sku { get; set; } = null!;

    public int qty { get; set; }

    [Precision(12, 2)]
    public decimal price_each { get; set; }

    [ForeignKey("purchase_id")]
    [InverseProperty("purchase_items")]
    public virtual purchase purchase { get; set; } = null!;

    [ForeignKey("sku")]
    [InverseProperty("purchase_items")]
    public virtual item skuNavigation { get; set; } = null!;
}
