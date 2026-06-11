using System.Transactions;

namespace Examination_System
{
    internal class Program
    {
        public static List<Question> QuestionsBank = new List<Question>();
        

        static void Main(string[] args)
        {
            int SelectedOption = 0;

            while (SelectedOption != 3)
            {

                Console.WriteLine(" 1) Doctor \n 2) Student \n 3) Exit");
                Console.Write("Choose the mode :");
                SelectedOption = Convert.ToInt32(Console.ReadLine());

                switch (SelectedOption)
                {
                    case 1:
                        DoctorMode();
                        break;
                    case 2:
                        StudentMode();
                        break;
                    case 3:
                        Console.WriteLine("Good Bye");
                        break;

                    default:
                        Console.WriteLine("Invalid Option ");
                        break;
                }
            }
        }

        public static void DoctorMode()
        {
            
            Console.Write("How many question ? ");
            int NumberOfQuestions = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < NumberOfQuestions; i++)
            {
                Console.WriteLine("Select the type of question: 1- True/False , 2- Choose One , 3- Multiple Choice)");
                int SelectedOption = Convert.ToInt32(Console.ReadLine());
                switch (SelectedOption)
                {
                    case 1:

                        TrueFalseQuestion q = new TrueFalseQuestion();
                        Console.WriteLine("Enter level 1- Easy 2- Medium 3- Hard");
                        string choice = Console.ReadLine().ToLower();
                        Levels SelctedChoice = (Levels)Enum.Parse(typeof(Levels), choice);
                        q.Level = SelctedChoice;
                        Console.Write("Enter question header : ");
                        q.Header = Console.ReadLine();
                        Console.Write("Enter marks of the question : ");
                        q.Marks = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter correct answer : ");
                        q.CorrectAnswer = Convert.ToBoolean(Console.ReadLine());
                        QuestionsBank.Add(q);
                        break;

                    case 2:

                        ChooseOneQuestion q1 = new ChooseOneQuestion();
                        Console.WriteLine("Enter level 1- Easy 2- Medium 3- Hard");
                        string choice1 = Console.ReadLine().ToLower();
                        Levels SelctedChoice1 = (Levels)Enum.Parse(typeof(Levels), choice1);
                        q1.Level = SelctedChoice1;
                        Console.Write("Enter question header : ");
                        q1.Header = Console.ReadLine();
                        Console.Write("Enter marks of the question : ");
                        q1.Marks = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter choices ");
                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write($"choice {j+1}# : ");
                            q1.Choices[j] = Console.ReadLine();

                        }
                        Console.Write("Enter correct answer : ");
                        q1.CorrectAnswer = Console.ReadLine();
                        QuestionsBank.Add(q1);

                        break;
                    case 3:
                        MultipleChoiceQuestion q2 = new MultipleChoiceQuestion();
                        Console.WriteLine("Enter level 1- Easy 2- Medium 3- Hard");
                        string choice2 = Console.ReadLine().ToLower();
                        Levels SelctedChoice2 = (Levels)Enum.Parse(typeof(Levels), choice2);
                        q2.Level = SelctedChoice2;
                        Console.Write("Enter question header : ");
                        q2.Header = Console.ReadLine();
                        Console.Write("Enter marks of the question : ");
                        q2.Marks = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Enter choices ");
                        for (int j = 0; j < 4; j++)
                        {
                            Console.Write($"choice {j + 1}# : ");
                            q2.Choices[j] = Console.ReadLine();

                        }

                        Console.Write("Enter correct answer(s) : ");
                        q2.CorrectAnswer = Console.ReadLine().Split(",");
                        
                        QuestionsBank.Add(q2);
                        break;
                    default:
                        Console.WriteLine("Invaild Option !! ");
                        
                        break;
                }
            }
        }

        public static void StudentMode()
        {
            Console.Write("Choose exam type 1) Practical , 2) Final : ");
            int type = Convert.ToInt32(Console.ReadLine());
            Console.Write("Choose level   1) Easy, 2) Medium, 3) Hard) :");
            int level =Convert.ToInt32(Console.ReadLine()) ;

            Levels ChosenLevel = (Levels)level;

            List<Question> LevelQuestion = new List<Question>();
            for (int i = 0; i < QuestionsBank.Count; i++)
            {
                if (QuestionsBank[i].Level == ChosenLevel)
                {
                    LevelQuestion.Add(QuestionsBank[i]);
                }

            }

            switch (type)
            { 
                case 1:
                    Console.WriteLine("Exam Started ------------- ");
                    int total;

                    total = (LevelQuestion.Count + 1) / 2;

                    int earned = 0, maxMarks = 0;

                    for (int i = 0; i < total; i++)

                    {

                        LevelQuestion[i].Display(i + 1);
                        maxMarks += LevelQuestion[i].Marks;

                        if (LevelQuestion[i].CheckAnswer())
                        {
                            earned += LevelQuestion[i].Marks;
                            
                        }
                       


                    }
                    Console.WriteLine($"Your Result is : {earned} / {maxMarks}");


                    break;

                case 2 :
                    total = LevelQuestion.Count;
                    int earned2 = 0, maxMarks2 = 0;
                    for (int i = 0; i < total; i++)

                    {

                        LevelQuestion[i].Display(i + 1);

                        maxMarks2 += LevelQuestion[i].Marks;
                        if (LevelQuestion[i].CheckAnswer())
                        {
                            earned2 += LevelQuestion[i].Marks;
                        }


                    }
                    Console.WriteLine($"Your Result is : {earned2} / {maxMarks2}");

                    break;
            }


        }
    }
}
