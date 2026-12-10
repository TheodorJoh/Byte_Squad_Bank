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
        public TransactionManagement(CurrencyManagment currencyManagment)
        {
            this.currencyManagment = currencyManagment;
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
            List<Transaction> PendingTransactions = new List<Transaction>();
            foreach(Transaction transaction in PendingTransactions)
            {
                if(transaction.SenderID == customer.UserID || transaction.ReceiverID == customer.UserID)
                {
                    PendingTransactions.Add(transaction);
                }
            }
            return PendingTransactions;
        }

        public void CreateTransfer(PrivateCustomer sender, PrivateCustomer receiver, Account from, Account to, decimal amount)
        {
            DateTime currentTime = DateTime.Now;
            Transaction transaction = new Transaction(NextTransactionID++, sender, receiver, from, to, amount, currentTime);
            
            PendingTransactions.Enqueue(transaction);
        }

        public void ShowTransactions(PrivateCustomer customer) 
        {
            List<Transaction> CompletedTransactions = GetCompletedTransactionsList(customer);
            List<Transaction> PendingTransactions = GetPendingTransactionsList(customer);
            Console.WriteLine("--- Completed Transactions ---");
            foreach(Transaction transaction in CompletedTransactions)
            {
                Console.WriteLine();
            }

        }




    }
}
