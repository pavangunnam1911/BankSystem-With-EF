using BankSystemWithEF.Data;
using BankSystemWithEF.Models;
using BankSystemWithEF.Services;
using BankSystemWithEF.Utilities;
using BankSystemWithEF.Views;
using System.Xml.Linq;

namespace BankSystemWithEF.Controllers
{
    public class BankSystemController
    {
        private readonly BankWithEFContext _context;
        private readonly DisplayChoices choices = new DisplayChoices();
        private readonly ConstantStrings cs = new ConstantStrings();

        private readonly Choices c = new Choices();

        public BankSystemController(BankWithEFContext context)
        {
            _context = context;
        }

        public void Start()
        {
            string option;
            do
            {
                try
                {
                    choices.WelcomeBank();
                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            Bank b = c.BankInputCollect();
                            CreateNewBank(b);
                            break;
                        case "2":
                            ChooseBank();
                            break;
                        case "3":
                            ShowBanks();
                            break;
                        default:
                            cs.ValidChoice.Write();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

                cs.ContinueMainMenu.Write();
                option = Console.ReadLine().ToUpper();

            } while (option == "Y");
        }

        public void CreateNewBank(Bank newBank)
        {
            try
            {
                _context.Banks.Add(newBank);
                _context.SaveChanges();

                Console.WriteLine($"Bank Created: {newBank.BankName} ({newBank.BankId})");

                var users = new BankUsersController(newBank.BankId, _context);
                users.DisplayUserChoice();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ChooseBank()
        {
            try
            {
                string id = c.BankIdCollect();

                var bank = _context.Banks.FirstOrDefault(b => b.BankId == id);
                if (bank != null)
                {
                    Console.WriteLine($"Selected: {bank.BankName}");
                    var users = new BankUsersController(bank.BankId, _context);
                    users.DisplayUserChoice();
                }
                else
                {
                    cs.BanknotFound.Write();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void ShowBanks()
        {
            try
            {
                var banks = _context.Banks.ToList();
                if (banks.Any())
                {
                    cs.BanksAvailable.Write();
                    foreach (var b in banks)
                        Console.WriteLine($"{b.BankId} - {b.BankName} ({b.BankCountry})");
                }
                else
                {
                    cs.NoBankData.Write();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}