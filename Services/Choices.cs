using BankSystemWithEF.Controllers;
using BankSystemWithEF.Models;
using BankSystemWithEF.Utilities;
using BankSystemWithEF.Views;

namespace BankSystemWithEF.Services
{
    public class Choices
    {
        

        private readonly ConstantStrings _cs = new ConstantStrings();

        private readonly DisplayChoices _choices = new DisplayChoices();

        private readonly BankService _bankService;

        public Actions c = new Actions();

        public BankUsersController userController;

        public Choices(ConstantStrings cs, DisplayChoices choices, BankService bankService, Actions c, BankUsersController userController)
        {
            _cs = cs;
            _choices = choices;
            _bankService = bankService;
            this.c = c;
            this.userController = userController;
        }

        public void StaffActions(string username)
        {
            string option;
            do
            {
                _choices.staffChoice();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        string userName = c.UsernameChoiceCollect();

                        string password = c.PasswordChoiceCollect();

                        userController.CreateHolder(userName, password);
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
                        string code = c.CurrencyCodeChoiceCollect();

                        decimal rate = c.CurrencyRateChoiceCollect();
                        userController.AddCurrency(code, rate);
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

        public void HolderActions(string username)
        {
            string option;
            do
            {
                _choices.holderChoice();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        string currency = c.CurrencyCodeChoiceCollect();
                        decimal amount = c.CurrencyRateChoiceCollect();
                        userController.Deposit(username, currency, amount);
                        break;
                    case "2":
                        decimal Withdrawamount = c.CurrencyRateChoiceCollect(); ;
                        userController.Withdraw(username, Withdrawamount);
                        break;
                    case "3":
                        string receiver = c.UsernameChoiceCollect();
                        decimal Transferamount = c.CurrencyRateChoiceCollect();
                        userController.Transfer(username, receiver, Transferamount);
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
                            string userName = c.UsernameChoiceCollect();

                            string password = c.PasswordChoiceCollect();
                            userController.HolderLogin(userName, password);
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
            string choice = c.ChoicecheckCollect();

            switch (choice)
            {
                case "1":
                    string userName = c.UsernameChoiceCollect();
                    string password = c.PasswordChoiceCollect();
                    userController.CreateStaff(userName, password);
                    break;
                case "2":
                    string StaffuserName = c.UsernameChoiceCollect();
                    string Staffpassword = c.PasswordChoiceCollect();
                    userController.StaffLogin(StaffuserName, Staffpassword);
                    break;
                default:
                    _cs.ValidChoice.Write();
                    break;
            }
        }
    }

}

