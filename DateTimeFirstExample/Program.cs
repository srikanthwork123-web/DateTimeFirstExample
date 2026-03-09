using System;

namespace DateTimeFirstExample
{
    class Program
    {
        static void Main()
        {//DateTime is one of the Datatype.it will store the date and time.
            DateTime todayDate= DateTime.Now;//you can get today date in c# program.
            Console.WriteLine(todayDate);
            //set value To datetime. and convert th string Date to datetime.
            DateTime d = Convert.ToDateTime("2/10/2016 5:30 PM");

            //get value
            Console.WriteLine(d);

            Console.ReadKey();
        }
    }
}


