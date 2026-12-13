using Byte_Squad_Bank.Modules.Accounts;
using Byte_Squad_Bank.Modules.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    // Transaction class
    // This class is where the transaction type is located 
    // Methods: 
    // Complete()
    public class Transaction
    {


        //Every transactions has an ID.
        public int TransactionID;
        //Every transaction has an ID for the sender.
        public int SenderID;
        //Every transction has a sender username.
        public string SenderUsername;
        //Every transaction has a sender account that the money will be withdrawn from.
        public Account SenderAccount;
        //Every transaction has a date for when it was first sent.
        public DateTime DateSent;
        //Every transaction has an ID for the receiver.
        public int ReceiverID;
        //Every transaction has a receiver username.
        public string ReceiverUsername;
        //Every transaction has a receiver account that the money will be deposited in.
        public Account ReceiverAccount;
        //Every transaction has an amount of money that is being sent.
        public decimal Amount;
        //Every transaction has a date for when the transactions was received by the receiver.
        public DateTime DateReceived;
        //Every transaction has a boolean that says if it is completed or not
        public bool CompletedTransaction;

        public Transaction(int transactionID, PrivateCustomer sender, PrivateCustomer receiver, Account from, Account to, decimal amount)
        {
            TransactionID = transactionID;

            if (sender != null)
            {
                SenderID = sender.UserID;
                SenderUsername = sender.Username;
            }
            else
            {
                SenderID = 0;
                SenderUsername = "";
            }

            if (receiver != null)
            {
                ReceiverID = receiver.UserID;
                ReceiverUsername = receiver.Username;
            }
            else
            {
                ReceiverID = 0;
                ReceiverUsername = "";
            }

            SenderAccount = from;
            ReceiverAccount = to;
            Amount = amount;
            DateSent = DateTime.Now;
            CompletedTransaction = false;
        }
        //Complete() This method is used to complete a transaction through changed its CompletedTransaction boolean to true and setting its recieved date to now.
        // No parameters.
        // Returns:
        // Void.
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
