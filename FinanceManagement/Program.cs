using System;
using System.Collections.Generic;

namespace FinanceManagement
{
    public record Transaction(int Id, DateTime Date, decimal Amount, string Category);

    public interface ITransactionProcessor { void Process(Transaction transaction); }

    public class BankTransferProcessor : ITransactionProcessor {
        public void Process(Transaction t) => Console.WriteLine($"[Bank Transfer] Processed {t.Category} of GH₵{t.Amount:F2}");
    }
    
    public class MobileMoneyProcessor : ITransactionProcessor {
        public void Process(Transaction t) => Console.WriteLine($"[Mobile Money] Processed {t.Category} of GH₵{t.Amount:F2}");
    }
    
    public class MomoProcessor : ITransactionProcessor { 
        public void Process(Transaction t) => Console.WriteLine($"[MoMo] Processed {t.Category} of GH₵{t.Amount:F2}");
    }

    public class Account {
        public string AccountNumber { get; }
        public decimal Balance { get; protected set; }
        public Account(string accountNumber, decimal initialBalance) {
            AccountNumber = accountNumber; Balance = initialBalance;
        }
        public virtual void ApplyTransaction(Transaction transaction) {
            Balance -= transaction.Amount;
        }
    }

    public sealed class SavingsAccount : Account {
        public SavingsAccount(string accountNumber, decimal initialBalance) : base(accountNumber, initialBalance) {}
        public override void ApplyTransaction(Transaction transaction) {
            if (transaction.Amount > Balance) Console.WriteLine("Insufficient funds");
            else {
                Balance -= transaction.Amount;
                Console.WriteLine($"Transaction applied. Updated balance: GH₵{Balance:F2}");
            }
        }
    }

    public class FinanceApp {
        private List<Transaction> _transactions = new List<Transaction>();
        public void Run() {
            var account = new SavingsAccount("ACC-001", 1000m);
            var t1 = new Transaction(1, DateTime.Now, 50m, "Provisions");
            var t2 = new Transaction(2, DateTime.Now, 200m, "ECG Bill");
            var t3 = new Transaction(3, DateTime.Now, 1500m, "Entertainment"); 

            ITransactionProcessor[] processors = { new MobileMoneyProcessor(), new BankTransferProcessor(), new MomoProcessor() };
            Transaction[] txns = { t1, t2, t3 };

            for (int i = 0; i < 3; i++) {
                processors[i].Process(txns[i]);
                account.ApplyTransaction(txns[i]);
                _transactions.Add(txns[i]);
                Console.WriteLine();
            }
        }
    }

    class Program { static void Main() { new FinanceApp().Run(); } }
}