using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("item", Schema = "hebermart01")]
public partial class item
{
    [Key]
    [StringLength(20)]
    public string sku { get; set; } = null!;

    [StringLength(120)]
    public string item_name { get; set; } = null!;

    [StringLength(120)]
    public string? manufacturer { get; set; }

    public string? description { get; set; }

    [Precision(12, 2)]
    public decimal shelf_price { get; set; }

    public int? tax_category_id { get; set; }

    [InverseProperty("skuNavigation")]
    public virtual ICollection<inventory_adjustment> inventory_adjustments { get; set; } = new List<inventory_adjustment>();

    [InverseProperty("skuNavigation")]
    public virtual ICollection<purchase_item> purchase_items { get; set; } = new List<purchase_item>();

    [InverseProperty("skuNavigation")]
    public virtual ICollection<sold_item> sold_items { get; set; } = new List<sold_item>();

    [ForeignKey("tax_category_id")]
    [InverseProperty("items")]
    public virtual tax_category? tax_category { get; set; }
}
