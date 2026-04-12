namespace HomeWork
{
    internal class Program
    {
        private class ListTask
        {
            public void TaskLoop()
            {
                var list = new List<string> { "Q", "W", "E" };

                Console.WriteLine("Task 1. Type '-exit' to quit.");

                Console.WriteLine("Enter string");
                string input = Console.ReadLine();
                if (input == "-exit")
                    return;

                list.Add(input);

                for (int i = 0; i < list.Count; i++)
                {
                    Console.WriteLine(list[i]);
                }

                Console.WriteLine("Enter middle string");
                string middle = Console.ReadLine();
                if (middle == "-exit")
                    return;

                list.Insert(list.Count / 2, middle);

                for (int i = 0; i < list.Count; i++)
                {
                    Console.WriteLine(list[i]);
                }
            }
        }

        private class DictionaryTask
        {
            public void TaskLoop()
            {
                var dictionary = new Dictionary<string, int>();

                Console.WriteLine("Task 2. Type '-exit' to quit.");

                Console.WriteLine("Enter name");
                string name = Console.ReadLine();
                if (name == "-exit")
                    return;

                Console.WriteLine("Enter grade");
                int grade = Console.ReadLine();

                if (grade < 2 || grade > 5)
                {
                    Console.WriteLine("Wrong grade");
                    return;
                }

                dictionary.Add(name, grade);

                Console.WriteLine("Enter name to search:");
                string search = Console.ReadLine();
                if (search == "-exit")
                    return;

                if (search == name)
                {
                    Console.WriteLine(grade);
                }
                else
                    Console.WriteLine("not exist");
            }

                private class LinkedListTask
                {
                    private class Node 
                    { 
                        public int Value;

                        public Node Next;
                    } 

                    public void TaskLoop()
                    {
                     Console.WriteLine("Task 2. Type '-exit' to quit.");

                        var dict = new Dictionary<string, int>();

                        Console.Write("Enter count 3-6");
                        var count = Console.ReadLine();
                        if (count == "-exit")
                            return;

                        if (count < 3 || count > 6)
                        {
                            Console.WriteLine("wrong count");
                            return;
                        }

                        for (int i = 0; i < count; i++)
                        {
                            Console.Write($"Enter element {i + 1}:");
                            int value = Console.ReadLine();
                            dict.Add(value);
                        }

                        for (int i = 0; i < dict.Count; i++)
                        {
                            Console.WriteLine(dict[i]);
                        }
                    }
                }

            static void Main(string[] args)
            {
                Console.WriteLine("Enter 1,2 or 3 to check task 1,2 or 3");
                int task = int.Parse(Console.ReadLine()); // Используйте tryParse
                switch (task)
                {
                    case 1:
                        CheckTaskFirst(); // Выполнение задания в отдельном методе
                        break;
                }
            }

            private static void CheckTaskFirst()
            {
                var listTask = new ListTask();
                listTask.TaskLoop();
            }
        }
    }
}