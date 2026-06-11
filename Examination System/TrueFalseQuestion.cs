using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Examination_System
{
    internal class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }
        public int Score { get; set; }

      

        public override void Display(int question_number)
        {

            Console.WriteLine($"{question_number}- {Header} {Marks}");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");

        }

     

        public override bool CheckAnswer()
        {
            Console.Write("Your answer is (true/false) : ");
            bool answer = Convert.ToBoolean(Console.ReadLine().ToLower());


            if (answer == CorrectAnswer)
            {
                return true;
            }
            return false;



        }

       





      
    }
}
