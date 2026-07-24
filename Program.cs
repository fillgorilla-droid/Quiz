using System.Globalization;
using Serilog;
using ConsoleApp2;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate:
        "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{Exception}\n"
    )
    .CreateLogger();

Log.Information("============Program Started============");

var users = FileManager.Load();
User user = new User();
bool isDone = true;
while (isDone)
{
    Menu.MainMenu();
    
    int choice = default;

    while (true)
    {
        Console.Write("Enter the choice: ");

        if (int.TryParse(Console.ReadLine(), out choice))
        {
            break;
        }
        Log.Error("Invalid choice");
        Console.WriteLine("Error! Try again");
    }
    
    switch (choice)
    { 
        case (int)MenuRegistrationChoices.Registration:
            try
            {
                Log.Information("=================Register user=================");
                Console.Write("Login: ");
                user.Login = Console.ReadLine();
                
                if (users.Any(u => u.Login == user.Login))
                {
                    Log.Warning("Registration failed. Login {Login} already exists", user.Login);
                    Console.WriteLine("This login already exists");
                    break;
                }

                Console.Write("Password: ");
                user.Password = Console.ReadLine();

                Console.Write("Birth date: ");
                user.BirthDate = Console.ReadLine();
                
                User.Register(users, user.Login, user.Password,user.BirthDate);
                Log.Information("User {Login} registered successfully", user.Login);
                FileManager.Save(users);
                isDone = false;
                break;
            }
            catch (Exception ex)
            {
                Log.Fatal($"~Critical  error:{ex}");
                Console.WriteLine(ex.Message);
                Console.WriteLine("Try again\n");
            }

            break;
        
        case (int)MenuRegistrationChoices.SignIn:
            try
            {
                Log.Information("=================Sign In=================");
                Console.Write("Login: ");
                user.Login = Console.ReadLine();
                Log.Information("User tries to sign in: {Login}", user.Login);

                Console.Write("Password: ");
                user.Password = Console.ReadLine();

                Console.Write("Birth date: ");
                user.BirthDate = Console.ReadLine();

                User loggedUser = User.SignIn(users, user.Login, user.Password);

                if (loggedUser != null)
                {
                    user = loggedUser;

                    Log.Information("User {Login} signed in successfully", user.Login);

                    isDone = false;
                }
                else
                {
                    Console.WriteLine("Wrong login or password!");
                    Log.Warning("Failed login attempt: {Login}", user.Login);
                }
                break;
            }
            catch (Exception ex)
            {
                Log.Fatal("~Critical  error:{ex}");
                Console.WriteLine(ex.Message);
                Console.WriteLine("Try again\n");
            }

            break;
            
        case (int)MenuRegistrationChoices.Exit:
            Log.Information("==============EXIT==============");
            Console.WriteLine("===================\nGOODBYE\n===================");
            break;
        
        default:
            Log.Error($"~Invalid choice:{choice}");
            Console.WriteLine("Invalid choice");
            break;
    }
}
bool isDoneQuiz = true;

while (isDoneQuiz)
{
    Menu.UserMenu();
    
    int choice = default;

    while (true)
    {
        Console.Write("Enter the choice: ");

        if (int.TryParse(Console.ReadLine(), out choice))
        {
            break;
        }
        Log.Error("Invalid choice");
        Console.WriteLine("Error! Try again");
    }

    switch (choice)
    {
        case (int)MenuGameChoices.StartQuiz:
            Log.Information("User opened quiz menu");

            Console.WriteLine("Choose quiz:");
            Log.Information("Quiz menu choice: {Choice}", choice);
            Console.WriteLine("1. Math\n 2. History\n3. Biology\n4. Python\n5. Football\n6. Random\n7. Exit");
            int quizChoice = default;

            while (true)
            {
                Console.Write("Enter the choice: ");

                if (int.TryParse(Console.ReadLine(), out quizChoice))
                {
                    break;
                }
                Log.Error("Invalid choice");

                Console.WriteLine("Error! Try again");
            } 
            
            switch (quizChoice)
            {
                case (int)MenuQuizChoices.Math:
                    Log.Information("Math quiz started");

                    Quiz mathQuiz = new Quiz();

                    mathQuiz.questions = MathQuestions.Questions;

                    mathQuiz.StartQuiz("Math",user.Login,users);
                    Log.Information("Math quiz finished");
                    break;


                case (int)MenuQuizChoices.History:

                    Quiz historyQuiz = new Quiz();
                    
                    historyQuiz.questions = HistoryQuestions.Questions;
                    
                    Log.Information("History quiz started");

                    historyQuiz.StartQuiz("History",user.Login,users);

                    Log.Information("History quiz finished");

                    break;


                case (int)MenuQuizChoices.Biology:

                    Quiz biologyQuiz = new Quiz();
                    
                    biologyQuiz.questions = Biology.Questions;
                    
                    Log.Information("Biology quiz started");

                    biologyQuiz.StartQuiz("Biology",user.Login,users);

                    Log.Information("Biology quiz finished");

                    break;


                case (int)MenuQuizChoices.Python:

                    Quiz pythonQuiz = new Quiz();

                    pythonQuiz.questions = PythonQuiz.Questions;
                    
                    Log.Information("Python quiz started");

                    pythonQuiz.StartQuiz("Python",user.Login,users);

                    Log.Information("Python quiz finished");

                    break;
                
                case (int)MenuQuizChoices.Football:
                    Quiz footballQuiz = new Quiz();

                    footballQuiz.questions = FootballQuiz.Questions;
                    
                    Log.Information("Football quiz started");

                    footballQuiz.StartQuiz("Football",user.Login,users);

                    Log.Information("Football quiz finished");

                    break;
                
                case (int)MenuQuizChoices.Random:

                    Log.Information("===================Random quiz started===================");

                    Quiz randomQuiz = new Quiz();

                    randomQuiz.questions = new List<Question>();


                    foreach (Question q in MathQuestions.Questions)
                    {
                        randomQuiz.questions.Add(q);
                    }


                    foreach (Question q in HistoryQuestions.Questions)
                    {
                        randomQuiz.questions.Add(q);
                    }


                    foreach (Question q in Biology.Questions)
                    {
                        randomQuiz.questions.Add(q);
                    }


                    foreach (Question q in PythonQuiz.Questions)
                    {
                        randomQuiz.questions.Add(q);
                    }


                    foreach (Question q in FootballQuiz.Questions)
                    {
                        randomQuiz.questions.Add(q);
                    }


                    randomQuiz.questions = randomQuiz.questions
                        .OrderBy(x => Random.Shared.Next())
                        .Take(20)
                        .ToList();


                    randomQuiz.StartQuiz("Random", user.Login, users);

                    Log.Information("Random quiz finished");

                    break;

                case (int)MenuQuizChoices.Exit:
                    isDoneQuiz = false;
                    break;


                default:
                    Log.Error("=======================INVALID CHOICE===========================");
                    Console.WriteLine("Invalid quiz choice");

                    break;
            }

            break;


        case (int)MenuGameChoices.Results:
            Log.Information("===============RESULTS===============");
            Console.WriteLine("Results:");

            List<ScoreData> scores = FileManager.LoadScores();
            
            var userScores = scores
                .Where(s => s.Login == user.Login)
                .ToList();

            foreach (var score in userScores)
            {
                Console.WriteLine(
                    $"Subject: {score.Subject} | Score: {score.Score}/20"
                );
            }
            
            Log.Information("=================RESULTS CASE ENDED====================");

            break;

        case (int)MenuGameChoices.Top20:
            
            Console.WriteLine("Choose subject:");
            Console.WriteLine("1. Math\n2. History\n3. Biology\n4. Python\n5. Football");

            int subjectChoice = default;

            while (true)
            {
                Console.Write("Enter choice: ");

                if (int.TryParse(Console.ReadLine(), out subjectChoice) && subjectChoice >= 1 && subjectChoice <= 5)
                {
                    break;
                }

                Console.WriteLine("Invalid choice!");
            }

            string subject = "";

            switch (subjectChoice)
            {
                case 1:
                    subject = "Math";
                    break;

                case 2:
                    subject = "History";
                    break;

                case 3:
                    subject = "Biology";
                    break;

                case 4:
                    subject = "Python";
                    break;

                case 5:
                    subject = "Football";
                    break;

                default:
                    Console.WriteLine("invalid choice!");
                    return;
            }

            List<ScoreData> Score = FileManager.LoadScores();

            var top20 = Score
                .Where(s => s.Subject == subject)
                .GroupBy(s => s.Login)
                .Select(g => g.OrderByDescending(x => x.Score).First())
                .OrderByDescending(s => s.Score)
                .Take(20)
                .ToList();

            Console.Clear();

            Console.WriteLine($"===== TOP 20 ({subject}) =====");

            int place = 1;

            foreach (var player in top20)
            {
                Console.WriteLine($"{place}. {player.Login} - {player.Score}/20");
                place++;
            }

            if (top20.Count == 0)
            {
                Console.WriteLine("No results yet.");
            }

            break;


        case (int)MenuGameChoices.Change_Settings:

            Console.WriteLine("===== Settings =====\n1. Change password 2. Change birth date 3. Show profile 4. Delete account 0. Back");

            int settingsChoice = default;

            while (true)
            {
                Console.Write("Choose: ");

                if (int.TryParse(Console.ReadLine(), out settingsChoice))
                    break;

                Console.WriteLine("Invalid choice");
            }
            
            switch(settingsChoice)
            {
                case 1:
                    Console.Write("New password: ");
                    string newPassword = Console.ReadLine();

                    try
                    {
                        user.Password = newPassword;

                        FileManager.Save(users);

                        Console.WriteLine("Password changed successfully!");
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    break;

                case 2:
                    Console.Write("New birth date (dd.MM.yyyy): ");
                    string newDate = Console.ReadLine();

                    try
                    {
                        user.BirthDate = newDate;

                        FileManager.Save(users);

                        Console.WriteLine("Birth date changed successfully!");
                    }
                    catch(Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    break;


                case 3:

                    Console.WriteLine("=====Profile=====");

                    Console.WriteLine($"\nLogin: {user.Login}");
                    Console.WriteLine($"Birth date: {user.BirthDate}");
                    Console.WriteLine($"Best score: {user.BestScore}\n");

                    break;


                case 4:
                    Console.WriteLine("1- yes\n2- no");
                    
                    int answer = default;
                    
                    while (true)
                    {
                        Console.Write("Are you sure? (yes/no): ");

                        if (int.TryParse(Console.ReadLine(), out answer))
                            break;

                        Console.WriteLine("Invalid choice");
                    }
                    
                    if(answer == 1)
                    {
                        FileManager.Delete(user.Login);
                        FileManager.Delete(user.Password);
                        FileManager.Delete(user.BirthDate);

                        Console.WriteLine("Account deleted!");

                        isDoneQuiz = false;
                    }

                    break;


                case 0:
                    break;


                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }


            break;
                
        case (int)MenuGameChoices.Color_text:
            Log.Information("==================COLOR TEXT======================");
            Console.WriteLine(
                @"========== Text Color ==========
                0  - Black
                1  - DarkBlue
                2  - DarkGreen
                3  - DarkCyan
                4  - DarkRed
                5  - DarkMagenta
                6  - DarkYellow
                7  - Gray
                8  - DarkGray
                9  - Blue
                10 - Green
                11 - Cyan
                12 - Red
                13 - Magenta
                14 - Yellow
                15 - White
                16 - Reset
                ===============================");
            int choiceColor = int.Parse(Console.ReadLine());

            Console.ForegroundColor = (ConsoleColor)choiceColor;
            
            while (true)
            {
                Console.Write("Choose color: ");

                if (int.TryParse(Console.ReadLine(), out choiceColor) &&
                    choiceColor >= 0 &&
                    choiceColor <= 16)
                    break;

                Console.WriteLine("Invalid choice!");
            }

            if (choiceColor == 16)
            {
                Log.Information("====================RESET COLOR========================");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = (ConsoleColor)choiceColor;
                Console.Clear();
            }

            break;
        
        case (int)MenuGameChoices.Color_background:
            Log.Information("==================COLOR BACKGOROUND====================");
            Console.WriteLine(
                @"========== Background Color ==========
                0  - Black
                1  - DarkBlue
                2  - DarkGreen
                3  - DarkCyan
                4  - DarkRed
                5  - DarkMagenta
                6  - DarkYellow
                7  - Gray
                8  - DarkGray
                9  - Blue
                10 - Green
                11 - Cyan
                12 - Red
                13 - Magenta
                14 - Yellow
                15 - White
                16 - Reset
                ===============================");

            int choiceBackgroundColor;

            while (true)
            {
                Console.Write("Choose color: ");

                if (int.TryParse(Console.ReadLine(), out choiceBackgroundColor) && choiceBackgroundColor >= 0 && choiceBackgroundColor <= 16)
                    break;

                Console.WriteLine("Invalid choice!");
            }

            if (choiceBackgroundColor == 16)
            {
                Log.Information("====================RESET COLOR========================");
                Console.ResetColor();
            }
            else
            {
                Console.BackgroundColor = (ConsoleColor)choiceBackgroundColor;
                Console.Clear();
            }

            break;
        
        case (int)MenuGameChoices.MyQuiz:
            Console.WriteLine("========================\nQUIZ CREATOR\n========================\n\n1. Creat quiz\n2. Show quiz\n3. Delete quiz\n4. Exit");
            Log.Information("=================MY QUIZ=======================");
            int MyQuizChoice = default;

            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out MyQuizChoice))
                {
                    break;
                }
            }
            switch (MyQuizChoice)
            {
                case 1:
                    Log.Information("===================CREAT QUIZ===================");
                    UserQuiz quiz = new UserQuiz();
                    Console.Write("Quiz name: ");
                    quiz.Name = Console.ReadLine();

                    for (int i = 1; i <= 20; i++)
                    {
                        Console.WriteLine($"{i}/20");
                        quiz.AddQuestion();
                    }
                    FileManager.SaveQuiz(quiz);
                    
                    Log.Information("Created quiz successfully!");
                    
                    break;
                
                case 2:
                    Log.Information("======================SHOW QUIZ===================");
                    Console.Write("Enter the quiz's name: ");
                    string name = Console.ReadLine();

                    UserQuiz loadQuiz = FileManager.LoadQuiz(name);

                    if (loadQuiz == null)
                    {
                        Console.WriteLine("Quiz not found!");
                        break;
                    }

                    Console.WriteLine($"\nTitle: {loadQuiz.Name}");

                    for (int i = 0; i < loadQuiz.Questions.Count; i++)
                    {
                        Console.WriteLine($"\nQuestion {i + 1}: {loadQuiz.Questions[i].Text}");

                        for (int j = 0; j < 4; j++)
                        {
                            Console.WriteLine($"{j + 1}. {loadQuiz.Questions[i].Answers[j]}");
                        }

                        Console.WriteLine($"Correct answer: {loadQuiz.Questions[i].CorrectAnswer}");
                    }

                    Log.Information("Quiz loaded!");
                    break;
                
                case 3:
                    Log.Information("=====================DELETR GUIZ===================");
                    Console.Write("Enter the quiz's: ");
                    string name_q = Console.ReadLine();

                    FileManager.DeleteQuiz(name_q);
                    
                    Log.Information("Quiz deleted!");
                    break;
                
                case 4:
                    break;
                
                default:
                    Console.WriteLine("Invalid choice!");
                    Log.Information("Invalid choice!");
                    break;
            }
            

            break;
        case (int)MenuGameChoices.Exit:
            Log.Information("============Program Finished============");
            Console.WriteLine("Goodbye");

            isDoneQuiz = false;

            break;
        
        default:
            Log.Warning("Invalid choice: {Choice}", choice);
            Console.WriteLine("Invalid choice");

            break;
    }
}

Log.CloseAndFlush();
