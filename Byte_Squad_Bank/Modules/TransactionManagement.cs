using Byte_Squad_Bank.Modules.Accounts;
using Byte_Squad_Bank.Modules.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    // TransactionManagement class
    //This is where all the methods that handles transactions are located.
    // This class stores CompletdTransactions in a dictionary where a users ID is used as the key and a list of transactions as the value.
    // This class stores PendingTransactions in a Queue of transactions.
    // Methods:
    // AddUserToTransactionList()
    // GetCompletedTransactionsList()
    // GetPendingsTransactionsList()
    // CreateTransfer()
    // ShowTransactions()
    // CompletePendingTransactions()
    // CheckTransactionsTimer()
    public class TransactionManagement
    {
        //Used to set the transaction id.
        private int NextTransactionID = 1;

        private CurrencyManagment currencyManagment;

        public Dictionary<int, List<Transaction>> CompletedTransactions = new Dictionary<int, List<Transaction>>();
        public Queue<Transaction> PendingTransactions = new Queue<Transaction>();

        //Used for checking if it has been 15 minutes yet. 
        private DateTime lastTimeCheck;

        public TransactionManagement(CurrencyManagment currencyManagment)
        {
            this.currencyManagment = currencyManagment;
            lastTimeCheck = DateTime.Now;
        }

        //The AddUserToTransactionList method is used to add a user to the CompletedTransactions dictionary.
        //Parameters:
        // userID stands for the usersID and is used to connect to the userId with a new list of transactions.
        // Returns:
        // void
        public void AddUserToTransactionList(int userID)
        {
            if (!CompletedTransactions.ContainsKey(userID))
            {
                CompletedTransactions[userID] = new List<Transaction>();
            }
        }

        //The GetCompletedTransactionsList() method is used for returning the completd transactions list.
        //Parameters:
        // customer stands for a custmer that we are going to get the completed transactions list for.
        // Returns:
        // A list of completed transactions.

        public List<Transaction> GetCompletedTransactionsList(PrivateCustomer customer)
        {
            return CompletedTransactions[customer.UserID];
        }

        //The GetPendingTransactionsList() method is used for returning the pending transactions list.
        //Parameters:
        // customer stands for a custmer that we are going to get the pending transactions list for.
        // Returns:
        // A list of pending transactions.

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

        //The CreateTransfer() method is used for creating a transfer and adding it to the pending transactions queue.
        //The method automatically withdraw the amount sent from the sender and will deposit the amount to the receiver when the transfers get completed every 15 minutes.
        //Parameters:
        // customer stands for a custmer that we going to get the completed transactions list for.
        // Returns:
        // void

        public void CreateTransfer(PrivateCustomer sender, PrivateCustomer receiver, Account from, Account to, decimal amount)
        {
            // Checks so that the account has enough money to send. Also checks so that it is not null first.
            if (from != null && from.Balance < amount)
            {
                Console.WriteLine("Du har inte tillräckligt med pengar");
                return;
            }

            // If the account is not null then withdraw the money from the sender.
            if (from != null)
            {
                from.Balance -= amount;
            }

            // Create the transaction
            Transaction transaction = new Transaction(NextTransactionID++, sender, receiver, from, to, amount);

            // If a user is trying to send to one of their account or withdrawing or depositing.
            if (sender == null || receiver == null || sender.UserID == receiver.UserID)
            {
                transaction.Complete();

                if (transaction.SenderID != 0)
                {
                    CompletedTransactions[transaction.SenderID].Add(transaction);
                }
                if (transaction.ReceiverID != 0 && transaction.ReceiverID != transaction.SenderID)
                {
                    CompletedTransactions[transaction.ReceiverID].Add(transaction);
                }
            }
            else
            {
                // Otherwise it is a transaction to another customer.
                PendingTransactions.Enqueue(transaction);
            }
        }

        //The ShowTransactions() method prints both the completed and pending transactions for a choosen user.
        //Parameters:
        // customer stands for a custmer that we going to be printing the lists for.
        // Returns:
        // void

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
                    //Withdraw
                    if(transaction.ReceiverID == 0)
                    {
                        Console.WriteLine($"{transaction.DateSent} | Withdrew {transaction.Amount} {transaction.SenderAccount.Currency.Code} from {transaction.SenderAccount.Name}");
                    }
                    //Deposit
                    else if(transaction.SenderID == 0)
                    {
                        Console.WriteLine($"{transaction.DateSent} | Deposited {transaction.Amount} {transaction.ReceiverAccount.Currency.Code} into {transaction.ReceiverAccount.Name}");
                    }
                    //Transfer between accounts
                    else if(transaction.SenderID == transaction.ReceiverID)
                    {
                        Console.WriteLine($"{transaction.DateSent} | Sent {transaction.Amount} {transaction.SenderAccount.Currency.Code}  from {transaction.SenderAccount.Name} to {transaction.ReceiverAccount.Name}");
                    }
                    else
                    {
                        //Transfer between customers
                        //Sender perspective
                        if (customer.UserID == transaction.SenderID)
                        {
                            Console.WriteLine($"{transaction.DateSent} | {transaction.SenderUsername} sent {transaction.Amount} {transaction.SenderAccount.Currency.Code} to {transaction.ReceiverUsername}");
                        }
                        else
                        //Receiver perspective
                        {
                            Console.WriteLine($"{transaction.DateReceived} | {transaction.SenderUsername} sent {transaction.Amount} {transaction.SenderAccount.Currency.Code} {transaction.SenderAccount.Currency.Code} to {transaction.ReceiverUsername}");
                        }
                    }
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
                    Console.WriteLine($"{transaction.DateSent} | {transaction.SenderUsername} sent {transaction.Amount} to {transaction.ReceiverUsername}");
                }
            }
        }

        //The CompletePendingTransactions() method completes all the pending transactions and puts them in the completed transactions list.
        //No parameters.
        // Returns:
        // void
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

        //The CheckTransactionsTimer() method is used to check the 15 minute intervals for completing pending transactions.
        //No paramters
        // Returns:
        // void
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
