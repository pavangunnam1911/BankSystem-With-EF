namespace BankSystemWithEF.Models
{
    public class Bank
    {
        public string BankId { get; init; }
        public string BankName { get; set; }
        public string BankCountry { get; set; }
        public string BankAddress { get; set; }
        public decimal OtherBankRTGS { get; set; }
        public decimal OtherBankIMPS { get; set; }
        public decimal SameBankRTGS { get; set; }
        public decimal SameBankIMPS { get; set; }
        public ICollection<Account> Accounts { get; set; } = null!;
        public ICollection<Staff> Staffs { get; set; } = null!;
        public ICollection<Currency> Currencies { get; set; } = null!;

        public Bank(string bankName, string bankCountry, string bankAddress, string RTGSOther, string IMPSOther)
        {
            BankName = bankName;
            BankCountry = bankCountry;
            BankAddress = bankAddress;
            OtherBankRTGS = decimal.Parse(RTGSOther);
            OtherBankIMPS = decimal.Parse(IMPSOther);
            SameBankIMPS = 0;
            SameBankRTGS = 5;
        }

        public Bank() 
        {

        }
    }
}