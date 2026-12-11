using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class TransactionManagement
    {
        private int NextTransactionID = 1;

        private CurrencyManagment currencyManagment;

        public Dictionary<int, List<Transaction>> CompletedTransactions = new Dictionary<int, List<Transaction>>();
        public Queue<Transaction> PendingTransactions = new Queue<Transaction>();

        private DateTime lastTimeCheck;

        public TransactionManagement(CurrencyManagment currencyManagment)
        {
            this.currencyManagment = currencyManagment;
            lastTimeCheck = DateTime.Now;
        }

        public void AddUserToTransactionList(int userID)
        {
            if (!CompletedTransactions.ContainsKey(userID))
            {
                CompletedTransactions[userID] = new List<Transaction>();
            }
        }

        public List<Transaction> GetCompletedTransactionsList(PrivateCustomer customer)
        {
            return CompletedTransactions[customer.UserID];
        }

        public List<Transaction> GetPendingTransactionsList(PrivateCustomer customer)
        {
            List<Transaction> UserPendingTransactions = new List<Transaction>();
            foreach (Transaction transaction in PendingTransactions)
            {
                if (transaction.SenderID == customer.UserID || transaction.ReceiverID == customer.UserID)
                {
                    UserPendingTransactions.Add(transaction);
                }
            }
            return UserPendingTransactions;
        }

        public void CreateTransfer(PrivateCustomer sender, PrivateCustomer receiver, Account from, Account to, decimal amount)
        {
            if (from.Balance < amount)
            {
                Console.WriteLine("Du har inte tillräckligt med pengar");
                return;
            }

            from.Balance -= amount;

            Transaction transaction = new Transaction(NextTransactionID++, sender, receiver, from, to, amount);

            PendingTransactions.Enqueue(transaction);
        }

        public void ShowTransactions(PrivateCustomer customer)
        {
            List<Transaction> CompletedTransactions = GetCompletedTransactionsList(customer);
            List<Transaction> PendingTransactions = GetPendingTransactionsList(customer);
            Console.WriteLine("--- Slutförda transaktioner ---");
            if (CompletedTransactions.Count == 0)
            {
                Console.WriteLine("Det finns inga slutförda transaktioner");
            }
            else
            {
                foreach (Transaction transaction in CompletedTransactions)
                {
                    Console.WriteLine($"{transaction.DateReceived} {transaction.Amount} {transaction.SenderUsername} -> {transaction.ReceiverUsername}");
                }
            }
            Console.WriteLine();
            Console.WriteLine("--- Pågående transaktioner ---");
            if (PendingTransactions.Count == 0)
            {
                Console.WriteLine("Det finns inga pågående transaktioner");
            }
            else
            {
                foreach (Transaction transaction in PendingTransactions)
                {
                    Console.WriteLine($"{transaction.DateSent} {transaction.Amount} {transaction.SenderUsername} -> {transaction.ReceiverUsername}");
                }
            }
        }

        public void CompletePendingTransactions()
        {
            int count = PendingTransactions.Count;
            for (int i = 0; i < count; i++)
            {
                Transaction transaction = PendingTransactions.Dequeue();

                decimal convertedAmount = currencyManagment.Convert(transaction.Amount, transaction.SenderAccount.Currency, transaction.ReceiverAccount.Currency);
                transaction.ReceiverAccount.Balance += convertedAmount;

                transaction.Complete();

                CompletedTransactions[transaction.SenderID].Add(transaction);
                if (transaction.SenderID != transaction.ReceiverID)
                {
                    CompletedTransactions[transaction.ReceiverID].Add(transaction);
                }
            }
        }

        public void CheckTransactionsTimer()
        {
            if((DateTime.Now - lastTimeCheck).TotalMinutes >= 15)
            {
                CompletePendingTransactions();
                lastTimeCheck = DateTime.Now;
            }
        }
        






    }
}
