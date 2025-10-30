using System;

public class Program
{
    static void Main()
    {
        const string MenuTitle = "===== MAIN MENU - CODEQUEST =====";
        const string MenuOption1 = "1. Train your wizard";
        const string MenuOption2 = "2. Check the dungeon";
        const string MenuOption3 = "3. Loot the mine";
        const string MenuOptionExit = "0. Exit game";
        const string MenuPrompt = "Choose an option (1-3) - (0) to exit: ";
        const string InputErrorMessage = "Invalid input. Please enter a number between 0 and 3.";
        const string CreateMage = "Before anything, what's your name?";
        const string Present = "Hi ";
        const string StartTrain = "Now let's get started with the training!";
        const string DayofTrain = "After a long day of training, you got: ";
        const string StartOver = "Now that you exist, let's start over";
        const string CurrentLvl = "After all that hard work you managed to get to lvl  ";
        const string Sides = "=========================================================";

        int op = 0;
        bool validInput;
        string magename = null;
        int lvl = 1;
        int xp = 0;
        int xpNow = 0;
        int day = 0;
        Random rnd = new Random();

        do
        {
            Console.WriteLine(MenuTitle);
            Console.WriteLine(MenuOption1);
            Console.WriteLine(MenuOption2);
            Console.WriteLine(MenuOption3);
            Console.WriteLine(MenuOptionExit);
            Console.Write(MenuPrompt);

            validInput = true;

            try
            {
                op = Convert.ToInt32(Console.ReadLine());

            }
            catch (FormatException)
            {
                Console.WriteLine(InputErrorMessage);
                validInput = false;
            }
            catch (Exception)
            {
                Console.WriteLine(InputErrorMessage);
                validInput = false;
            }

            if (validInput)
            {
                Console.WriteLine(op);
            }
            switch (op)
            {

                case 1:
                    if (magename == null)
                    {
                        Console.WriteLine(Sides);
                        Console.WriteLine(CreateMage);
                        Console.WriteLine(Sides);
                        magename = Console.ReadLine();
                        Console.WriteLine(Sides);
                        Console.WriteLine(StartOver);
                        Console.WriteLine(Sides);
                    }
                    else
                    {
                        Console.WriteLine(Sides);
                        Console.WriteLine(Present + magename + " lvl" + (lvl + xpNow));
                        Console.WriteLine(StartTrain);
                        day = 0;
                        while (day != 5)
                        {
                            xp = rnd.Next(1, 11);
                            xpNow = xpNow + xp;
                            Console.WriteLine(DayofTrain + xp + "xp");
                            day++;
                        }
                        Console.WriteLine(CurrentLvl + (lvl + xpNow));
                        Console.WriteLine(Sides);
                    }
                    break;
            }

        } while (op != 0);
    }

}
