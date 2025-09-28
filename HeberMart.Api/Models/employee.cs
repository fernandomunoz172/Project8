using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace HeberMart.Api.Models;

[Table("employee", Schema = "hebermart01")]
public partial class employee
{
    [Key]
    public int employee_id { get; set; }

    [StringLength(120)]
    public string full_name { get; set; } = null!;

    [InverseProperty("employee")]
    public virtual ICollection<sale> sales { get; set; } = new List<sale>();
}
