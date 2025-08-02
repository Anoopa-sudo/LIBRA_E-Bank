using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace E_BANK.Models
{
    public class AccountType
    {
        [Key]
        public int AccountTypeId { get; set; }
        public string AccountTypeName { get; set; }
    }
}