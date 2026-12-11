//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Byte_Squad_Bank.Modules
//{
//    public class TimeManagement
//    {
//        public string LastRunFile = "LastRun.txt";

//        public DateTime LoadRun()
//        {
//            try
//            {
//                if (!File.Exists(LastRunFile))
//                {
//                    return DateTime.Now;
//                }

//                string LastRunText = File.ReadAllText(LastRunFile);
//                return DateTime.Parse(LastRunText);
//            }
//            catch (Exception) { return DateTime.Now; }
//        }

//        public void SaveRun(DateTime currentTime)
//        {
//            File.WriteAllText(LastRunFile, currentTime.ToString());
//        }
//    }
//}
