public class ReflectionActivity : Activity
{
    public ReflectionActivity()
    : base("Reflection Activity", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
        
    }

    private string[] _prompts =
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private string[] _questions =
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different than other times?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?"
    };

    private string GetRandomPrompt()
    {
        Random random = new Random();
        int index = random.Next(_prompts.Length);

        return _prompts[index];
    }

    private string GetRandomQuestion()
    {
        Random random = new Random();
        int index = random.Next(_questions.Length);

        return _questions[index];
    }

    public void Run()
    {
        DisplayStartingMessage();
        SetDuration();

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);

        Console.WriteLine();
        Console.WriteLine("Consider the following prompt:");
        Console.WriteLine();
        Console.WriteLine($"--- {GetRandomPrompt()} ---");

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
            {
                Console.WriteLine();
                Console.WriteLine(GetRandomQuestion());

                int remainingSeconds = (int)Math.Ceiling((endTime - DateTime.Now).TotalSeconds);

                if (remainingSeconds > 0)
                {
                    ShowSpinner(Math.Min(5, remainingSeconds));
                }
            }

        DisplayEndingMessage();

    }


}
