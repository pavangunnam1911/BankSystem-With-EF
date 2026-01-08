using BankSystemWithEF.Data;
using BankSystemWithEF.Services;
using BankSystemWithEF.Utilities;
using BankSystemWithEF.Views;

namespace BankSystemWithEF.Controllers
{
    public class BankUsersController
    {
        private readonly BankService _bankService;
        private readonly string _bankId;

        private readonly DisplayChoices _choices = new DisplayChoices();

        private readonly ConstantStrings _cs = new ConstantStrings();

        public Actions actions = new Actions();

        public Choices c = new Choices();

        public BankUsersController(string bankId, BankWithEFContext context)
        {
            _bankId = bankId;

            var bank = context.Banks.FirstOrDefault(b => b.BankId == bankId);
            if (bank == null)
                throw new Exception("Bank not found!");

            _bankService = new BankService(bank, context);
        }

        public void DisplayUserChoice()
        {
            string option;
            do
            {
                try
                {
                    _choices.WelcomeChoice();
                    string choice = c.ChoicecheckCollect();

                    switch (choice)
                    {
                        case "1":
                            StaffMenu();
                            break;
                        case "2":
                            HolderLogin();
                            break;
                        default:
                            _cs.ValidChoice.Write();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                _cs.ReturnUserMenu.Write();
                option = Console.ReadLine().ToUpper();

            } while (option == "Y");
        }

        private void StaffMenu()
        {
            _choices.loginChoice();
            string choice = c.ChoiceCollect();

            switch (choice)
            {
                case "1":
                    CreateStaff();
                    break;
                case "2":
                    StaffLogin();
                    break;
                default:
                    _cs.ValidChoice.Write();
                    break;
            }
        }


        private void CreateStaff()
        {
            string username =c.UsernameChoiceCollect();

            string password = c.PasswordChoiceCollect();
            _bankService.CreateStaff(_bankId, username, password);
            actions.StaffActions(username);
        }

        private void StaffLogin()
        {
            string username = c.UsernameChoiceCollect();

            string password = c.PasswordChoiceCollect();

            if (_bankService.ValidateStaff(username, password))
                actions.StaffActions(username);
            else
                _cs.InvalidCredentials.Write();
        }

        private void HolderLogin()
        {
            string username = c.UsernameChoiceCollect();

            string password = c.PasswordChoiceCollect();

            if (_bankService.ValidateAccountHolder(username, password))
                actions.HolderActions(username);
            else
                _cs.InvalidCredentials.Write();
        }

        

        public void CreateHolder()
        {
            string username = c.UsernameChoiceCollect();

            string password = c.PasswordChoiceCollect();

            _bankService.CreateAccountHolder(_bankId, username, password);
        }

        public void AddCurrency()
        {
            string code = c.CurrencyCodeChoiceCollect();

            decimal rate = c.CurrencyRateChoiceCollect();

            _bankService.AddCurrency(code, rate);
        }


        public void Deposit(string user)
        {
            string currency = c.CurrencyCodeChoiceCollect();

            
            decimal amount = c.CurrencyRateChoiceCollect();

            _bankService.Deposit(user, currency, amount);
        }

        public void Withdraw(string user)
        {
            decimal amount = c.CurrencyRateChoiceCollect(); ;

            _bankService.Withdraw(user, amount);
        }

        public void Transfer(string user)
        {
            string receiver =c.UsernameChoiceCollect();

            decimal amount = c.CurrencyRateChoiceCollect();

            _bankService.Transfer(user, receiver, amount);
        }
    }
}