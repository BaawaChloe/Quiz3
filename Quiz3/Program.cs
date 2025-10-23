using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz3
{
    class Program
    {
        static void Main(string[] args)
        {


            //Quiz 3
            string repeat;
            do
            {
                Stack<char> letters = new Stack<char>();

              
                Console.WriteLine("\nEnter a word or type '0' to exit: ");
                string input = Console.ReadLine();
                if (input == "0")
                {
                    Console.WriteLine("\nProgram has ended. Goodbye!!");
                    break;
                }

                if (input.Equals("yes", StringComparison.OrdinalIgnoreCase))
                {
                  
                    continue;
                }

             
                Print(input, letters);

            } while (true); 

        }
        //method for display 
        public static void Print(string word, Stack<char>stack) {
            foreach (var items in word)
            {

                stack.Push(items);

            }
            string reversed = new string (word.Reverse().ToArray());
            
            Console.WriteLine($"Word: {word}");
            Console.WriteLine($"Reversed word: {reversed}");

            if (word.ToLower() == reversed.ToLower())
            {
                Console.WriteLine($"\"{word}\" is a palindrome.\n");
            }
            else
            {
                Console.WriteLine($"\"{word}\" is NOT a palindrome.\n");
            }
        }
    }
}
