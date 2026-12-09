namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----

            // TODO 1: declare a variable called userName that holds your name.
            string userName = "Pranish Poudel";

            // TODO 2: declare a variable called luckyNumber holding your
            int luckyNumber = 02;

            // TODO 3: print ONE line that reads exactly:
            //         Hello, <your name>! Your lucky number is <the number>.
            Console.WriteLine($"Hello {userName}! Your lucky number is {luckyNumber}");


            // ---- Task 2: constants ----

            // TODO 2: create a Circle object and print Circle.PI.
            Circle c1 = new Circle();

            // TODO 3: now write this on a line of its own:
            // Console.WriteLine(c1.PI); // error because const (PI) belongs to class not the object.
            Console.WriteLine(Circle.PI);
            // Circle.PI = 3.15;


                        // ---- Task 4: arrays and Array methods ----
            int[] numbers = { 42, 7, 19, 3, 88 };

            // TODO 8: print the numbers in their original order on one
            //         line, separated by commas.
            Console.WriteLine($"Original: {string.Join(", ", numbers)}");

            // TODO 9: sort them ascending with Array.Sort, then print the
            //         line again.
            Array.Sort(numbers);
            Console.WriteLine($"Sorted: {string.Join(", ", numbers)}");

            // TODO 10: reverse them with Array.Reverse, then print again.
            Array.Reverse(numbers);
            Console.WriteLine($"Reversed: {string.Join(", ", numbers)}");

            // TODO 11: print each element on its own line using a for loop,
            //          showing the index as well as the value.
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"[{i}] = {numbers[i]}");
            }

            // TODO 12: use Array.IndexOf to find the position of 19 and
            //          print it. Then look up 100 and print that too.
            Console.WriteLine($"IndexOf(19) = {Array.IndexOf(numbers, 19)}");
            Console.WriteLine($"IndexOf(100) = {Array.IndexOf(numbers, 100)}");


            // ---- Task 5: DateTime and TimeSpan ----
            DateTime birthDate = new DateTime(2004, 3, 15);

            // TODO 13: declare a DateTime holding the current date and time, called today.
            DateTime today = DateTime.Now;

            // TODO 14: subtract birthDate from today. The result is a
            //          TimeSpan — name it ageSpan.
            //          Subtracting two DateTimes gives you a TimeSpan, so
            //          there is nothing to convert explicitly.
            TimeSpan ageSpan = today - birthDate;
            // Console.WriteLine($"{ageSpan}");

            // TODO 15: work out the age in whole years from the TimeSpan and store it in an int called years.
            //          ageSpan.TotalDays / 365.25 gives a decimal number of
            //          years — cast it to int to drop the fraction.
            int years = (int)(ageSpan.TotalDays / 365);

            // TODO 16: print your birth date, today's date, your age in years, and your birth date plus 10 days.
            Console.WriteLine($"Birth date : {birthDate.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Today      : {today.ToString("yyyy-MM-dd")}");
            Console.WriteLine($"Total days : {(int)ageSpan.TotalDays}");
            Console.WriteLine($"Age        : {years} years");
            Console.WriteLine($"Birth + 10 days : {birthDate.AddDays(10).ToString("yyyy-MM-dd")}");


            // ---- Task 6: List<T> and Dictionary<K,V> ----
            List<string> fruits = new() { "Apple", "Mango", "Banana" };

            // TODO 17: add one more fruit to the end of the list.
            fruits.Add("grape");

            // TODO 18: remove one fruit from the list.
            fruits.Remove("Mango");

            // TODO 19: print every remaining fruit on its own line using a
            //          foreach loop.
            foreach (string fruit in fruits)
            {
                Console.WriteLine(fruit);
            }

            // TODO 20: declare a Dictionary<int, string> called byId whose
            //          keys are 1, 2 and 3 and whose values are fruit names.
            Dictionary<int, string> byId = new Dictionary<int, string>
            {
                {1, "Apple"},
                {2, "Mango"},
                {3, "Banana"}
            };

            // TODO 21: add a fourth entry, then print every key-value pair
            //          using a foreach loop over the dictionary.
            byId.Add(4, "Orange");
            foreach (KeyValuePair<int, string> item in byId)
            {
                Console.WriteLine($"{item.Key} -> {item.Value}");
            }
        }
    }
}