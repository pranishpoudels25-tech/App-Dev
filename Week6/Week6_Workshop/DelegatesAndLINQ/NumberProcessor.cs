namespace DelegatesAndLINQ
{
    public static class NumberProcessor
    {
        // TODO: ProcessNumbers(int[] numbers, Func<int, bool> condition)
        public static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
        {//loop the array, print each number where condition(number) is true
            foreach (int number in numbers)
            {
                if (condition(number))
                {
                    Console.WriteLine(number);
                }
            } 
        }
        
    }
}