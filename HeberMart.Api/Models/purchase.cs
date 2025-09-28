using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("purchase", Schema = "hebermart01")]
public partial class purchase
{
    [Key]
    [StringLength(20)]
    public string purchase_id { get; set; } = null!;

    public int vendor_id { get; set; }

    public DateOnly purchase_date { get; set; }

    [Precision(12, 2)]
    public decimal delivery_charge { get; set; }

    [InverseProperty("purchase")]
    public virtual ICollection<purchase_item> purchase_items { get; set; } = new List<purchase_item>();

    [ForeignKey("vendor_id")]
    [InverseProperty("purchases")]
    public virtual vendor vendor { get; set; } = null!;
}
