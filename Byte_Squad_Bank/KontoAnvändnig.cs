using Byte_Squad_Bank.Modules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank
{
    internal class KontoAnvändnig
    {
        public List<KontoBasen> KONTOBAS = new List<KontoBasen>();   
        
        public void UseAccount() 
        {
            KontoAnvändnig test = new KontoAnvändnig();

            byte EUR = 0;
            byte SEK = 1;


            int NotMyUserID = 0;

            test.creatNewAccount(new KontoBasen("kontoNamn", EUR, 20000, NotMyUserID));
            test.creatNewAccount(new KontoBasen("TestNummer3", EUR, 1000, NotMyUserID));


            test.creatNewAccount(new KontoBasen("?kontoNamn", EUR, 50000, 1));
            test.creatNewAccount(new KontoBasen("?TestNummer3", EUR, 3000, 1));

            byte dum = 0;

            while (dum == 0)
            {
                Console.WriteLine("1: creat new account");
                Console.WriteLine("2: Show account");
                Console.WriteLine("3: Take out money from account");
                Console.WriteLine("4: give too account");
                Console.WriteLine("5: transfer from account");
                Console.WriteLine("6: Transfer from account with difrent curransy");
                Console.WriteLine("7: exit");
                string choses = Console.ReadLine();

                switch(choses) 
                {

                    case "1":

                        Console.WriteLine("Vad vill du att kontot ska heta.");

                        string AccountName = Console.ReadLine();

                        decimal MoneyOnAccount = 3000;

                        test.creatNewAccount(new KontoBasen(AccountName, SEK, MoneyOnAccount, NotMyUserID));

                    //    test.ShowAccount(); 
                        break; 
                   
                    
                    case "2":  break; 

                    //case "3": test.Withdraw(); break;

                    //case "4": test.Deposit(); break;

                    //case "5": test.transferToDifAccount(); break;

                    //case "6": test.transferToDifAccountWithDifCurrensy(); break;

                    case "7": dum = 1; break;
                                
                }
            }
        }

        public void creatNewAccount(KontoBasen konto)
        {
            KONTOBAS.Add(konto);
        }


        //public void Deposit() 
        //{

        //    while (true)
        //    {
        //        Console.WriteLine("Till vilket konto vill du ge pengr till?");

        //        int val = IntDoNotCrash();

        //        Console.WriteLine("Hur myckte vill du sätta in?");
        //        decimal TaUt = DecimalDoNotCrash();

        //        KontoBasen c = KONTOBAS[val];

        //        if (TaUt < 0)
        //        {
        //            Console.WriteLine("Cant take out a negativ");

        //            break;
        //        }

        //        //if (TaUt > c.Balance)
        //        //{
        //        //    Console.WriteLine("You cant take out more than you have");
        //        //    break;
        //        //}

        //        c.Balance = c.Balance + TaUt;

        //        break;

        //    }

        //}


        //public void Withdraw() 
        //{

        //    while (true)
        //    {
        //        Console.WriteLine("Från vilket konto vill du ta ifrån");

        //        int val = IntDoNotCrash();

        //        Console.WriteLine("Hur mycket vill du ta ut?");
        //        decimal TaUt = DecimalDoNotCrash();

        //        KontoBasen c = KONTOBAS[val];

        //        if (TaUt < 0)
        //        {
        //            Console.WriteLine("Cant inte ta ut ett negativt");

        //            break;
        //        }

        //        if (TaUt > c.Balance) 
        //        {
        //            Console.WriteLine("Kan inte ta ut mer än vad du har");
        //            break;
        //        }

        //        c.Balance = c.Balance - TaUt;

        //        break;

        //    }
        //}

        //public void ShowAccount()
        //{
        //    Console.WriteLine("------ konton ------");
        //    foreach (KontoBasen Item in KONTOBAS)
        //    {               
        //        Console.WriteLine($"{Item.Name} : {Item.Valuta} : {Item.Balance} : {Item.NOTUSERID}");
        //    }
        //}



        //public void transferToDifAccount()
        //{

        //    while (true)
        //    {

        //        //ShowAccount();

        //        Console.WriteLine("from what acount do you want to take from?");

        //        int val = IntDoNotCrash();

        //        Console.WriteLine("how much do you want to take");
        //        decimal TaUt = DecimalDoNotCrash();

        //        KontoBasen c = KONTOBAS[val];

        //        Console.WriteLine("Too which accout?");

        //        int val2 = IntDoNotCrash();

        //        KontoBasen d = KONTOBAS[val2];

        //        int saftyStop = KONTOBAS.Count - 1;


        //        if (val2 < 0 || val2 > saftyStop) 
        //        {
        //            break;                
        //        }

        //        if (val < 0 || val > saftyStop)
        //        {
        //            break;
        //        }

        //        if (TaUt < 0)
        //        {
        //            Console.WriteLine("Cant take out a negativ");
        //            break;
        //        }

        //        if (TaUt > c.Balance)
        //        {
        //            Console.WriteLine("You cant take out more than you have");
        //            break;
        //        }

        //        c.Balance = c.Balance - TaUt;

        //        d.Balance = d.Balance + TaUt;

        //        break;

        //    }
        //}


        //public void transferToDifAccountWithDifCurrensy()
        //{

        //    while (true)
        //    {

        //        //ShowAccount();

        //        Console.WriteLine("from what acount do you want to take from?");

        //        int val = IntDoNotCrash();
        //        int saftyStop = KONTOBAS.Count - 1;

        //        if (val > saftyStop) 
        //        {

        //            Console.WriteLine("Det kontot finns inte");
        //            break;

        //        }


        //        if (val < 0)
        //        {

        //            Console.WriteLine("Det kontot finns inte");
        //            break;

        //        }

        //        Console.WriteLine("how much do you want to take");
        //        decimal TaUt = DecimalDoNotCrash();

        //        KontoBasen c = KONTOBAS[val];


        //        Console.WriteLine("Too which accout?");

        //        int val2 = IntDoNotCrash();

        //        KontoBasen d = KONTOBAS[val2];





        //        if (d.NOTUSERID != 0) 
        //        {
        //            Console.WriteLine("Not youre acount");
        //            break;

        //        }

        //        if (val2 < 0 || val2 > saftyStop)
        //        {
        //            break;
        //        }

        //        if (val < 0 || val > saftyStop)
        //        {
        //            break;
        //        }

        //        if (TaUt < 0)
        //        {
        //            Console.WriteLine("Cant take out a negativ");
        //            break;
        //        }

        //        if (TaUt > c.Balance)
        //        {

        //            Console.WriteLine("You cant take out more than you have");
        //            break;
        //        }

        //        if (c.Valuta != d.Valuta) 
        //        {
        //            if (c.Valuta == 0  && d.Valuta == 1)
        //            {

        //                c.Balance = c.Balance - TaUt;


        //                TaUt = TaUt * 10;

        //                d.Balance = d.Balance + TaUt;

        //            }
        //        }

        //        break;

        //    }
        //}

        //public int IntDoNotCrash() 
        //{

        //    string Input = Console.ReadLine();

        //    bool Nummber;
        //    int NewInt;
        //    Nummber = int.TryParse(Input, out NewInt);

        //    return NewInt;

        //}

        //public decimal DecimalDoNotCrash()
        //{

        //    string Input = Console.ReadLine();

        //    bool Nummber;
        //    decimal NewDecimal;
        //    Nummber = decimal.TryParse(Input, out NewDecimal);

        //    return NewDecimal;

        //}


    }
}
