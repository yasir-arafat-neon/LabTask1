using System;

namespace LabTask1
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            registrationDate d2;
            d2.day = 1;
            d2.month = 12;
            d2.year = 2002;

            
            Vehicle v1 = new Vehicle();
            v1.ShowDetails();
            v1.VehicleType();

            Console.WriteLine();

         
            Vehicle v2 = new Vehicle(2002, 100000, d2);
            v2.ShowDetails();
            v2.VehicleType();

            Console.ReadLine();
        }
    }
}
