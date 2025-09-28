using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("vendor", Schema = "hebermart01")]
[Index("vendor_name", Name = "vendor_vendor_name_key", IsUnique = true)]
public partial class vendor
{
    [Key]
    public int vendor_id { get; set; }

    [StringLength(120)]
    public string vendor_name { get; set; } = null!;

    [InverseProperty("vendor")]
    public virtual ICollection<purchase> purchases { get; set; } = new List<purchase>();
}
