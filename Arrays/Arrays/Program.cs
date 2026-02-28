namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Массив заданий 1
            int[] fibonacci = new int[8] { 0, 1, 1, 2, 3, 5, 8, 13 };

            //Массив заданий 2
            var months = new string[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };

            //Массив заданий 3
            int[,] a = new int[3, 3] {
                {2, 3, 4},
                {4, 9, 16},
                {8, 27, 64}
            };

            //Массив заданий 4
            double[][] b = new double[3][] {
                new double[5] {1, 2, 3, 4, 5},
                new double[2] {Math.E, Math.PI},
                new double[4] {Math.Log10(1), Math.Log10(10), Math.Log10(100), Math.Log10(1000) }
            };

            // массивы для заданий 5 и 6.
            Console.WriteLine("Задание 5");
            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };
            Array.Copy(array, 0, array2, 0, 3);
            foreach (int i in array2)
                Console.WriteLine(i);

            Console.WriteLine("\n Задание 6");
            string[] sample = { "", "" };
            Array.Resize(ref array, array.Length*2);
            foreach (int i in array)
                Console.WriteLine(i);

        }
    }
}