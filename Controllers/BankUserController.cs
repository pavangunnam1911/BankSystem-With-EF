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
                    string choice = Console.ReadLine();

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
            string choice = Console.ReadLine();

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
            _cs.EnterUsername.Write();
            string username = InputCheck.ReadString("");

            _cs.EnterPassword.Write();
            string password = InputCheck.ValidatePassword("");

            _bankService.CreateStaff(username, password);
            StaffActions(username);
        }

        private void StaffLogin()
        {
            _cs.EnterUsername.Write();
            string username = InputCheck.ReadString("");

            _cs.EnterPassword.Write();
            string password = InputCheck.ReadString("");

            if (_bankService.ValidateStaff(username, password))
                StaffActions(username);
            else
                _cs.InvalidCredentials.Write();
        }

        private void HolderLogin()
        {
            _cs.EnterUsername.Write();
            string username = InputCheck.ReadString("");

            _cs.EnterPassword.Write();
            string password = InputCheck.ReadString("");

            if (_bankService.ValidateAccountHolder(username, password))
                HolderActions(username);
            else
                _cs.InvalidCredentials.Write();
        }

        private void StaffActions(string username)
        {
            string option;
            do
            {
                _choices.staffChoice();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateHolder();
                        break;
                    case "2":
                        _cs.UsernameUpdate.Write();
                        _bankService.UpdateAccount(Console.ReadLine());
                        break;
                    case "3":
                        _cs.UsernameDelete.Write();
                        _bankService.DeleteAccount(Console.ReadLine());
                        break;
                    case "4":
                        AddCurrency();
                        break;
                    case "5":
                        _bankService.ViewAllTransactions();
                        break;
                    case "6":
                        _cs.EnterTransactionID.Write();
                        _bankService.RevertTransaction(Console.ReadLine());
                        break;
                    case "7":
                        _bankService.UpdateServiceCharge();
                        break;
                    default:
                        _cs.ValidChoice.Write();
                        break;
                }

                _cs.ContinueMainMenu.Write();
                option = Console.ReadLine().ToUpper();

            } while (option == "Y");
        }

        private void CreateHolder()
        {
            _cs.EnterUsername.Write();
            string username = InputCheck.ReadString("");

            _cs.EnterPassword.Write();
            string password = InputCheck.ValidatePassword("");

            _bankService.CreateAccountHolder(_bankId, username, password);
        }

        private void AddCurrency()
        {
            _cs.EnterCurrencyCode.Write();
            string code = Console.ReadLine();

            _cs.EnterAmount.Write();
            decimal rate = InputCheck.ReadDecimal("");

            _bankService.AddCurrency(code, rate);
        }

        private void HolderActions(string username)
        {
            string option;
            do
            {
                _choices.holderChoice();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Deposit(username);
                        break;
                    case "2":
                        Withdraw(username);
                        break;
                    case "3":
                        Transfer(username);
                        break;
                    case "4":
                        _bankService.ViewUserTransactions(username);
                        break;
                    case "5":
                        _bankService.ViewBalance(username);
                        break;
                    default:
                        _cs.ValidChoice.Write();
                        break;
                }

                _cs.ContinueMainMenu.Write();
                option = Console.ReadLine().ToUpper();

            } while (option == "Y");
        }

        private void Deposit(string user)
        {
            _cs.EnterCurrencyCode.Write();
            string currency = Console.ReadLine();

            _cs.EnterAmount.Write();
            decimal amount = InputCheck.ReadDecimal("");

            _bankService.Deposit(user, currency, amount);
        }

        private void Withdraw(string user)
        {
            _cs.EnterAmount.Write();
            decimal amount = InputCheck.ReadDecimal("");

            _bankService.Withdraw(user, amount);
        }

        private void Transfer(string user)
        {
            _cs.EnterReceiverUsername.Write();
            string receiver = Console.ReadLine();

            _cs.EnterAmount.Write();
            decimal amount = InputCheck.ReadDecimal("");

            _bankService.Transfer(user, receiver, amount);
        }
    }
}
