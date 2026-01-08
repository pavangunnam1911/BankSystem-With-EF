using BankSystemWithEF.Controllers;
using BankSystemWithEF.Views;
using BankSystemWithEF.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankSystemWithEF.Services
{
    public class Actions
    {

        private readonly ConstantStrings _cs = new ConstantStrings();

        private readonly DisplayChoices _choices = new DisplayChoices();

        private readonly BankService _bankService;

        public BankUsersController userController;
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
                        userController.CreateHolder();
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
                        userController.AddCurrency();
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
                        userController.Deposit(username);
                        break;
                    case "2":
                        userController.Withdraw(username);
                        break;
                    case "3":
                        userController.Transfer(username);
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
    }
}
