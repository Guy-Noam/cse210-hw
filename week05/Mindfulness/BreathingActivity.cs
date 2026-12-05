public class BreathingActivity : Activity
{
    public BreathingActivity()
    : base("Breathing Activity", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
        
    }

    public void Run()
    {
        DisplayStartingMessage();
        SetDuration();

        Console.WriteLine();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);


        int remaining = GetDuration();

        while (remaining > 0)
        {
            int breathDuration = remaining >= 5 ? 5 : remaining;

            Console.Write("Breathe in...");
            ShowCountDown(breathDuration);
            Console.WriteLine();

            remaining -= breathDuration;

            if (remaining <= 0)
            {
                break;
            }

            breathDuration = remaining >= 5 ? 5 : remaining;

            Console.Write("Breathe out...");
            ShowCountDown(breathDuration);
            Console.WriteLine();

            remaining -= breathDuration;
        }

        DisplayEndingMessage();

    }

}