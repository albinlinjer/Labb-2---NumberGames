namespace Labb_2___NumberGames
{   // Albin SUT25

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen! Jag tänker på ett nummer mellan 1-20. Kan du gissa vilket? Du får fem försök.");

            Random random = new Random();
            int secretNumber = random.Next(1, 21);

            int attempts = 0;

            while (attempts < 5)
            {
                Console.WriteLine("Din gissning: ");
                int guess = int.Parse(Console.ReadLine());

                string result = CheckGuess(guess, secretNumber);
                Console.WriteLine(result);

                if (guess == secretNumber)
                {
                    return;
                }

                attempts++;
            }
            Console.WriteLine("Tyvärr du lyckades inte gissa talet på fem försök!");
        }  
        
        static string CheckGuess(int guess, int secretNumber)
        {
            if (guess == secretNumber)
            {
                return "Wohoo! Du gjorde rätt!";
            }
            else if (guess < secretNumber)
            {
                return "Tyvärr du gissade för lågt!";
            }
            else
            {
                return "Tyvärr du gissade för högt!";
            }
        }
    }   
}
