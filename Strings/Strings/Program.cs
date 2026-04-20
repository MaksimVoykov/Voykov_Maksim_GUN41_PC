using System.Text;

namespace Strings
{
    internal class Program
    {
        public static string ConcatenateStrings(string str1, string str2)
        {
            return str1 + str2;
        }

        public static string GreetUser(string name, int age)
        {
            return $"Hello, {name}!\nYou are {age} years old.";
        }

        public static string GetStringInfo(string info)
        {
            int length = info.Length;
            string upper = info.ToUpper();
            string lower = info.ToLower();

            return $"Length: {length}\nUpper: {upper}\nLower: {lower}";
        }

        public static string GetFirstFiveChar(string input)
        {
            return input.Substring(0, 5);
        }

        public static string Sentence(string[] words)
        {
            var builder = new StringBuilder();
            foreach (var word in words)
            { 
                builder.Append(words);
                builder.Append(' ');
            }
        }

        public static string ReplaceWords(string inputString, string wordToReplace, string replacementWord) 
        {
            return inputString.Replace(wordToReplace, replacementWord);
        }

        static void Main(string[] args)
        {
            Console.WriteLine(ConcatenateStrings("Задание 1 \nHello, ", "World!"));

            Console.WriteLine("\nЗадание 2");

            Console.WriteLine(GreetUser("Maksim", 25));

            Console.WriteLine("\nЗадание 3");

            Console.WriteLine(GetStringInfo("World"));

            Console.WriteLine("\nЗадание 4");

            Console.WriteLine(GetFirstFiveChar("123456789"));

            Console.WriteLine("\nЗадание 5");

            Console.WriteLine(Sentence("Hello", "world")) ;

            Console.WriteLine("\nЗадание 6");

            string result = ReplaceWords("Hello world", "world", "universe");
            Console.WriteLine(result);
        }
    }
}
