using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystemWithEF.Models
{
    public class Currency
    {
        public string CurrencyId { get; set; }

        public string CurrencyName { get; set; }

        public string CurrencyExchangeValue { get; set; }
    }
}
