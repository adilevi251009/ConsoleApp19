using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp19
{
        internal class Program
        {
            static void Main(string[] args)
            {
                // -------------------------
                // שאלה 4 - CheckingAccount + SavingAccount
                // -------------------------

                Console.WriteLine("Question 4:");
                Console.WriteLine("=== Basic Account ===");
                BasicAccount basic = new BasicAccount(10, 101, 1111, "123456789", 2000);
                Console.WriteLine(basic.ToString());
                basic.Deposit(500);
                Console.WriteLine("After deposit: " + basic.GetBalance());
                Console.WriteLine();

                Console.WriteLine("=== Checking Account ===");
                CheckingAccount checking = new CheckingAccount(10, 102, 2222, "234567890", 1000, 500);
                Console.WriteLine(checking.ToString());
                checking.Deposit(200);
                bool ok1 = checking.Withdraw(1500);
                Console.WriteLine("Withdraw success? " + ok1);
                Console.WriteLine("Balance after withdraw: " + checking.GetBalance());
                Console.WriteLine();

                Console.WriteLine("=== Saving Account ===");
                SavingAccount saving = new SavingAccount(10, 103, 3333, "345678901", 5000, 5);
                Console.WriteLine(saving.ToString());
                saving.AddInterest();
                Console.WriteLine("After interest: " + saving.GetBalance());
                Console.WriteLine();

                // -------------------------
                // שאלה 5 - BusinessAccount
                // -------------------------

                Console.WriteLine("Question 5:");
                Console.WriteLine("=== Business Account ===");
                BusinessAccount business = new BusinessAccount(10, 104, 4444, "456789012", 10000, "My Business", 20000);
                Console.WriteLine(business.ToString());

                business.Deposit(2000);
                Console.WriteLine("After deposit: " + business.GetBalance());

                business.GetLoan(15000);
                Console.WriteLine("After loan: " + business.GetBalance());

                bool success = business.Withdraw(5000);
                Console.WriteLine("Withdraw success? " + success);
                Console.WriteLine("Balance after withdraw: " + business.GetBalance());
            }
        }

        // -------------------------
        // מחלקת בסיס - BasicAccount
        // -------------------------
        internal class BasicAccount
        {
            protected int bankNumber;
            protected int branchNumber;
            protected int accountNumber;
            protected string ownerId;
            protected double balance;

            public BasicAccount(int bankNumber, int branchNumber, int accountNumber, string ownerId, double balance)
            {
                this.bankNumber = bankNumber;
                this.branchNumber = branchNumber;
                this.accountNumber = accountNumber;
                this.ownerId = ownerId;
                this.balance = balance;
            }

            public int GetBankNumber() => bankNumber;
            public int GetBranchNumber() => branchNumber;
            public int GetAccountNumber() => accountNumber;
            public string GetOwnerId() => ownerId;
            public double GetBalance() => balance;

            public void Deposit(double amount)
            {
                if (amount > 0)
                    balance += amount;
            }

            public override string ToString()
            {
                return $"Bank={bankNumber}, Branch={branchNumber}, Account={accountNumber}, ID={ownerId}, Balance={balance}";
            }

            protected void SetBalance(double newBalance)
            {
                balance = newBalance;
            }
        }

        // -------------------------
        // שאלה 4 - CheckingAccount
        // -------------------------
        internal class CheckingAccount : BasicAccount
        {
            private double overdraftLimit;

            public CheckingAccount(int bankNumber, int branchNumber, int accountNumber, string ownerId, double balance, double overdraftLimit)
                : base(bankNumber, branchNumber, accountNumber, ownerId, balance)
            {
                this.overdraftLimit = overdraftLimit;
            }

            public bool Withdraw(double amount)
            {
                if (amount > 0 && balance - amount >= -overdraftLimit)
                {
                    balance -= amount;
                    return true;
                }
                return false;
            }

            public override string ToString()
            {
                return $"CheckingAccount {base.ToString()}, OverdraftLimit={overdraftLimit}";
            }
        }

        // -------------------------
        // שאלה 4 - SavingAccount
        // -------------------------
        internal class SavingAccount : BasicAccount
        {
            private double interestRate;

            public SavingAccount(int bankNumber, int branchNumber, int accountNumber, string ownerId, double balance, double interestRate)
                : base(bankNumber, branchNumber, accountNumber, ownerId, balance)
            {
                this.interestRate = interestRate;
            }

            public void AddInterest()
            {
                double interest = balance * interestRate / 100;
                balance += interest;
            }

            public override string ToString()
            {
                return $"SavingAccount {base.ToString()}, InterestRate={interestRate}%";
            }
        }

        // -------------------------
        // שאלה 5 - BusinessAccount
        // -------------------------
        internal class BusinessAccount : BasicAccount
        {
            private string businessName;   // שם העסק
            private double loanLimit;      // גובה המשיכה המותרת) הלוואה)

            // בנאי עם כל הנתונים
            public BusinessAccount(int bankNumber, int branchNumber, int accountNumber, string ownerId,
                                   double balance, string businessName, double loanLimit)
                : base(bankNumber, branchNumber, accountNumber, ownerId, balance)
            {
                this.businessName = businessName;
                this.loanLimit = loanLimit;
            }

            // Get / Set לשם העסק
            public string GetBusinessName() => businessName;
            public void SetBusinessName(string name) => businessName = name;

            // Set לגובה המשיכה המותרת
            public void SetLoanLimit(double limit)
            {
                if (limit >= 0)
                    loanLimit = limit;
            }

            // (הפקדה (החזרת אמת אם הצליחה
            public bool Deposit(double amount)
            {
                if (amount > 0)
                {
                    balance += amount;
                    return true;
                }
                return false;
            }

        // (משיכה (תוך שמירה על המגבלה
        public bool Withdraw(double amount)
            {
                if (amount > 0 && amount <= balance + loanLimit)
                {
                    balance -= amount;
                    return true;
                }
                return false;
            }

            // העברת כסף לחשבון אחר
            public bool Transfer(double amount, BasicAccount targetAccount)
            {
                if (Withdraw(amount))
                {
                    targetAccount.Deposit(amount);
                    return true;
                }
                return false;
            }

            // בקשת הלוואה
            public void GetLoan(double amount)
            {
                if (amount <= loanLimit)
                {
                    balance += amount;
                    Console.WriteLine($"Loan of {amount} approved for business '{businessName}'");
                }
                else
                {
                    Console.WriteLine($"Loan of {amount} denied — exceeds limit ({loanLimit})");
                }
            }

            // הצגת נתוני החשבון
            public override string ToString()
            {
                return $"BusinessAccount {base.ToString()}, BusinessName={businessName}, LoanLimit={loanLimit}";
            }
        }
    }
