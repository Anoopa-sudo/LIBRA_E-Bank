using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace E_BANK.Models
{
    public class Account
    {[Key]
        public int AccountId { get; set; }
        public long AccountNo { get; set; }
        public int AccountTypeId { get; set; }
        public decimal AccountCurrent_Balance { get; set; }
        public string Branch { get; set; }
        public string Account_Open_Date { get; set; }
        public string AccountStatus { get; set; }
        public int No_Of_Loans { get; set; }
        public int UserID { get; set; }
        public DateTime Account_Close_Date { get; set; }
        public string Sort_Code { get; set; }

    }
}