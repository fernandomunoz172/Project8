using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("tax_category", Schema = "hebermart01")]
[Index("name", Name = "tax_category_name_key", IsUnique = true)]
public partial class tax_category
{
    [Key]
    public int tax_category_id { get; set; }

    [StringLength(50)]
    public string name { get; set; } = null!;

    [Precision(6, 4)]
    public decimal tax_rate { get; set; }

    [InverseProperty("tax_category")]
    public virtual ICollection<item> items { get; set; } = new List<item>();
}
