using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using BankAccountDemo;

namespace BankAccountTest
{
    [TestClass]
    public class BankAccountTests
    {
        [TestMethod]
        public void Constructor_InitializesIdNameAndBalance()
        {
            var bankAccount = new BankAccount("Bar Yaakov", 100m);

            Assert.IsTrue(bankAccount.AccountId >= 1);
            Assert.AreEqual("Bar Yaakov", bankAccount.CustomerName);
            Assert.AreEqual(100m, bankAccount.Balance);
            Assert.IsTrue(bankAccount.Transactions.First().Contains("Account created"));
        }

        [TestMethod]
        public void Deposit_Positive_IncreasesBalance_RecordsApproved()
        {
            var bankAccount = new BankAccount("X", 100m);

            bankAccount.Deposit(50m);

            Assert.AreEqual(150m, bankAccount.Balance);
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("[APPROVED]"));
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("50"));
        }

        [TestMethod]
        public void Deposit_ZeroOrNegative_DoesNotChangeBalance_RecordsFailed()
        {
            var bankAccount = new BankAccount("X", 100m);

            bankAccount.Deposit(0m);
            Assert.AreEqual(100m, bankAccount.Balance);
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("[FAILED]"));
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("Deposit"));

            bankAccount.Deposit(-5m);
            Assert.AreEqual(100m, bankAccount.Balance);
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("[FAILED]"));
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("Deposit"));
        }

        [TestMethod]
        public void Withdraw_ValidAmount_DecreasesBalance_RecordsApproved()
        {
            var bankAccount = new BankAccount("X", 100m);

            bankAccount.Withdraw(40m);

            Assert.AreEqual(60m, bankAccount.Balance);
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("[APPROVED]"));
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("40"));
        }

        [TestMethod]
        public void Withdraw_ExceedsBalance_Fails_NoBalanceChange()
        {
            var bankAccount = new BankAccount("X", 100m);

            bankAccount.Withdraw(150m);

            Assert.AreEqual(100m, bankAccount.Balance);
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("[FAILED]"));
            Assert.IsTrue(bankAccount.Transactions.Last().Contains("greater"));
        }
    }
}
