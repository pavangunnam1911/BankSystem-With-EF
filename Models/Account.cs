using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystemWithEF.Models
{
    public class Account
    {
        public string AccountId { get; init; }
        public string Username { get; set; }
        public string Password { get; set; }
        public decimal Balance { get; set; }

        [ForeignKey("BankId")]
        public string BankID { get; set; }
    }
}
