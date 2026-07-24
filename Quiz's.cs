namespace ConsoleApp2;


class Quiz
{
    public List<Question> questions { get; set; }

    public void StartQuiz(string subject,string login,List<User> users)
    {
        Random random = new Random();

        List<Question> randomQuestions = questions
            .OrderBy(q => random.Next())
            .Take(20)
            .ToList();

        int score = 0;

        foreach (Question question in randomQuestions)
        {
            Console.Clear();

            Console.WriteLine(question.Text);
            Console.WriteLine();

            for (int i = 0; i < question.Answers.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {question.Answers[i]}");
            }

            int answer;

            while (true)
            {
                Console.Write("\nYour answer (1-4): ");

                if (int.TryParse(Console.ReadLine(), out answer) &&
                    answer >= 1 && answer <= 4)
                {
                    break;
                }

                Console.WriteLine("Invalid input! Enter a number from 1 to 4.");
            }

            if (answer == question.CorrectAnswer)
            {
                Console.WriteLine("\nCorrect!");
                score++;
            }
            else
            {
                Console.WriteLine("\nWrong!");
                Console.WriteLine($"Correct answer: {question.Answers[question.CorrectAnswer-1]}");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        FileManager.SaveScore(login,subject, score);
        
        Console.Clear();
        Console.WriteLine("==================================");
        Console.WriteLine("|          QUIZ FINISHED         |");
        Console.WriteLine("==================================");
        Console.WriteLine($"Correct answers: {score}");
        Console.WriteLine($"Wrong answers:   {20 - score}");
        Console.WriteLine($"Final score:     {score}/20");
        Console.WriteLine("==================================");
        
        User currentUser = users.FirstOrDefault(u => u.Login == login);

        if (currentUser != null && score > currentUser.BestScore)
        {
            currentUser.BestScore = score;
            FileManager.Save(users);
        }
        
    }
}

class UserQuiz
{
    private string name;

    public List<Question> Questions { get; set; } = new();

    public UserQuiz()
    {
        name = string.Empty;
    }

    public UserQuiz(string name)
    {
        Name = name;
    }

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Quiz name cannot be empty.");

            name = value;
        }
    }

    public void AddQuestion()
    {
        Question question = new Question();

        Console.Write("Question: ");
        question.Text = Console.ReadLine();

        string[] answers = new string[4];

        for (int i = 0; i < 4; i++)
        {
            Console.Write($"Answer {i + 1}: ");
            answers[i] = Console.ReadLine();
        }

        question.Answers = answers;

        int correct;

        while (true)
        {
            Console.Write("Correct answer (1-4): ");

            if (int.TryParse(Console.ReadLine(), out correct) && correct >= 1 && correct <= 4)
                break;

            Console.WriteLine("Invalid choice!");
        }

        question.CorrectAnswer = correct;

        Questions.Add(question);
    }

    public void ShowQuestions()
    {
        Console.WriteLine($"\nQuiz: {Name}");

        for (int i = 0; i < Questions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Questions[i].Text}");
        }
    }
    
    
}

class ScoreData
{
    public string Login { get; set; }
    public string Subject { get; set; }
    public int Score { get; set; }
}
