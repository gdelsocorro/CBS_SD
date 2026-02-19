using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace CBAS_SD.Domain.Enums
{
    public enum FundTypes
    {
        Offering,
        
        Tithe,
        
        Donation,
        
        [Display(Name = "Other Income")]
        OtherIncome
    }
}
