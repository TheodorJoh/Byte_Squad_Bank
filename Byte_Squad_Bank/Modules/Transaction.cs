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
        public decimal SenderAmount;
        public DateTime DateSent;
        public Currency SenderCurrency;
        public int ReceiverID;
        public string ReceiverUsername;
        public Account ReceiverAccount;
        public decimal ReceiverAmount;
        public DateTime DateReceived;

        public Currency ReceiverCurrency;

        public bool CompletedTransaction;

        public Transaction(int transactionID, int senderID, string senderUsername, Account senderAccount, decimal senderAmount, Currency senderCurrency, int receiverID, string receiverUsername, Account receiverAccount, decimal receiverAmount, Currency receiverCurrency)
        {
            transactionID = TransactionID;
            SenderID = senderID;
            SenderUsername = senderUsername;
            SenderAccount = senderAccount;
            SenderAmount = senderAmount;
            DateSent = DateTime.Now;
            ReceiverID = receiverID;
            ReceiverUsername = receiverUsername;
            ReceiverAccount = receiverAccount;
            ReceiverAmount = receiverAmount;
            SenderCurrency = senderCurrency;
            ReceiverCurrency = senderCurrency;
            CompletedTransaction = false;
        }


    }
}
