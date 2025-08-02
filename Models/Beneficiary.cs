using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace E_BANK.Models
{
    public class Beneficiary
    {[Key]
        public int BeneficiaryId { get; set; }
        public string Beneficiary_Name { get; set; }
        public int Beneficiary_AccountNo { get; set; }
        public string Beneficiary_Bank { get; set; }
        public string Beneficiary_Bank_Address { get; set; }
        public string Beneficiary_Bank_Branch { get; set; }
        public string Beneficiary_Sort_Code { get; set; }
        public string Beneficiary_Swift_Code { get; set; }
        public int Beneficiary_IBAN_No { get; set; }
        public int CustomerID { get; set; }

    }
}