using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystemWithEF.Models
{
    public class Staff
    {
        
        public string StaffId { get; set; }

        public string StaffUsername { get; set; }

        public string StaffPassword { get; set; }

        [ForeignKey("BankId")]
        public string BankID { get; set; }
    }
}
