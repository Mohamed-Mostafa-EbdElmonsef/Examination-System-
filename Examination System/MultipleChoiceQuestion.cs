using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Examination_System
{
    internal class MultipleChoiceQuestion : Question
    {
      
        public string[] Choices { get; set; }
        public string[] CorrectAnswer { get; set; }
        
        public override bool CheckAnswer()
        {
            Console.Write("Select your answers seperated by comma(,) : ");
            string answer = Console.ReadLine();
            string[] arr;
            arr = answer.Split(",");

            if (arr == CorrectAnswer)
            {
              
                
                return true;
                
            }
            
           return false;

        }

        public override void Display(int question_number)
        {

            Console.WriteLine($"{question_number}- {Header} {Marks} ");
            for (int i = 0; i < Choices.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Choices[i]}");
            }
        }

       
    }
}
