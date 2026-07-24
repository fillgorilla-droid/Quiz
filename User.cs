using System.Globalization;

namespace ConsoleApp2;


class User
{
    private string login;
    private string password;
    private string birthDate;
    private int bestScore { get; set; }

    public int BestScore
    {
        get => bestScore;
        set
        {
            if (value > 0) bestScore = value;
        }
    }

    public string Login
    {
        get => login;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Login cannot be empty");

            if (value.Length < 4)
                throw new ArgumentException("Login must have at least 4 characters");

            if (value.Contains(" "))
                throw new ArgumentException("Login cannot contain spaces");

            login = value;
        }
    }

    public string Password
    {
        get => password;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Password cannot be empty");

            if (value.Length < 6)
                throw new ArgumentException("Password must have at least 6 characters");

            password = value;
        }
    }

    public string BirthDate
    {
        get => birthDate;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Birth date cannot be empty");

            if (!DateTime.TryParseExact(
                    value,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture, // <=эту часть  сделал с чатгпт без него никак не получалось прошу понять и простить
                    DateTimeStyles.None,
                    out DateTime date))
            {
                throw new ArgumentException("Date must be in format dd.MM.yyyy");
            }

            if (date.Year < 1909)
                throw new ArgumentException("Year cannot be less than 1909");

            if (date > DateTime.Now)
                throw new ArgumentException("Birth date cannot be in the future");

            birthDate = value;
        }
    }

    public User()
    {
    }

    public User(string login, string password, string birthDate)
    {
        Login = login;
        Password = password;
        BirthDate = birthDate;
    }

    public static void Register(List<User> users, string login, string password, string birthDate)
    {
        foreach (var user in users)
        {
            if (user.Login == login)
                throw new ArgumentException("This login already exists");
        }

        users.Add(new User(login, password, birthDate));
    }
    
    public static User SignIn(List<User> users, string login, string password)
    {
        foreach (var user in users)
        {
            if (user.CheckUser(login, password))
            {
                return user;
            }
        }

        return null;
    }

    public static void ShowAllUsers(List<User> users)
    {
        foreach (var user in users)
        {
            Console.WriteLine($"Login: {user.Login}, Password: {user.Password}, BirthDate: {user.BirthDate}\n");
        }
    }

    public bool CheckUser(string login, string password)
    {
        return Login == login && Password == password;
    }
     
}

