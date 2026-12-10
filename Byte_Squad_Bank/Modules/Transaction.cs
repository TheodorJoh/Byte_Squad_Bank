using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    public class Transaction
    {
        public int TransactionID;
        public int SenderID;
        public string SenderUsername;
        public Account SenderAccount;
        public DateTime DateSent;
        public int ReceiverID;
        public string ReceiverUsername;
        public Account ReceiverAccount;
        public decimal Amount;
        public DateTime DateReceived;

        public bool CompletedTransaction;

        public Transaction(int transactionID, PrivateCustomer sender, PrivateCustomer receiver, Account from, Account to, decimal amount, DateTime DateSent)
        {
            transactionID = TransactionID;
            SenderID = sender.UserID;
            SenderUsername = sender.Username;
            SenderAccount = from;
            Amount = amount;
            DateSent = DateTime.Now;
            ReceiverID = receiver.UserID;
            ReceiverUsername = receiver.Username;
            ReceiverAccount = to;
            CompletedTransaction = false;
        }

        public void Complete()
        {
            if( CompletedTransaction == false)
            {
                CompletedTransaction = true;
                DateReceived = DateTime.Now;
            }

        }


    }
}
