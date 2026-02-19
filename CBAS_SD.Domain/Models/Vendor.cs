using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CBAS_SD.Domain.Models;

namespace CBAS_SD.Domain.Models
{
    public class Vendor
    {
        [Key]
        public int Guid { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Expense>? Expenses { get; set; }
    }
}
