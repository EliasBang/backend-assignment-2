namespace Assignment_2;

class Program
{
    static void Main(string[] args)
    {
        DateTime time;

        string name;
        int age;

        string getTimeOfDay()
        {
            time = DateTime.Now;
            return time.Hour switch
            {
                >= 0 and <= 5 => "Night",
                >= 6 and <= 11 => "Morning",
                >= 12 and <= 17 => "Afternoon",
                >= 18 and <= 23 => "Evening",
                _ => "[Unable to get time of day]"
            };
        }

        Console.WriteLine($"Good {getTimeOfDay().ToLower()}! It's a pleasure to make your acquaintance.\nIf I may, what is your name?");

        name = Console.ReadLine();

        Console.WriteLine($"\nNow then, {name}, please tell me your age so I can verify that you are old enough to access this program.\nDo not worry, there is nothing suspicious going on here. We simply do not like kids :)");

        if (int.TryParse(Console.ReadLine(), out int input))
        {
            age = input;
            if (age >= 18)
            {
                Console.WriteLine($"\nMarvelous! It is our greatest joy to say that you meet all our requirements.\n\nIt is currently {time.ToString("d")} and you, {name} are now an official member of whatever this program is.\n\nPlease do enjoy to your hearts content, and again:\nWelcome aboard, {name}");
            }
            else
            {
                Console.WriteLine($"\nIt is with great sadness that I regret to inform you that you are not old enough for our program. We require you to be minimum 18 years of age, so come back in {18 - age} year(s).\n\nWe will be eagerly awaiting your reapplication.");
            }
        }
        else Console.WriteLine("I'm a tad disappointed... your input was not a number. *Sigh* (closes door)");


    }
}
