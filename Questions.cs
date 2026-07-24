namespace ConsoleApp2;


class Question
{
    private string text;
    private string[] answers;
    private int correctAnswer;
    public Question(string text, string[] answers, int CorrectAnswer)
    {
        this.text = text;
        this.answers = answers;
        this.correctAnswer = CorrectAnswer;
    }
    
    public Question()
    {
        this.text = string.Empty;
        this.answers = Array.Empty<string>();
        this.correctAnswer = -1;
    }

    public string Text
    {
        get => text;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Question cannot be empty");

            text = value;
        }
    }

    public string?[] Answers
    {
        get => answers;
        set
        {
            if (value == null || value.Length != 4)
                throw new ArgumentException("Question must have exactly 4 answers");

            answers = value;
        }
    }

    public int CorrectAnswer
    {
        get => correctAnswer;
        set
        {
            if (value < 1 || value > 4)
                throw new ArgumentException("Correct answer must be from 0 to 3");

            correctAnswer = value;
        }
    }
}

class MathQuestions
{
    public static List<Question> Questions = new()
    {
        new Question
        {
            Text = "What is 15 * 6?",
            Answers = new[] { "80", "90", "100", "120" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Solve: x + 7 = 15",
            Answers = new[] { "6", "7", "8", "9" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the sum of angles in a triangle?",
            Answers = new[] { "90°", "180°", "270°", "360°" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the square of 12?",
            Answers = new[] { "124", "144", "122", "132" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Solve: 3x = 21",
            Answers = new[] { "5", "6", "7", "8" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the square root of 81?",
            Answers = new[] { "7", "8", "9", "10" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 25% of 200?",
            Answers = new[] { "25", "40", "50", "75" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Calculate: 5² + 3²",
            Answers = new[] { "28", "32", "34", "36" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "If x = 4, what is 2x²?",
            Answers = new[] { "16", "24", "32", "36" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "How many sides does a regular octagon have?",
            Answers = new[] { "6", "7", "8", "9" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: 2x - 4 = 10",
            Answers = new[] { "5", "6", "7", "8" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the area of a square with side length 5?",
            Answers = new[] { "10", "20", "25", "30" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 144 / 12?",
            Answers = new[] { "10", "11", "12", "14" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which number is prime?",
            Answers = new[] { "9", "15", "17", "21" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: x² = 49",
            Answers = new[] { "5", "6", "7", "8" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Calculate: (10 + 5) * 3",
            Answers = new[] { "30", "45", "50", "60" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the perimeter of a square with side length 8?",
            Answers = new[] { "16", "24", "32", "64" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: 4x + 8 = 20",
            Answers = new[] { "2", "3", "4", "5" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which number is a divisor of 36?",
            Answers = new[] { "5", "7", "9", "11" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 3³?",
            Answers = new[] { "9", "18", "27", "36" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 25% of 320?",
            Answers = new[] { "70", "75", "80", "85" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: 5x - 10 = 40",
            Answers = new[] { "8", "9", "10", "12" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 3/4 of 200?",
            Answers = new[] { "100", "125", "150", "175" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is √625?",
            Answers = new[] { "20", "25", "30", "35" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is 15²?",
            Answers = new[] { "215", "220", "225", "230" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: 2(x + 6) = 20",
            Answers = new[] { "2", "4", "6", "8" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is 12.5% of 80?",
            Answers = new[] { "8", "10", "12", "15" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which number is prime?",
            Answers = new[] { "21", "27", "29", "33" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the value of 2³ × 5?",
            Answers = new[] { "30", "35", "40", "45" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 7² - 13?",
            Answers = new[] { "34", "35", "36", "37" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: x / 4 = 9",
            Answers = new[] { "32", "34", "36", "40" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 18% of 250?",
            Answers = new[] { "40", "45", "50", "55" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "How many degrees are in the interior angles of a triangle?",
            Answers = new[] { "90", "180", "270", "360" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the perimeter of a rectangle with sides 12 and 8?",
            Answers = new[] { "20", "32", "40", "96" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 144% of 50?",
            Answers = new[] { "70", "72", "74", "75" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is (18 + 12) ÷ 5?",
            Answers = new[] { "5", "6", "7", "8" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Solve: 9x = 81",
            Answers = new[] { "7", "8", "9", "10" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which fraction is equal to 0.75?",
            Answers = new[] { "1/2", "2/3", "3/4", "4/5" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 17 × 12?",
            Answers = new[] { "194", "198", "204", "212" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 1000 ÷ 25?",
            Answers = new[] { "30", "35", "40", "45" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 11³?",
            Answers = new[] { "1210", "1301", "1331", "1341" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: 3x + 12 = 48",
            Answers = new[] { "10", "11", "12", "13" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 5² + 12²?",
            Answers = new[] { "144", "159", "169", "181" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 2⁵?",
            Answers = new[] { "16", "24", "32", "64" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "If a book costs $80 and is discounted by 15%, what is the new price?",
            Answers = new[] { "65", "66", "68", "70" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 40% of 250?",
            Answers = new[] { "90", "100", "110", "120" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Solve: 7x - 14 = 35",
            Answers = new[] { "5", "6", "7", "8" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 18²?",
            Answers = new[] { "324", "342", "328", "318" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is √484?",
            Answers = new[] { "20", "21", "22", "24" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which number is divisible by both 6 and 9?",
            Answers = new[] { "24", "36", "42", "54" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the area of a rectangle with sides 12 and 9?",
            Answers = new[] { "96", "108", "120", "132" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Solve: x² = 196",
            Answers = new[] { "12", "13", "14", "16" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 2/5 of 150?",
            Answers = new[] { "50", "55", "60", "65" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 125% of 80?",
            Answers = new[] { "90", "95", "100", "105" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 19 × 14?",
            Answers = new[] { "246", "256", "266", "276" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: 6(x - 2) = 48",
            Answers = new[] { "8", "9", "10", "11" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the perimeter of a rectangle with sides 15 and 9?",
            Answers = new[] { "42", "46", "48", "50" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 15% of 360?",
            Answers = new[] { "48", "52", "54", "56" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which fraction is equivalent to 0.2?",
            Answers = new[] { "1/3", "1/4", "1/5", "2/5" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 13³?",
            Answers = new[] { "2028", "2197", "2301", "2400" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Solve: 9 + 3x = 36",
            Answers = new[] { "7", "8", "9", "10" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 75% of 240?",
            Answers = new[] { "160", "170", "180", "190" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "How many diagonals does a hexagon have?",
            Answers = new[] { "6", "7", "8", "9" },
            CorrectAnswer = 4
        },

        new Question
        {
            Text = "What is (14 + 22) × 2?",
            Answers = new[] { "68", "70", "72", "74" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 144 ÷ 0.5?",
            Answers = new[] { "72", "144", "288", "300" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Solve: 5x + 15 = 90",
            Answers = new[] { "12", "14", "15", "16" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the cube root of 512?",
            Answers = new[] { "6", "7", "8", "9" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "A train travels 80 km/h for 3 hours. How far does it travel?",
            Answers = new[] { "220 km", "230 km", "240 km", "250 km" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is 9 × 19?",
            Answers = new[] { "161", "171", "181", "191" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is 6² + 8²?",
            Answers = new[] { "90", "95", "100", "110" },
            CorrectAnswer = 3
        },
    };
}

class HistoryQuestions
{
    public static List<Question> Questions = new()
    {
        new Question
        {
            Text = "Who discovered America in 1492?",
            Answers = new[] { "Christopher Columbus", "Marco Polo", "James Cook", "Ferdinand Magellan" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "In which year did World War II begin?",
            Answers = new[] { "1914", "1939", "1941", "1945" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who was the first President of the United States?",
            Answers = new[] { "Abraham Lincoln", "Thomas Jefferson", "George Washington", "John Adams" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which ancient civilization built the pyramids?",
            Answers = new[] { "Romans", "Greeks", "Egyptians", "Persians" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "In which country did the Renaissance begin?",
            Answers = new[] { "France", "Italy", "England", "Spain" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who was known as the 'Iron Lady'?",
            Answers = new[] { "Margaret Thatcher", "Queen Elizabeth II", "Angela Merkel", "Indira Gandhi" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which wall fell in 1989?",
            Answers = new[] { "Great Wall", "Berlin Wall", "Hadrian's Wall", "Western Wall" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who wrote the Declaration of Independence?",
            Answers = new[] { "George Washington", "Benjamin Franklin", "Thomas Jefferson", "John Adams" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which empire was ruled by Julius Caesar?",
            Answers = new[] { "Greek Empire", "Roman Empire", "Ottoman Empire", "British Empire" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which ship sank in 1912?",
            Answers = new[] { "Britannic", "Titanic", "Queen Mary", "Bismarck" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who was the first man to walk on the Moon?",
            Answers = new[] { "Yuri Gagarin", "Neil Armstrong", "Buzz Aldrin", "John Glenn" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "The Cold War was mainly between the USA and which country?",
            Answers = new[] { "China", "Germany", "Soviet Union", "Japan" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which country gifted the Statue of Liberty to the USA?",
            Answers = new[] { "France", "Italy", "Spain", "Canada" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who was the leader of Nazi Germany?",
            Answers = new[] { "Joseph Stalin", "Adolf Hitler", "Benito Mussolini", "Winston Churchill" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which civilization created the Olympic Games?",
            Answers = new[] { "Romans", "Greeks", "Egyptians", "Mayans" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which country was ruled by pharaohs?",
            Answers = new[] { "India", "Egypt", "Persia", "China" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who was the first Emperor of Rome?",
            Answers = new[] { "Julius Caesar", "Augustus", "Nero", "Trajan" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "In which city was the Colosseum built?",
            Answers = new[] { "Athens", "Rome", "Paris", "Istanbul" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which war lasted from 1914 to 1918?",
            Answers = new[] { "World War II", "Crimean War", "World War I", "Vietnam War" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Who was the first human in space?",
            Answers = new[] { "Neil Armstrong", "Yuri Gagarin", "Alan Shepard", "John Glenn" },
            CorrectAnswer = 2
        },
        new Question
        {
            Text = "Who was the first human to travel into space?",
            Answers = new[] { "Neil Armstrong", "Yuri Gagarin", "Alan Shepard", "John Glenn" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "In which year did the Titanic sink?",
            Answers = new[] { "1905", "1912", "1918", "1925" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who was the leader of the Soviet Union during most of World War II?",
            Answers = new[] { "Vladimir Lenin", "Joseph Stalin", "Mikhail Gorbachev", "Nikita Khrushchev" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which country was the center of the Renaissance?",
            Answers = new[] { "Italy", "Germany", "Russia", "Spain" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who wrote the famous play 'Romeo and Juliet'?",
            Answers = new[] { "William Shakespeare", "Charles Dickens", "Leo Tolstoy", "Mark Twain" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What was the main cause of the American Civil War?",
            Answers = new[] { "Religion", "Slavery", "Space exploration", "Trade with Asia" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which country was divided into East and West Germany after World War II?",
            Answers = new[] { "France", "Germany", "Poland", "Austria" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who was known as the 'Iron Lady'?",
            Answers = new[] { "Angela Merkel", "Margaret Thatcher", "Queen Victoria", "Marie Curie" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which event started the American Revolution?",
            Answers = new[] { "Boston Tea Party", "French Revolution", "Industrial Revolution", "Cold War" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who was the famous Egyptian queen?",
            Answers = new[] { "Cleopatra", "Nefertiti", "Hatshepsut", "Artemisia" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What was the Cold War mainly between?",
            Answers = new[] { "USA and USSR", "France and Germany", "China and Japan", "Italy and Spain" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who was the founder of the Mongol Empire?",
            Answers = new[] { "Alexander the Great", "Genghis Khan", "Julius Caesar", "Napoleon" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which ancient civilization created democracy?",
            Answers = new[] { "Romans", "Greeks", "Egyptians", "Persians" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "When did the Cold War end?",
            Answers = new[] { "1989", "1991", "2000", "1975" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who was the first emperor of Rome?",
            Answers = new[] { "Julius Caesar", "Augustus", "Nero", "Constantine" },
            CorrectAnswer = 2
        },

    };
}

class Biology
{
    public static List<Question> Questions { get; set; } = new()
    {
        new Question
        {
            Text = "What is the basic unit of life?",
            Answers = new[] { "Atom", "Cell", "Organ", "Tissue" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which organ pumps blood through the body?",
            Answers = new[] { "Lungs", "Brain", "Heart", "Kidney" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What gas do humans need for respiration?",
            Answers = new[] { "Carbon dioxide", "Oxygen", "Nitrogen", "Hydrogen" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which part of the plant absorbs water from the soil?",
            Answers = new[] { "Leaf", "Flower", "Root", "Stem" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the largest organ in the human body?",
            Answers = new[] { "Heart", "Skin", "Brain", "Liver" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which blood cells fight infections?",
            Answers = new[] { "Red blood cells", "White blood cells", "Platelets", "Plasma" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the process by which plants make food?",
            Answers = new[] { "Respiration", "Photosynthesis", "Digestion", "Circulation" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which molecule carries genetic information?",
            Answers = new[] { "Protein", "DNA", "Glucose", "Water" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "How many chromosomes do humans usually have?",
            Answers = new[] { "23", "46", "48", "50" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which organ is responsible for thinking and controlling the body?",
            Answers = new[] { "Heart", "Brain", "Liver", "Stomach" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the main function of red blood cells?",
            Answers = new[] { "Fight bacteria", "Carry oxygen", "Digest food", "Produce hormones" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which system controls body movements?",
            Answers = new[] { "Digestive system", "Nervous system", "Respiratory system", "Immune system" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Where does digestion begin?",
            Answers = new[] { "Stomach", "Small intestine", "Mouth", "Large intestine" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which organ helps remove waste from blood?",
            Answers = new[] { "Kidneys", "Lungs", "Heart", "Pancreas" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What type of organism is a mushroom?",
            Answers = new[] { "Plant", "Animal", "Fungus", "Bacteria" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which vitamin is produced by sunlight exposure?",
            Answers = new[] { "Vitamin A", "Vitamin B", "Vitamin C", "Vitamin D" },
            CorrectAnswer = 4
        },

        new Question
        {
            Text = "What is the largest part of the human brain?",
            Answers = new[] { "Cerebrum", "Cerebellum", "Brain stem", "Spinal cord" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which cells contain chlorophyll?",
            Answers = new[] { "Animal cells", "Plant cells", "Blood cells", "Nerve cells" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the function of the lungs?",
            Answers = new[] { "Pump blood", "Exchange gases", "Digest food", "Produce hormones" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which scientist is famous for the theory of evolution?",
            Answers = new[] { "Isaac Newton", "Charles Darwin", "Albert Einstein", "Gregor Mendel" },
            CorrectAnswer = 2
        },
        new Question
        {
            Text = "Which part of the cell contains genetic material?",
            Answers = new[] { "Cell membrane", "Nucleus", "Cytoplasm", "Ribosome" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the function of mitochondria?",
            Answers = new[] { "Produce energy", "Store water", "Control movement", "Make proteins" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which organ produces insulin?",
            Answers = new[] { "Liver", "Pancreas", "Stomach", "Kidney" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What type of reproduction involves only one parent?",
            Answers = new[]
                { "Sexual reproduction", "Asexual reproduction", "External reproduction", "Human reproduction" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which system transports oxygen and nutrients around the body?",
            Answers = new[] { "Digestive system", "Circulatory system", "Nervous system", "Skeletal system" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the main function of the stomach?",
            Answers = new[] { "Pump blood", "Digest food", "Control breathing", "Produce urine" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which type of tissue connects muscles to bones?",
            Answers = new[] { "Ligaments", "Tendons", "Nerves", "Cartilage" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "How many chambers does the human heart have?",
            Answers = new[] { "2", "3", "4", "5" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which structure protects the brain?",
            Answers = new[] { "Rib cage", "Skull", "Spine", "Pelvis" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the process of cell division called?",
            Answers = new[] { "Photosynthesis", "Mitosis", "Respiration", "Digestion" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which animal is a mammal?",
            Answers = new[] { "Shark", "Dolphin", "Eagle", "Frog" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which blood type is known as the universal donor?",
            Answers = new[] { "A", "B", "AB", "O" },
            CorrectAnswer = 4
        },

        new Question
        {
            Text = "What do enzymes do in the body?",
            Answers = new[] { "Speed up chemical reactions", "Carry oxygen", "Fight viruses", "Produce bones" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which part of the eye controls the amount of light entering?",
            Answers = new[] { "Retina", "Iris", "Lens", "Cornea" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which gas do plants release during photosynthesis?",
            Answers = new[] { "Oxygen", "Carbon dioxide", "Nitrogen", "Hydrogen" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is the smallest unit of an organism?",
            Answers = new[] { "Organ", "Cell", "Tissue", "System" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which bones protect the lungs and heart?",
            Answers = new[] { "Skull", "Ribs", "Leg bones", "Arm bones" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which hormone regulates blood sugar levels?",
            Answers = new[] { "Insulin", "Adrenaline", "Thyroxine", "Estrogen" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is the main function of the immune system?",
            Answers = new[] { "Fight diseases", "Digest food", "Move muscles", "Produce energy" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which scientist discovered the laws of inheritance?",
            Answers = new[] { "Charles Darwin", "Gregor Mendel", "Louis Pasteur", "Robert Hooke" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the main function of the skeletal system?",
            Answers = new[] { "Produce hormones", "Support and protect the body", "Digest food", "Pump blood" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which organ filters blood and produces urine?",
            Answers = new[] { "Liver", "Kidney", "Heart", "Lung" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the process of breaking down food called?",
            Answers = new[] { "Respiration", "Digestion", "Circulation", "Excretion" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which part of a plant carries water from roots to leaves?",
            Answers = new[] { "Phloem", "Xylem", "Flower", "Seed" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the role of chlorophyll in plants?",
            Answers = new[] { "Absorbs sunlight", "Stores oxygen", "Produces roots", "Carries water" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which organ helps humans breathe?",
            Answers = new[] { "Lungs", "Brain", "Stomach", "Pancreas" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What are proteins made of?",
            Answers = new[] { "Fatty acids", "Amino acids", "Glucose", "Vitamins" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which type of cell division produces two identical cells?",
            Answers = new[] { "Mitosis", "Meiosis", "Fertilization", "Mutation" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is the female reproductive cell called?",
            Answers = new[] { "Sperm", "Egg cell", "Neuron", "Platelet" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the male reproductive cell called?",
            Answers = new[] { "Egg cell", "Sperm cell", "Red blood cell", "Muscle cell" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which part of the nervous system controls reflex actions?",
            Answers = new[] { "Spinal cord", "Heart", "Liver", "Stomach" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is the normal human body temperature?",
            Answers = new[] { "35°C", "36.6°C", "39°C", "42°C" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which molecule provides energy for cells?",
            Answers = new[] { "DNA", "ATP", "RNA", "Water" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is a group of similar cells called?",
            Answers = new[] { "Organ", "Tissue", "System", "Organism" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which body system removes waste from the body?",
            Answers = new[] { "Digestive system", "Excretory system", "Nervous system", "Skeletal system" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which structure controls what enters and leaves a cell?",
            Answers = new[] { "Nucleus", "Cell membrane", "Cytoplasm", "Mitochondria" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What causes genetic variation?",
            Answers = new[] { "DNA changes and reproduction", "Eating food", "Exercise", "Sleep" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which microorganism can cause diseases?",
            Answers = new[] { "Bacteria", "Plants", "Animals", "Minerals" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What protects plants from water loss?",
            Answers = new[] { "Cell wall", "Cuticle", "Root", "Seed" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which part of the brain controls balance?",
            Answers = new[] { "Cerebrum", "Cerebellum", "Brain stem", "Spinal cord" },
            CorrectAnswer = 2
        },
    };  
}

class PythonQuiz
{
    public static List<Question> Questions { get; set; } = new()
    {
        new Question
        {
            Text = "What is Python?",
            Answers = new[] { "A programming language", "A database", "An operating system", "A browser" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which symbol is used to write comments in Python?",
            Answers = new[] { "//", "#", "/*", "--" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which function is used to display text in Python?",
            Answers = new[] { "print()", "show()", "display()", "write()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which function is used to get input from a user?",
            Answers = new[] { "get()", "input()", "read()", "scan()" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the correct extension for Python files?",
            Answers = new[] { ".py", ".python", ".pt", ".exe" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which data type stores whole numbers?",
            Answers = new[] { "float", "string", "int", "bool" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which data type stores decimal numbers?",
            Answers = new[] { "int", "float", "str", "list" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which data type stores text?",
            Answers = new[] { "string", "int", "float", "boolean" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "How do you create a list in Python?",
            Answers = new[] { "{}", "[]", "()", "<>" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which keyword creates a function in Python?",
            Answers = new[] { "function", "def", "func", "method" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What does len() do in Python?",
            Answers = new[] { "Deletes data", "Returns length", "Prints text", "Creates a variable" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which operator is used for addition?",
            Answers = new[] { "+", "-", "*", "/" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which operator is used for exponentiation?",
            Answers = new[] { "^", "**", "//", "%%" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the output of print(2 + 3)?",
            Answers = new[] { "23", "5", "6", "Error" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which keyword is used for conditions?",
            Answers = new[] { "if", "when", "check", "case" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which keyword is used with if when the condition is false?",
            Answers = new[] { "else", "otherwise", "false", "no" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which loop repeats while a condition is true?",
            Answers = new[] { "for", "while", "repeat", "loop" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which loop is used to iterate through a sequence?",
            Answers = new[] { "for", "while", "if", "switch" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does True represent in Python?",
            Answers = new[] { "A string", "A boolean value", "A number", "A list" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which symbol is used to compare equality?",
            Answers = new[] { "=", "==", "!=", "+" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What does type() return?",
            Answers = new[] { "Variable value", "Data type", "Variable name", "Memory address" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which collection does not allow duplicate values?",
            Answers = new[] { "List", "Tuple", "Set", "String" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which brackets are used for dictionaries?",
            Answers = new[] { "[]", "{}", "()", "<>" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What keyword imports a module?",
            Answers = new[] { "include", "import", "using", "require" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What does break do inside a loop?",
            Answers = new[] { "Stops the loop", "Restarts the loop", "Prints output", "Creates a function" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does continue do inside a loop?",
            Answers = new[] { "Ends program", "Skips current iteration", "Deletes loop", "Creates variable" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which keyword creates a class?",
            Answers = new[] { "class", "object", "struct", "type" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a variable?",
            Answers = new[] { "A container for data", "A loop", "A function only", "A file" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which method adds an item to a list?",
            Answers = new[] { "add()", "append()", "push()", "insertItem()" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which method removes an item from a list?",
            Answers = new[] { "delete()", "remove()", "clearOne()", "erase()" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the index of the first element in a Python list?",
            Answers = new[] { "0", "1", "-1", "2" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which keyword returns a value from a function?",
            Answers = new[] { "return", "send", "value", "output" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does None mean in Python?",
            Answers = new[] { "No value", "Zero", "False only", "Empty string" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which library is used for random numbers?",
            Answers = new[] { "math", "random", "time", "sys" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What does // do in Python?",
            Answers = new[] { "Division with remainder", "Floor division", "Comment", "Multiplication" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which keyword handles errors?",
            Answers = new[] { "try", "catch", "error", "handle" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which block runs if try fails?",
            Answers = new[] { "except", "error", "fail", "catch" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is PIP in Python?",
            Answers = new[] { "Package manager", "Compiler", "Editor", "Database" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which function converts text to integer?",
            Answers = new[] { "str()", "int()", "float()", "bool()" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which function converts a value to string?",
            Answers = new[] { "text()", "str()", "string()", "convert()" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What does the range() function create?",
            Answers = new[] { "A sequence of numbers", "A list only", "A file", "A class" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which word starts a Python class definition?",
            Answers = new[] { "define", "class", "new", "object" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is OOP?",
            Answers = new[]
            {
                "Object-Oriented Programming", "Online Operating Program", "Open Output Process",
                "Object Output Protocol"
            },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which symbol starts a list slice?",
            Answers = new[] { ":", "#", "@", "$" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which function returns the largest value?",
            Answers = new[] { "max()", "big()", "largest()", "top()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which function returns the smallest value?",
            Answers = new[] { "min()", "small()", "low()", "least()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which keyword creates an anonymous function?",
            Answers = new[] { "lambda", "anon", "func", "def" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does += do?",
            Answers = new[] { "Adds and assigns", "Subtracts", "Compares", "Deletes" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which command installs Python packages?",
            Answers = new[] { "pip install", "python add", "package install", "install py" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which file is used to store Python package information?",
            Answers = new[] { "setup.py", "main.exe", "index.html", "config.cs" },
            CorrectAnswer = 1
        },
        new Question
        {
            Text = "What will print(type(5)) return?",
            Answers = new[] { "<class 'int'>", "<class 'str'>", "<class 'float'>", "<class 'bool'>" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which keyword is used to create a constant by convention?",
            Answers = new[] { "const", "final", "There is no constant keyword", "static" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the output of print('Hello' + ' World')?",
            Answers = new[] { "Hello", "World", "Hello World", "Error" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which method converts a string to lowercase?",
            Answers = new[] { "lower()", "small()", "down()", "tolower()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which method converts a string to uppercase?",
            Answers = new[] { "upper()", "capital()", "up()", "uppercase()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which symbol is used for multiplication?",
            Answers = new[] { "*", "x", "%", "#" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does the pass keyword do?",
            Answers = new[] { "Does nothing", "Stops the program", "Creates a loop", "Deletes code" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which keyword is used to create a variable inside a loop?",
            Answers = new[] { "var", "let", "No special keyword", "define" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What is the output of 10 % 3?",
            Answers = new[] { "0", "1", "3", "10" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which operator means 'not equal'?",
            Answers = new[] { "==", "!=", "<>", "=" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which function returns an absolute value?",
            Answers = new[] { "abs()", "absolute()", "value()", "mod()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which module contains mathematical functions?",
            Answers = new[] { "math", "random", "string", "os" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does import math allow you to do?",
            Answers = new[] { "Use math functions", "Create a database", "Make a website", "Install Python" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which data type stores True or False?",
            Answers = new[] { "bool", "int", "float", "str" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which brackets are used for tuples?",
            Answers = new[] { "()", "[]", "{}", "<>" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Can a tuple be changed after creation?",
            Answers = new[] { "Yes", "No", "Only numbers", "Only strings" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which method removes all items from a list?",
            Answers = new[] { "clear()", "removeAll()", "delete()", "empty()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does list.pop() do?",
            Answers = new[] { "Removes an item", "Adds an item", "Sorts a list", "Prints a list" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which method sorts a list?",
            Answers = new[] { "sort()", "order()", "arrange()", "sorting()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does reverse() do?",
            Answers = new[] { "Reverses order", "Deletes list", "Copies list", "Creates list" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a dictionary in Python?",
            Answers = new[] { "Key-value collection", "Only numbers", "A loop", "A function" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "How do you access a dictionary value?",
            Answers = new[] { "Using a key", "Using a loop only", "Using index only", "Using a class" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which keyword checks if a value exists?",
            Answers = new[] { "in", "exists", "has", "check" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does the del keyword do?",
            Answers = new[] { "Deletes an object", "Prints data", "Creates a variable", "Imports a module" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which function opens a file?",
            Answers = new[] { "open()", "file()", "read()", "load()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which mode opens a file for reading?",
            Answers = new[] { "r", "w", "a", "x" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which mode opens a file for writing?",
            Answers = new[] { "r", "w", "read", "open" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What does exception handling prevent?",
            Answers = new[] { "Program crashes", "Variables", "Loops", "Functions" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which statement creates a loop?",
            Answers = new[] { "for", "print", "class", "import" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does __init__ do in a class?",
            Answers = new[] { "Initializes an object", "Deletes object", "Imports library", "Prints text" },
            CorrectAnswer = 1
        },
        new Question
        {
            Text = "Which function returns the number of items in an object?",
            Answers = new[] { "len()", "count()", "size()", "length()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is the output of print(3 * 4)?",
            Answers = new[] { "7", "12", "34", "Error" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which keyword is used to create a loop over a sequence?",
            Answers = new[] { "for", "repeat", "loop", "foreach" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does the input() function return?",
            Answers = new[] { "String", "Integer", "Float", "Boolean" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which function converts a string into a floating number?",
            Answers = new[] { "float()", "decimal()", "double()", "number()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is the result of 5 == 5 in Python?",
            Answers = new[] { "True", "False", "5", "Error" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which operator is used for logical AND?",
            Answers = new[] { "&&", "and", "&", "AND" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which operator is used for logical OR?",
            Answers = new[] { "||", "or", "|", "OR" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which operator is used for logical NOT?",
            Answers = new[] { "not", "!", "NOT", "~" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does range(5) generate?",
            Answers = new[] { "0,1,2,3,4", "1,2,3,4,5", "0,1,2,3,4,5", "Only 5" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which method adds an item at a specific position in a list?",
            Answers = new[] { "insert()", "add()", "push()", "place()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which method returns the position of an item in a list?",
            Answers = new[] { "index()", "find()", "position()", "search()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does list.count() return?",
            Answers = new[] { "Number of occurrences", "List size only", "Last item", "First item" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which keyword creates a conditional statement?",
            Answers = new[] { "if", "condition", "check", "when" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What happens if an if condition is false and there is no else?",
            Answers = new[] { "Nothing happens", "Program stops", "Error occurs", "Loop starts" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which statement is used for multiple conditions?",
            Answers = new[] { "elif", "elseif", "case", "switch" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does the random.randint() function return?",
            Answers = new[] { "Random integer", "Random string", "Random list", "Boolean" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which module is used to work with dates and time?",
            Answers = new[] { "datetime", "timeonly", "calendaronly", "date" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does string slicing allow you to do?",
            Answers = new[] { "Get part of a string", "Delete Python", "Create a class", "Run a loop" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is the result of 'Python'[0]?",
            Answers = new[] { "P", "y", "n", "Error" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which method replaces text inside a string?",
            Answers = new[] { "replace()", "change()", "swap()", "update()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which method splits a string into a list?",
            Answers = new[] { "split()", "divide()", "cut()", "separate()" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a module in Python?",
            Answers = new[] { "A file containing Python code", "A variable", "A loop", "A number" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which command shows installed Python packages?",
            Answers = new[] { "pip list", "pip showall", "python packages", "list pip" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does IDE mean?",
            Answers = new[]
            {
                "Integrated Development Environment", "Internet Data Engine", "Input Design Element",
                "Internal Development Editor"
            },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which IDE is commonly used for Python?",
            Answers = new[] { "PyCharm", "Photoshop", "Excel", "Word" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is debugging?",
            Answers = new[] { "Finding and fixing errors", "Writing comments", "Deleting code", "Installing Python" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a syntax error?",
            Answers = new[] { "Error in code structure", "Slow computer", "Wrong password", "Internet problem" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a runtime error?",
            Answers = new[] { "Error while program runs", "Wrong keyboard", "File name", "Comment error" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is an algorithm?",
            Answers = new[] { "Step-by-step solution", "A Python library", "A variable", "A loop" },
            CorrectAnswer = 1
        },
    };
}

class FootballQuiz
{
    public static List<Question> Questions { get; set; } = new()
    {
        new Question
        {
            Text = "Which country won the FIFA World Cup in 2022?",
            Answers = new[] { "France", "Argentina", "Brazil", "Germany" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who is known as 'The King of Football'?",
            Answers = new[] { "Lionel Messi", "Cristiano Ronaldo", "Pelé", "Maradona" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "How many players are on one football team on the field?",
            Answers = new[] { "9", "10", "11", "12" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which player has won the most Ballon d'Or awards?",
            Answers = new[] { "Cristiano Ronaldo", "Lionel Messi", "Zidane", "Ronaldinho" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which club does Real Madrid play in?",
            Answers = new[] { "England", "Spain", "Italy", "Germany" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the maximum number of substitutions usually allowed in modern football?",
            Answers = new[] { "3", "5", "7", "10" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who scored the famous 'Hand of God' goal?",
            Answers = new[] { "Pelé", "Diego Maradona", "Messi", "Ronaldo" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which country has won the most FIFA World Cups?",
            Answers = new[] { "Germany", "Argentina", "Brazil", "Italy" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "How long is a standard football match?",
            Answers = new[] { "60 minutes", "80 minutes", "90 minutes", "120 minutes" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "What color card means a player is sent off?",
            Answers = new[] { "Yellow", "Red", "Blue", "Green" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which position is responsible for protecting the goal?",
            Answers = new[] { "Striker", "Midfielder", "Goalkeeper", "Defender" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which club is famous for the nickname 'The Red Devils'?",
            Answers = new[] { "Liverpool", "Manchester United", "Arsenal", "Chelsea" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who won the UEFA Champions League in 2024?",
            Answers = new[] { "Real Madrid", "Manchester City", "Bayern Munich", "PSG" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country hosted the 2014 FIFA World Cup?",
            Answers = new[] { "Brazil", "Russia", "Qatar", "South Africa" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does VAR stand for?",
            Answers = new[]
                { "Video Assistant Referee", "Virtual Attack Rule", "Video Action Replay", "Football Review" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous for the 'Siuuu' celebration?",
            Answers = new[] { "Neymar", "Cristiano Ronaldo", "Mbappé", "Haaland" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which country is Lionel Messi from?",
            Answers = new[] { "Brazil", "Portugal", "Argentina", "Spain" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "How many points does a team get for a win?",
            Answers = new[] { "1", "2", "3", "4" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which player is known as 'CR7'?",
            Answers = new[] { "Cristiano Ronaldo", "Carlos Tevez", "Cesc Fabregas", "Casemiro" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country won the first FIFA World Cup in 1930?",
            Answers = new[] { "Brazil", "Uruguay", "Argentina", "Italy" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the highest football tournament for national teams?",
            Answers = new[] { "Champions League", "Premier League", "FIFA World Cup", "Europa League" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "Which club is known as FC Barcelona?",
            Answers = new[] { "Spanish club", "Italian club", "German club", "French club" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "How many halves are in a football match?",
            Answers = new[] { "1", "2", "3", "4" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Who is the all-time top scorer of Real Madrid?",
            Answers = new[] { "Raúl", "Cristiano Ronaldo", "Benzema", "Modric" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which country is famous for the Premier League?",
            Answers = new[] { "England", "Spain", "France", "Portugal" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a hat-trick?",
            Answers = new[]
                { "Three goals by one player", "Three assists", "Winning three games", "Three yellow cards" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous as 'The Egyptian King'?",
            Answers = new[] { "Mohamed Salah", "Mane", "Mahrez", "Hakimi" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which club plays at Anfield?",
            Answers = new[] { "Liverpool", "Chelsea", "Arsenal", "Tottenham" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a penalty kick awarded for?",
            Answers = new[] { "A foul inside the penalty area", "A corner kick", "Offside", "Throw-in" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country won Euro 2024?",
            Answers = new[] { "England", "Spain", "France", "Germany" },
            CorrectAnswer = 2
        },
        new Question
        {
            Text = "Which player is known as 'La Pulga'?",
            Answers = new[] { "Lionel Messi", "Neymar", "Ronaldinho", "Suarez" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which club plays at Old Trafford?",
            Answers = new[] { "Manchester United", "Manchester City", "Arsenal", "Chelsea" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who is the main person responsible for making decisions during a match?",
            Answers = new[] { "Coach", "Captain", "Referee", "President" },
            CorrectAnswer = 3
        },

        new Question
        {
            Text = "How many teams usually participate in the FIFA World Cup final tournament?",
            Answers = new[] { "16", "24", "32", "48" },
            CorrectAnswer = 4
        },

        new Question
        {
            Text = "Which country is Cristiano Ronaldo from?",
            Answers = new[] { "Spain", "Portugal", "Brazil", "Italy" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which club is known as 'The Citizens'?",
            Answers = new[] { "Manchester City", "Liverpool", "Arsenal", "Chelsea" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does a defender mainly do?",
            Answers = new[] { "Score goals", "Protect the goal", "Take penalties", "Control the referee" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which position usually creates attacks?",
            Answers = new[] { "Midfielder", "Goalkeeper", "Defender", "Referee" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country won the FIFA World Cup in 2018?",
            Answers = new[] { "Croatia", "France", "Germany", "Brazil" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which player is famous for playing for Barcelona and PSG?",
            Answers = new[] { "Neymar", "Haaland", "Kane", "Bellingham" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is offside in football?",
            Answers = new[]
                { "A rule about attacking position", "A type of shot", "A foul by goalkeeper", "A corner kick" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which club has the nickname 'The Blues'?",
            Answers = new[] { "Chelsea", "Liverpool", "Barcelona", "Milan" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who won the Ballon d'Or in 2023?",
            Answers = new[] { "Erling Haaland", "Lionel Messi", "Mbappe", "Vinicius Junior" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which country is famous for the Bundesliga?",
            Answers = new[] { "Germany", "France", "Spain", "England" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a clean sheet?",
            Answers = new[] { "No goals conceded", "No shots", "No passes", "No fouls" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous for scoring many goals for Manchester City?",
            Answers = new[] { "Erling Haaland", "Modric", "Ramos", "Iniesta" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which club is based in Milan?",
            Answers = new[] { "Inter Milan", "Liverpool", "Real Madrid", "Ajax" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "How many referees are usually on the field?",
            Answers = new[] { "1", "2", "3", "4" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a corner kick?",
            Answers = new[]
                { "Restart from the corner of the field", "A penalty", "A free substitution", "A type of pass" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country has the national team nickname 'Three Lions'?",
            Answers = new[] { "England", "France", "Italy", "Spain" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who is the coach of a football team?",
            Answers = new[] { "The person who trains and manages players", "The goalkeeper", "The referee", "The fan" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous for the 'Panenka' penalty?",
            Answers = new[] { "Antonin Panenka", "Messi", "Ronaldo", "Zidane" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which club plays at the Santiago Bernabéu?",
            Answers = new[] { "Real Madrid", "Barcelona", "Atletico Madrid", "Valencia" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a free kick?",
            Answers = new[] { "A restart after a foul", "A goal celebration", "A substitution", "A corner" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country won the FIFA World Cup in 2010?",
            Answers = new[] { "Spain", "Netherlands", "Germany", "Brazil" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous for playing for Juventus and Real Madrid?",
            Answers = new[] { "Cristiano Ronaldo", "Messi", "Xavi", "Salah" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a goalkeeper allowed to use inside the penalty area?",
            Answers = new[] { "Hands", "Only head", "Only feet", "Nothing" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which tournament is played between European clubs?",
            Answers = new[] { "UEFA Champions League", "World Cup", "Copa America", "Asian Cup" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous for the 'El Clasico' rivalry?",
            Answers = new[] { "Messi and Ronaldo", "Pele and Maradona", "Haaland and Kane", "Salah and Mane" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is the name of the trophy given to the World Cup winner?",
            Answers = new[] { "FIFA World Cup Trophy", "Golden Ball", "Champions Cup", "UEFA Cup" },
            CorrectAnswer = 1
        },
        new Question
        {
            Text = "Which club is known as 'The Reds' in England?",
            Answers = new[] { "Liverpool", "Chelsea", "Arsenal", "Everton" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who is the captain of Argentina who won the 2022 World Cup?",
            Answers = new[] { "Angel Di Maria", "Lionel Messi", "Paulo Dybala", "Lautaro Martinez" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "What is the main objective in football?",
            Answers = new[]
                { "Score more goals than the opponent", "Keep possession forever", "Run the most", "Get more cards" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player position usually plays closest to the opponent's goal?",
            Answers = new[] { "Striker", "Goalkeeper", "Defender", "Centre-back" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country is the club Bayern Munich from?",
            Answers = new[] { "Germany", "Spain", "Italy", "France" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which famous stadium belongs to FC Barcelona?",
            Answers = new[] { "Camp Nou", "Old Trafford", "Anfield", "San Siro" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "How many yellow cards usually lead to a red card in one match?",
            Answers = new[] { "1", "2", "3", "4" },
            CorrectAnswer = 2
        },

        new Question
        {
            Text = "Which player is famous for the 'Rabona' skill?",
            Answers = new[] { "Ricardo Quaresma", "Haaland", "Kroos", "Casemiro" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does a goalkeeper wear to protect their hands?",
            Answers = new[] { "Gloves", "Boots", "Helmet", "Bandage" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country won the FIFA World Cup in 2006?",
            Answers = new[] { "Italy", "France", "Brazil", "Germany" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which club has the nickname 'The Gunners'?",
            Answers = new[] { "Arsenal", "Chelsea", "Liverpool", "Tottenham" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a midfielder's main role?",
            Answers = new[]
                { "Connect defense and attack", "Only defend", "Only score penalties", "Control the weather" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country is famous for Serie A football league?",
            Answers = new[] { "Italy", "Germany", "England", "Portugal" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Who is known as one of the greatest defenders in football history?",
            Answers = new[] { "Paolo Maldini", "Messi", "Ronaldo", "Haaland" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a derby match?",
            Answers = new[]
            {
                "Match between rival teams from the same area", "Final match only", "Friendly match", "Training game"
            },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player won the 2018 Ballon d'Or?",
            Answers = new[] { "Luka Modric", "Messi", "Ronaldo", "Mbappe" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country hosted the 2022 FIFA World Cup?",
            Answers = new[] { "Qatar", "Russia", "Brazil", "South Africa" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a goalkeeper's area called?",
            Answers = new[] { "Penalty area", "Center circle", "Corner zone", "Half line" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous for the 'Volley' goal in the Champions League final 2002?",
            Answers = new[] { "Zinedine Zidane", "Ronaldinho", "Rivaldo", "Xavi" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which club is famous for the San Siro stadium?",
            Answers = new[] { "AC Milan and Inter Milan", "Real Madrid", "Chelsea", "PSG" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is possession in football?",
            Answers =
                new[] { "Time a team controls the ball", "Number of goals", "Number of fouls", "Number of cards" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country won the first European Championship in 1960?",
            Answers = new[] { "Soviet Union", "Germany", "Spain", "Italy" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous for the nickname 'The Pharaoh'?",
            Answers = new[] { "Mohamed Salah", "Neymar", "Kante", "Son" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What does a coach use to show tactics?",
            Answers = new[] { "Tactical board", "Goal post", "Ball pump", "Whistle only" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which formation has four defenders, three midfielders and three attackers?",
            Answers = new[] { "4-3-3", "3-5-2", "5-4-1", "4-4-2" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which club is Kylian Mbappe famous for playing for?",
            Answers = new[] { "PSG", "Liverpool", "Chelsea", "Bayern Munich" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is a transfer in football?",
            Answers = new[]
                { "Moving a player between clubs", "Changing the ball", "Changing the referee", "Stopping a match" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which player is famous for the 'Black Panther' nickname?",
            Answers = new[] { "Eusebio", "Pele", "Maradona", "Zidane" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "Which country has the national team nickname 'Azzurri'?",
            Answers = new[] { "Italy", "France", "Brazil", "Spain" },
            CorrectAnswer = 1
        },

        new Question
        {
            Text = "What is extra time?",
            Answers = new[]
                { "Additional minutes after a draw", "Training time", "Half-time break", "Substitution time" },
            CorrectAnswer = 1
        },
    };
}

