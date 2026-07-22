using System;

namespace rock_paper_scissors
{
    class Program
    {
        enum Choice { ROCK, PAPER, SCISSORS };

        static void Main(string[] args)
        {
            
            Console.WriteLine("Hello what's your name?");
            string name = Console.ReadLine();

            Console.WriteLine("Hello " + name + " let's play a game of rock paper scissors");
             int playerScore = 0;
            int computerScore = 0;

            while (true) {
            Console.WriteLine("Choose Rock, Paper, or Scissors");
            string choiceInput = Console.ReadLine().ToUpper();

            while (choiceInput != "ROCK" && choiceInput != "PAPER" && choiceInput != "SCISSORS")
            {
                ColourText("Please enter a valid choice", ConsoleColor.Red);
                choiceInput = Console.ReadLine().Trim().ToUpper();

            }

            // Convert user input to enum
            Choice playerChoice = (Choice)Enum.Parse(typeof(Choice), choiceInput);

            // Get computer choice
            Choice computerChoice = ComputerChoice();

            Console.WriteLine("Computer chose: " + computerChoice);

           
          
            // string result = "$ Player Score: {playerScore} Computer Score: {computerScore} ";

            // Console.WriteLine(result);
            // Draw
            if (playerChoice == computerChoice)
            {
                Console.WriteLine("Draw");
            }
            else
            {
                // Lose conditions
                if ((playerChoice == Choice.ROCK && computerChoice == Choice.PAPER) ||
                (playerChoice == Choice.PAPER && computerChoice == Choice.SCISSORS) ||
                (playerChoice == Choice.SCISSORS && computerChoice == Choice.ROCK))
                {
                    ColourText("You lose", ConsoleColor.Red);
                    
                    computerScore++;
                   
                 
                }
                else
                {
                   ColourText("You win", ConsoleColor.Green);
                    
                    playerScore++;
                }
                
            }
             Console.WriteLine("Player Score: " + playerScore + " Computer Score: " + computerScore);

            Console.WriteLine("Would you like to play again? (y/n)");
            string playAgain = Console.ReadLine().ToLower();
            if (playAgain != "y")
            {
                break;
            }
            }
        }


        static Choice ComputerChoice()
        {
            Random random = new Random();
            return (Choice)random.Next(0, 3);
        }

        static void ColourText(string text, ConsoleColor colour)
        {
            Console.ForegroundColor = colour;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
    }

