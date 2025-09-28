using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("sale", Schema = "hebermart01")]
public partial class sale
{
    [Key]
    public long sale_id { get; set; }

    public DateOnly sale_date { get; set; }

    [StringLength(20)]
    public string cashreg_id { get; set; } = null!;

    public int? employee_id { get; set; }

    [ForeignKey("cashreg_id")]
    [InverseProperty("sales")]
    public virtual cash_register cashreg { get; set; } = null!;

    [ForeignKey("employee_id")]
    [InverseProperty("sales")]
    public virtual employee? employee { get; set; }

    [InverseProperty("sale")]
    public virtual ICollection<sold_item> sold_items { get; set; } = new List<sold_item>();
}
