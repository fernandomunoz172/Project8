using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("cash_register", Schema = "hebermart01")]
public partial class cash_register
{
    [Key]
    [StringLength(20)]
    public string cashreg_id { get; set; } = null!;

    [InverseProperty("cashreg")]
    public virtual ICollection<sale> sales { get; set; } = new List<sale>();
}
