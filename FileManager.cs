namespace ConsoleApp2;
using System.Text.Json;


class FileManager
{
    private const string FileName = "Users.json";
    private const string ScoreFile = "Score2.json";
    
    public static void Save(List<User> users)
    {
        string json = JsonSerializer.Serialize(users, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(FileName, json);
    }
    
    public static void SaveQuiz(UserQuiz quiz)
    {
        if (!Directory.Exists("Quizzes"))
        {
            Directory.CreateDirectory("Quizzes");
        }

        string json = JsonSerializer.Serialize(quiz, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText($"Quizzes/{quiz.Name}.json", json);
    }

    public static void SaveScore(string login,string subject, int score)
    {
        List<ScoreData> scores = LoadScores();


        scores.Add(new ScoreData()
        {
            Login = login,
            Subject = subject,
            Score = score
        });


        string json = JsonSerializer.Serialize(scores, new JsonSerializerOptions
        {
            WriteIndented = true
        });


        File.WriteAllText(ScoreFile, json);
    }

    public static List<User> Load()
    {
        if (!File.Exists(FileName))
            return new List<User>();

        string json = File.ReadAllText(FileName);

        List<User> users = JsonSerializer.Deserialize<List<User>>(json);

        return users ?? new List<User>();
    }
    
    public static List<ScoreData> LoadScores()
    {
        if (!File.Exists(ScoreFile))
            return new List<ScoreData>();

        string json = File.ReadAllText(ScoreFile);

        try
        {
            return JsonSerializer.Deserialize<List<ScoreData>>(json)
                   ?? new List<ScoreData>();
        }
        catch
        {
            return new List<ScoreData>();
        }
    }
    
    public static void Delete(string login)
    {
        List<User> users = Load();
        
        User user = users.FirstOrDefault(x => x.Login == login);

        if (user != null)
        {
            users.Remove(user);
        }

        Save(users);
    }
    
    public static UserQuiz LoadQuiz(string name)
    {
        string path = $"Quizzes/{name}.json";

        if (!File.Exists(path))
            return null;

        string json = File.ReadAllText(path);

        return JsonSerializer.Deserialize<UserQuiz>(json);
    }
    
    public static void DeleteQuiz(string name)
    {
        string path = $"Quizzes/{name}.json";

        if (File.Exists(path))
        {
            File.Delete(path);
            Console.WriteLine("Quiz deleted successfully!");
        }
        else
        {
            Console.WriteLine("Quiz not found.");
        }
    }
}