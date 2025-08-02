using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace E_BANK.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionID { get; set; }
        public DateTime Transaction_Date { get; set; }
        public decimal Transaction_Amount { get; set; }
        public string Transaction_Type { get; set; }
        public string Transaction_Remarks { get; set; }
        public int Transaction_To_AccNo { get; set; }
        public string Transaction_To_Name { get; set; }
        public string Transaction_To_Bank { get; set; }
        public string Transaction_To_Branch { get; set; }
        public string Transaction_To_Bank_Address { get; set; }
        public string Transaction_To_Sort_Code { get; set; }
        public string Transaction_To_Swift_Code { get; set; }
        public string Transaction_To_IBAN_No { get; set; }
        public int CustomerID { get; set; }
        public int AccountNo { get; set; }

    }
}