using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace E_BANK.Models
{
    public class LoginDetails
    {
        [Key]
        public int Lid { get; set; }
        public Nullable<System.DateTime> LastLoginDate { get; set; }
        public int Uid { get; set; }
        public Nullable<int> TotalLogin { get; set; }
             public string LastLoginTime { get; set; }
    }
}