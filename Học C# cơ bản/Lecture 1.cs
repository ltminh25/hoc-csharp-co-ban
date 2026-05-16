using System;

namespace Lecture_1 { 
    
    class mainProgram
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World");
            Car myCar = new Car();
            Console.WriteLine($"myCar name1: {myCar.irName}");
            myCar.irName = "car2";
            Console.WriteLine($"myCar name2: {myCar.irName}");
            Console.WriteLine($"myCar price1: {myCar.irPrice}");
            myCar.irPrice = 500;
            Console.WriteLine($"myCar price2: {myCar.irPrice}");
        }

        public class Car
        {
            private string name = "Car1";
            private double price;

            public string irName
            {
                get
                {
                    return name;
                }
                set
                {
                    name = value;
                }
            }

            public double irPrice
            {
                get
                {
                    if(price < 2000)
                    {
                        return 1500;
                    }
                    return price;
                }
                set
                {
                    price = value * 10;
                    if(price > 4000)
                    {
                        price = 2000;
                    }
                }
            }
        }
    }
}