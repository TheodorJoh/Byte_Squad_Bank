using Byte_Squad_Bank.Modules;
using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank
{
    internal class KontoAnvändnig
    {
        public List<KontoBasen> KONTOBAS = new List<KontoBasen>();   
        
        public void AnvänderKonton() 
        {
            KontoAnvändnig test = new KontoAnvändnig();

            byte EUR = 0;
            byte SEK = 1;


            int NotMyUserID = 0;

            test.creatNewKonto(new KontoBasen("kontoNamn", EUR, 20000, NotMyUserID));
            test.creatNewKonto(new KontoBasen("TestNummer3", EUR, 1000, NotMyUserID));


            test.creatNewKonto(new KontoBasen("?kontoNamn", EUR, 50000, 1));
            test.creatNewKonto(new KontoBasen("?TestNummer3", EUR, 3000, 1));

            byte dum = 0;

            while (dum == 0)
            {
                Console.WriteLine("1: creat new account");
                Console.WriteLine("2: Show account");
                Console.WriteLine("3: Take out money from account");
                Console.WriteLine("4: transfer from account");
                Console.WriteLine("5: Transfer from account with difrent curransy");
                Console.WriteLine("6: exit");
                string choses = Console.ReadLine();

                switch(choses) 
                {

                    case "1":
                        string kontoNamn = Console.ReadLine();

                        decimal PengarPåKonto = 3000;

                        test.creatNewKonto(new KontoBasen(kontoNamn, SEK, PengarPåKonto, NotMyUserID));

                        test.VisaKonton(); 
                        break; 
                   
                    
                    case "2": test.VisaKonton(); break; 

                    case "3": test.TaUtPengar(); break; 

                    case "4": test.transferToDifAccount(); break;

                    case "5": test.transferToDifAccountWithDifCurrensy(); break;

                    case "6":
                        
                        dum = 1;

                        break;
                                
                }
            }
        }

        public void TaUtPengar() 
        {

            while (true)
            {
                Console.WriteLine("from what acount do you want to take from?");

                int val = int.Parse(Console.ReadLine());

                Console.WriteLine("how much do you want to take");
                decimal TaUt = decimal.Parse(Console.ReadLine());

                KontoBasen c = KONTOBAS[val];
                
                if (TaUt < 0)
                {
                    Console.WriteLine("Cant take out a negativ");

                    break;
                }

                if (TaUt > c.Balance) 
                {
                    Console.WriteLine("You cant take out more than you have");
                    break;
                }

                c.Balance = c.Balance - TaUt;

                break;
            
            }
        }

        public void VisaKonton()
        {
            Console.WriteLine("------ konton ------");
            foreach (KontoBasen Item in KONTOBAS)
            {               
                Console.WriteLine($"{Item.Name} : {Item.Valuta} : {Item.Balance} : {Item.NOTUSERID}");
            }
        }


        public void creatNewKonto(KontoBasen konto)
        {
            KONTOBAS.Add(konto);
        }



        public void transferToDifAccount()
        {

            while (true)
            {

                VisaKonton();

                Console.WriteLine("from what acount do you want to take from?");

                int val = int.Parse(Console.ReadLine());

                Console.WriteLine("how much do you want to take");
                decimal TaUt = decimal.Parse(Console.ReadLine());

                KontoBasen c = KONTOBAS[val];

                Console.WriteLine("Too which accout?");

                int val2 = int.Parse(Console.ReadLine());

                KontoBasen d = KONTOBAS[val2];

                int saftyStop = KONTOBAS.Count - 1;


                if (val2 < 0 || val2 > saftyStop) 
                {
                    break;                
                }

                if (val < 0 || val > saftyStop)
                {
                    break;
                }

                if (TaUt < 0)
                {
                    Console.WriteLine("Cant take out a negativ");
                    break;
                }

                if (TaUt > c.Balance)
                {
                    Console.WriteLine("You cant take out more than you have");
                    break;
                }

                c.Balance = c.Balance - TaUt;

                d.Balance = d.Balance + TaUt;

                break;

            }
        }

        
        public void transferToDifAccountWithDifCurrensy()
        {

            while (true)
            {

                VisaKonton();

                Console.WriteLine("from what acount do you want to take from?");

                int val = int.Parse(Console.ReadLine());

                Console.WriteLine("how much do you want to take");
                decimal TaUt = decimal.Parse(Console.ReadLine());

                KontoBasen c = KONTOBAS[val];


                Console.WriteLine("Too which accout?");

                int val2 = int.Parse(Console.ReadLine());

                KontoBasen d = KONTOBAS[val2];

                

                int saftyStop = KONTOBAS.Count - 1;

                if (d.NOTUSERID != 0) 
                {
                    Console.WriteLine("Notv youre acount");
                    break;
                
                
                }


                if (val2 < 0 || val2 > saftyStop)
                {
                    break;
                }

                if (val < 0 || val > saftyStop)
                {
                    break;
                }

                if (TaUt < 0)
                {
                    Console.WriteLine("Cant take out a negativ");
                    break;
                }

                if (TaUt > c.Balance)
                {

                    Console.WriteLine("You cant take out more than you have");
                    break;
                }

                if (c.Valuta != d.Valuta) 
                {
                    if (c.Valuta == 0  && d.Valuta == 1)
                    {

                        c.Balance = c.Balance - TaUt;


                        TaUt = TaUt * 10;

                        d.Balance = d.Balance + TaUt;

                    }
                }

                break;

            }
        }
    }
}
