using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using CBAS_SD.Domain.Enums;

namespace CBAS_SD.Domain.Models
{
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public string PasswordHash { get; set; } = string.Empty;

        public Areas Area { get; set; }

        public virtual ICollection<Fund>? Contributions { get; set; }
    }
}
