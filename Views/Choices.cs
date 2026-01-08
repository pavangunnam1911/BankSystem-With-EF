using BankSystemWithEF.Models;
using BankSystemWithEF.Utilities;

namespace BankSystemWithEF.Views
{
    public class Choices
    {

        public ConstantStrings _cs = new ConstantStrings();

        public DisplayChoices _choices = new DisplayChoices();

        public Bank BankInputCollect()
        {

            _cs.EnterBankName.Write();
            string name = InputCheck.ValidateBankName();

            _cs.EnterBankCountry.Write();
            string country = InputCheck.ValidateCountry();

            _cs.EnterBankAddress.Write();
            string address = InputCheck.ReadString();

            _cs.EnterRTGSother.Write();
            string RTGSother = InputCheck.ReadRTGSandIMPS();

            _cs.EnterIMPSother.Write();
            string IMPSother = InputCheck.ReadRTGSandIMPS();

            Bank newBank = new Bank(name, country, address, RTGSother, IMPSother)
            {
                BankId = name.Substring(0, 3).ToUpper() + DateTime.Now.ToString("ddMMyyyy")
            };

            return newBank;
        }

        public string BankIdCollect()
        {
            _cs.EnterBankId.Write();
            string id = InputCheck.ReadString("");
            return id;
        }

        public string WelcomeChoiceCollect()
        {
            string choice = Console.ReadLine();
            return choice;
        }

        public string ChoicecheckCollect()
        {
            string choice = Console.ReadLine();
            return choice;
            _choices.loginChoice();
        }

        public string ChoiceCollect()
        {
            string choice = Console.ReadLine();
            return choice;
        }

        public string BankChooseChoiceCollect()
        {
            _choices.loginChoice();
            string choice = Console.ReadLine();
            return choice;
        }

        public string UsernameChoiceCollect()
        {
            _cs.EnterUsername.Write();
            string username = Console.ReadLine();
            return username;

        }
        public string PasswordChoiceCollect()
        {
            _cs.EnterPassword.Write();
            string password = InputCheck.ValidatePassword("");
            return password;

        }

        public string CurrencyCodeChoiceCollect()
        {
            _cs.EnterCurrencyCode.Write();
            string code = Console.ReadLine();
            return code;

        }

        public decimal CurrencyRateChoiceCollect()
        {
            _cs.EnterAmount.Write();
            decimal rate = InputCheck.ReadDecimal("");

            return rate;
        }


    }
}
