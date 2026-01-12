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

        private readonly ConstantStrings _cs = new ConstantStrings();

        public Choices actions;

        public Actions c = new Actions();

        public BankUsersController(string bankId, BankWithEFContext context)
        {
            _bankId = bankId;

            var bank = context.Banks.FirstOrDefault(b => b.BankId == bankId);
            if (bank == null)
                throw new Exception("Bank not found!");

            _bankService = new BankService(bank, context);
        }

        public void CreateStaff(string userName,string password)
        {
            _bankService.CreateStaff(_bankId, userName, password);
            actions.StaffActions(userName);
        }

        public void StaffLogin(string userName,string  password)
        {

            if (_bankService.ValidateStaff(userName, password))
            {
                actions.StaffActions(userName);
            }
            else
            {
                _cs.InvalidCredentials.Write();
            }
        }

        public void HolderLogin(string userName, string password)
        {
            if (_bankService.ValidateAccountHolder(userName, password))
                actions.HolderActions(userName);
            else
                _cs.InvalidCredentials.Write();
        }

        public void CreateHolder(string userName, string password)
        {
            _bankService.CreateAccountHolder(_bankId, userName, password);
        }

        public void AddCurrency(string code, decimal rate)
        {
            _bankService.AddCurrency(code, rate);
        }

        public void Deposit(string user, string currency, decimal amount)
        {
            _bankService.Deposit(user, currency, amount);
        }

        public void Withdraw(string user, decimal Withdrawamount)
        {
            _bankService.Withdraw(user, Withdrawamount);
        }

        public void Transfer(string user,string receiver,decimal amount)
        { 
            _bankService.Transfer(user, receiver, amount);
        }
    }
}