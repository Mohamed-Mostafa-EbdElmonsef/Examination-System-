using System;
using System.Collections.Generic;
using System.Text;

namespace Examination_System
{
    public enum  Levels 
    {
        none,
        Easy,
        Medium,
        Hard

    }
   
  

    internal abstract class Question
    {
        //public Question(string header , int marks , Levels level )
        //{
        //    Header = header;
        //    Marks = marks;
        //    Level = level;
        //}

        public string Header { get; set; }
        public int Marks { get; set; }
        public Levels Level { get; set; }
        

        public abstract void Display(int question_number);

        
        public abstract bool CheckAnswer();
        

    }
}
