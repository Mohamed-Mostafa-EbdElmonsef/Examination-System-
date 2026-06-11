using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    internal class ChooseOneQuestion : Question
    {
        //public ChooseOneQuestion(string header = null, int marks=0, Levels level=Levels.none, string[] choices = null, string correctAnswer =""):base (header,marks,level)
        //{
        //    Choices = choices;
        //    CorrectAnswer = correctAnswer;
        //}

        public string[] Choices { get; set; }
        public string CorrectAnswer { get; set; }


        public override void Display(int question_number)
        {
            Console.WriteLine($"{question_number}- {Header} {Marks}");
            for (int i = 0; i < Choices.Length; i++)
            {
                Console.WriteLine($"{i+1}. {Choices[i]}");
            }

        }
        public override bool CheckAnswer()
        {
            Console.Write("Your answer is : ");
            string answer = Console.ReadLine();

            if (answer == CorrectAnswer)
            {
                return true;
                
            }
            return false;   
            
          
        }

       
    }
}
