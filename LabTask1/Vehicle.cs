using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LabTask1
{
    public struct registrationDate
    {
        public int day;
        public int month;
        public int year;
    }

    public class Vehicle
    {
        private int id;
        private int price;
        private registrationDate regDate;

        // Default constructor
        public Vehicle()
        {
            id = 0;
            price = 0;
            regDate = new registrationDate();
        }

        // Parameterized constructor to fix CS1729
        public Vehicle(int id, int price, registrationDate regDate)
        {
            this.id = id;
            this.price = price;
            this.regDate = regDate;
        }

        public void Setid()
        {
            this.id = id;
        }

        public int Getid()
        {
            return id; 
        }

        public void Setprice()
        { 
            this.price = price;
        }

        public int Getprice()
        { 
            return price;
        }

        public void SetregDate()
        {
            this.price = price; 
        }

        public registrationDate GetregDate()
        {
            return regDate; 
        }



        public void ShowDetails()
        {
            Console.WriteLine("Vehicle ID: {0}", this.id);
            Console.WriteLine("Price: {0}", this.price);
            Console.WriteLine("Registration Date: {0}/{1}/{2}", this.regDate.day, this.regDate.month, regDate.year);
        }
        public void VehicleType()
        {
            if (price>=100000 && price<=500000)
                {
                Console.WriteLine("General.");
            }
            else if (price>=500001 && price<=3000000)
            {
                Console.WriteLine("Mid-Range ");
            }
            else if(price>=3000001)
            {
                Console.WriteLine("Luxury");
            }
            else
            {
                Console.WriteLine("Undefined");
            }
        }


    }
}
