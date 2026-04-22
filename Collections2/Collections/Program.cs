using System.Collections.Generic;
using System.ComponentModel;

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
                string input = Console.ReadLine();
                int grade;

                if (int.TryParse(input, out grade) && grade < 2 || grade > 5)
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
                        public string Value;
                        public Node Next;
                        public Node Previous;
                        public Node(string value)
                        {
                            Value = value;
                        }
                    }

                    private Node head;
                    private Node tail;

                private void Add(string value)
                {
                    Node node = new Node(value);

                    if (head == null)
                    {
                        head = node;
                        tail = node;
                    }
                    else
                    {
                        tail.Next = node;
                        node.Previous = tail;
                        tail = node;
                    }
                }

                public void TaskLoop()
                    {
                        Console.WriteLine("Task 3. Type '-exit' to quit.");

                        int count;

                        Console.WriteLine("Enter count 3-6");
                            var input = Console.ReadLine();
                            if (input == "-exit")
                                return;

                            if (int.TryParse(input, out count) && count < 3 || count > 6)
                            {
                                Console.WriteLine("wrong count");
                                return;
                            }

                            for (int i = 1; i <= count; i++)
                            {
                                Console.WriteLine($"Enter element {i}:");
                                string value = Console.ReadLine();
                                if (value == "-exit")
                                    return;
                                Add(value);
                            }

                            Node current = head;

                            while (current != null)
                            {
                                Console.Write(current.Value);
                                current = current.Next;
                            }

                            Console.WriteLine();
                            Node current2 = tail;

                            while (current2 != null)
                            {
                                Console.Write(current2.Value);
                                current2 = current2.Previous;
                            }
                    }
                }

            static void Main(string[] args)
            {
                Console.WriteLine("Enter 1,2 or 3 to check task 1,2 or 3");
                int task = int.Parse(Console.ReadLine());
                switch (task)
                {
                    case 1:
                        CheckTaskFirst();
                        break;
                    case 2:
                        CheckTaskSecond();
                        break;
                    case 3:
                        CheckTaskThird();
                        break;
                }
            }

            private static void CheckTaskFirst()
            {
                var listTask = new ListTask();
                listTask.TaskLoop();
            }
            private static void CheckTaskSecond()
            {
                var listTask = new DictionaryTask();
                listTask.TaskLoop();
            }
            private static void CheckTaskThird()
            {
                var listTask = new LinkedListTask();
                listTask.TaskLoop();
            }
        }
    }
}