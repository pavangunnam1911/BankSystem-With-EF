using BankSystemWithEF.Data;
using BankSystemWithEF.Migrations;
using BankSystemWithEF.Models;
using BankSystemWithEF.Utilities;
using BankSystemWithEF.Views;


    namespace BankSystemWithEF.Services
    {
        public class BankService
        {
            private readonly Bank bank;

            BankWithEFContext context = new BankWithEFContext();

            ConstantStrings cs = new ConstantStrings();
            DisplayChoices choices = new DisplayChoices();

            decimal SameBankRTGS;
            decimal SameBankIMPS;
            decimal OtherBankRTGS;
            decimal OtherBankIMPS;

            public BankService(Bank bank, BankWithEFContext context)
            {
                this.bank = bank;
                this.context = context;

                SameBankRTGS = bank.SameBankRTGS;
                SameBankIMPS = bank.SameBankIMPS;
                OtherBankRTGS = bank.OtherBankRTGS;
                OtherBankIMPS = bank.OtherBankIMPS;
            }
            public void CreateStaff(string username, string password)
            {
                try
                {
                    if (context.Staffs.Any(s => s.StaffUsername == username))
                    {
                        cs.Staffexist.Write();
                        return;
                    }

                    context.Staffs.Add(new Staff
                    {
                        StaffId = username.Substring(0, 3).ToUpper() + DateTime.Now.ToString("ddMMyyyy"),
                        StaffUsername = username,
                        StaffPassword = password
                    });

                    context.SaveChanges();
                    cs.StaffSuccess.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public bool ValidateStaff(string username, string password)
            {
                try
                {
                    return context.Staffs.Any(s =>
                        s.StaffUsername == username &&
                        s.StaffPassword == password);
                }
                catch
                {
                    return false;
                }
            }

            public void CreateAccountHolder(string bankId, string username, string password)
            {
                try
                {
                    username = username.ToLower();

                    if (context.Accounts.Any(a => a.Username == username))
                    {
                        cs.Holderexist.Write();
                        return;
                    }

                    context.Accounts.Add(new Account
                    {
                        AccountId = username.Substring(0, 3).ToUpper() + DateTime.Now.ToString("ddMMyyyy"),
                        Username = username,
                        Password = password,
                        Balance = 0,
                        BankID = bankId
                    });

                    context.SaveChanges();
                    cs.HolderSuccess.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public bool ValidateAccountHolder(string username, string password)
            {
                try
                {
                    username = username.ToLower();
                    return context.Accounts.Any(a =>
                        a.Username == username &&
                        a.Password == password);
                }
                catch
                {
                    return false;
                }
            }

            public void UpdateAccount(string username)
            {
                try
                {
                    username = username.ToLower();
                    var account = context.Accounts.FirstOrDefault(a => a.Username == username);

                    if (account == null)
                    {
                        cs.Usernotfound.Write();
                        return;
                    }

                    string newUsername = InputCheck.ReadString("Enter new username: ").ToLower();

                    if (context.Accounts.Any(a => a.Username == newUsername))
                    {
                        cs.UsernameExist.Write();
                        return;
                    }

                    string newPassword = InputCheck.ReadString("Enter new password: ");

                    account.Username = newUsername;
                    account.Password = newPassword;

                    context.SaveChanges();
                    cs.UpdateSuccess.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void DeleteAccount(string username)
            {
                try
                {
                    var account = context.Accounts.FirstOrDefault(a => a.Username == username);

                    if (account != null)
                    {
                        context.Accounts.Remove(account);
                        context.SaveChanges();
                        cs.DeleteSuccess.Write();
                    }
                    else
                    {
                        cs.Usernotfound.Write();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void AddCurrency(string code, decimal rate)
            {
                try
                {
                    code = code.ToUpper();

                    if (context.Currencies.Any(c => c.CurrencyName == code))
                    {
                        cs.CurrencyExist.Write();
                        return;
                    }

                    context.Currencies.Add(new Currency
                    {
                        CurrencyId = code.Substring(0, 3).ToUpper() + DateTime.Now.ToString("ddMMyyyy"),
                        CurrencyName = code,
                        CurrencyExchangeValue = rate.ToString()
                    });

                    context.SaveChanges();
                    cs.CurrencyAdded.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void Deposit(string username, string currency, decimal amount)
            {
                try
                {
                    currency = currency.ToUpper();

                    var acc = context.Accounts.FirstOrDefault(a => a.Username == username);
                    if (acc == null)
                    {
                        cs.Usernotfound.Write();
                        return;
                    }

                    var curr = context.Currencies.FirstOrDefault(c => c.CurrencyName == currency);
                    if (curr == null)
                    {
                        cs.Currencynotaccept.Write();
                        return;
                    }

                    decimal rate = decimal.Parse(curr.CurrencyExchangeValue);
                    decimal inr = amount * rate;

                    acc.Balance += inr;
                    
                    string userbankid = acc.BankID.ToString();

                    context.Transactions.Add(new Transaction
                    {
                        TransactionId = "TXN"+userbankid+ username.Substring(0, 3).ToUpper() + DateTime.Now.ToString("ddMMyyyy")+DateTime.Now.ToString("ddMMyyyyHHmmss"),
                        Sender = username,
                        Receiver = "Bank",
                        Amount = inr,
                        Type = "Deposit"
                    });

                    context.SaveChanges();
                    cs.Deposited.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void Withdraw(string username, decimal amount)
            {
                try
                {
                    var acc = context.Accounts.FirstOrDefault(a => a.Username == username);
                    if (acc == null)
                    {
                        cs.Usernotfound.Write();
                        return;
                    }

                    if (acc.Balance < amount)
                    {
                        cs.InsufficientFunds.Write();
                        return;
                    }

                    acc.Balance -= amount;

                    string userbankid = acc.BankID.ToString();

                    context.Transactions.Add(new Transaction
                    {
                        TransactionId = "TXN" +userbankid+ username.Substring(0, 3).ToUpper() + DateTime.Now.ToString("ddMMyyyy") + DateTime.Now.ToString("ddMMyyyyHHmmss"),
                        Sender = username,
                        Receiver = "Self",
                        Amount = amount,
                        Type = "Withdraw"
                    });

                    context.SaveChanges();
                    cs.WithdrawSuccess.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void Transfer(string s, string r, decimal amt)
            {
                try
                {
                    var sender = context.Accounts.FirstOrDefault(a => a.Username == s);
                    if (sender == null)
                    {
                        cs.Sendernotfound.Write();
                        return;
                    }

                    var receiver = context.Accounts.FirstOrDefault(a => a.Username == r);
                    if (receiver == null)
                    {
                        cs.Receivernotfound.Write();
                        return;
                    }

                    choices.chargesTypes();
                    string type = Console.ReadLine();

                    decimal chargePercent = 0;
                    bool sameBank = sender.BankID == receiver.BankID;

                    if (sameBank && type == "1") chargePercent = SameBankIMPS;
                    else if (sameBank && type == "2") chargePercent = SameBankRTGS;
                    else if (!sameBank && type == "1") chargePercent = OtherBankIMPS;
                    else if (!sameBank && type == "2") chargePercent = OtherBankRTGS;
                    else
                    {
                        Console.WriteLine("Invalid type");
                        return;
                    }

                    decimal fee = amt * chargePercent / 100m;
                    decimal totalDebit = amt + fee;


                    if (sender.Balance < totalDebit)
                    {
                        cs.InsufficientFunds.Write();
                        return;
                    }

                    sender.Balance -= totalDebit;
                    receiver.Balance += amt;

                    
                    string senderbankid = sender.BankID.ToString();

                    string receiverbankid = receiver.BankID.ToString();

                    context.Transactions.Add(new Transaction
                    {
                        TransactionId = "TXN"+senderbankid+s.Substring(0, 3).ToUpper() + DateTime.Now.ToString("ddMMyyyy")+ DateTime.Now.ToString("ddMMyyyyHHmmss"),
                        Sender = s,
                        Receiver = r,
                        Amount = amt,
                        Fee = fee,
                        Type = "Transfer"
                    });

                    context.SaveChanges();
                    cs.TransferSuccess.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }



            public void ViewUserTransactions(string username)
            {
                try
                {
                    var txns = context.Transactions
                        .Where(t => t.Sender == username || t.Receiver == username)
                        .ToList();

                    if (!txns.Any())
                    {
                        cs.Transactionsnotfound.Write();
                        return;
                    }

                    foreach (var t in txns)
                    {
                        Console.WriteLine($"{t.TransactionId} {t.Type} {t.Amount}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void RevertTransaction(string txn)
            {
                try
                {
                    var found = context.Transactions.FirstOrDefault(t => t.TransactionId == txn);

                    if (found == null)
                    {
                        cs.Transactionsnotfound.Write();
                        return;
                    }

                    if (found.Type != "Transfer")
                    {
                        cs.Transfertransactionrevert.Write();
                        return;
                    }

                    var sender = context.Accounts.FirstOrDefault(a => a.Username == found.Sender);
                    var receiver = context.Accounts.FirstOrDefault(a => a.Username == found.Receiver);

                    if (sender == null || receiver == null)
                    {
                        cs.Usernotfound.Write();
                        return;
                    }
                    sender.Balance += (found.Amount + found.Fee);
                    receiver.Balance -= found.Amount;

                    context.SaveChanges();
                    cs.RevertedTransaction.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }


            public void ViewAllTransactions()
            {
                try
                {
                    var txns = context.Transactions.ToList();

                    if (!txns.Any())
                    {
                        Console.WriteLine("No transactions found.");
                        return;
                    }

                    foreach (var t in txns)
                    {
                        Console.WriteLine($"{t.TransactionId} {t.Sender} {t.Receiver} {t.Type} {t.Amount}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void ViewBalance(string username)
            {
                try
                {
                    var acc = context.Accounts.FirstOrDefault(a => a.Username == username);

                    if (acc != null)
                        Console.WriteLine($"Balance: {acc.Balance}");
                    else
                        cs.Usernotfound.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            public void UpdateServiceCharge()
            {
                try
                {
                    choices.chargesChoice();
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            SameBankIMPS = InputCheck.ReadDecimal("Enter new charge: ");
                            bank.SameBankIMPS = SameBankIMPS;
                            break;

                        case "2":
                            SameBankRTGS = InputCheck.ReadDecimal("Enter new charge: ");
                            bank.SameBankRTGS = SameBankRTGS;
                            break;

                        case "3":
                            OtherBankIMPS = InputCheck.ReadDecimal("Enter new charge: ");
                            bank.OtherBankIMPS = OtherBankIMPS;
                            break;

                        case "4":
                            OtherBankRTGS = InputCheck.ReadDecimal("Enter new charge: ");
                            bank.OtherBankRTGS = OtherBankRTGS;
                            break;

                        default:
                            cs.ValidChoice.Write();
                            return;
                    }

                    var dbBank = context.Banks.FirstOrDefault(b => b.BankId == bank.BankId);

                    if (dbBank != null)
                    {
                        dbBank.SameBankIMPS = bank.SameBankIMPS;
                        dbBank.SameBankRTGS = bank.SameBankRTGS;
                        dbBank.OtherBankIMPS = bank.OtherBankIMPS;
                        dbBank.OtherBankRTGS = bank.OtherBankRTGS;

                        context.SaveChanges();
                    }

                    cs.UpdateSuccess.Write();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

        }
    }

