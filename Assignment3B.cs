using System;
using System.Linq.Expressions;

namespace Assignment3B
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the first number:");
            int firstnumber = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the second number");
            int secondnumber = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine ("Choose 1 for addition, 2 for subtraction, 3 for multiplicaiton, 4 for division, and 5 for modulo operator");
           int Symbol = Convert.ToInt32(Console.ReadLine());
            
            switch (Symbol){

                case 1:

                    Console.WriteLine(firstnumber + secondnumber);
                        break;


                case 2:


                    Console.WriteLine(firstnumber - secondnumber);
                    break;

                case 3:

                    Console.WriteLine(firstnumber * secondnumber);

                    break;

                case 4:

                    Console.WriteLine(firstnumber / secondnumber);

                    break;

                case 5:

                    Console.WriteLine(firstnumber % secondnumber);
                        break;
            
            
            }

            
        }
               
        
    }

}
   
