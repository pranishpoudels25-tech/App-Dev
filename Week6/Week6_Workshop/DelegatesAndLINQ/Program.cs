namespace DelegatesAndLINQ
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1 ----
            // Rectangle rectangle = new Rectangle();
            // rectangle.Length = 10;
            // rectangle.Breadth = 5;

            // Console.WriteLine(rectangle.ShowDetails());
            // Console.WriteLine($"Area: {rectangle.GetArea()}");
            // Console.WriteLine($"Perimeter: {rectangle.GetPerimeter()}");
            // Console.WriteLine();

            // Task 2
            // Part A
            // List<int> numbers = [1,2,3,4,5];
            // var square = numbers.Select(n => n*n);
            // Console.WriteLine($"Original Numbers: [{string.Join(",", numbers)}], Squared Numbers: [{string.Join(",", square)}]");

            // Part B
            // List<Book> books = [
            //     new Book("Rich Dad Poor Dad", "Robert T. Kiyosaki", 1200),
            //     new Book("Man's Search For Meaning", "Viktor E. Frankl", 1100),
            //     new Book("The Art Of Laziness", "Library Mindset", 1000),
            //     new Book("White Nights", "Fyodor Dostoevsky", 318),
            //     new Book("Metamorphisis", "Franz Kafka", 240),
            // ];

            // var premiumBooks = books.Where(b => b.Price > 1000);

            // Console.WriteLine("Premium books: ");
            // foreach (Book book in premiumBooks)
            // {
            //     Console.WriteLine($"{book.Title} By {book.Author} - Rs. {book.Price}");
            // }

            //Part C
            // List<Student> students = [
            //     new Student("Pranish Poudel"),
            //     new Student("Sandip Khatri"),
            //     new Student("Rojan Shrestha"),
            //     new Student("Utshab Kandel"),
            //     new Student("Hrishab Gurung"),
            //     new Student("Prakash Gurung"),
            //     new Student("Shreshkar Gurung"),
            //     new Student("Sachin Gurung"),
            //     new Student("Kushal Palikhe"),
            //     new Student("Pranav Poudel"),
            // ];

            // var sorted = students.Select(s=>s.Name).OrderBy(name=>name);
            // Console.WriteLine($"Students with AAA Scholarship: {string.Join(", ", sorted)}");

            //Task 3
            //Part A
            // List<CashierSales> sales =
            // [
            //     new CashierSales("Ram", 18450),
            //     new CashierSales("Shyam", 11400),
            //     new CashierSales("Hari", 8900),
            //     new CashierSales("Sita", 5500),
            //     new CashierSales("Geeta", 13450)
            // ];

            // Console.WriteLine($"Cashiers: {sales.Count()}, Total sales: Rs. {sales.Sum(s=>s.SalesAmount)}");
            // Console.WriteLine($"Highest: Rs. {sales.Max(s=>s.SalesAmount)} \nLowest: Rs. {sales.Min(s=>s.SalesAmount)} \nAverage: Rs. {sales.Average(s=>s.SalesAmount)}");

            //Part B
            // List<Applicant> applicants = [
            //     new Applicant("Falano", 18),
            //     new Applicant("Dimkano", 16),
            //     new Applicant("Falano 2", 22),
            //     new Applicant("Dimkano 2", 14),
            // ];

            // bool anyUnder18 = applicants.Any(a=> a.Age < 18);
            // bool allAbove16 = applicants.All(a => a.Age > 16);

            // Console.WriteLine($"Are there any applicants under 18 => {anyUnder18}");
            // Console.WriteLine($"Are all applicants above 16 => {allAbove16}");

            //Part C
            // List<Song> songs = [
            //     new Song("Diet Mountain Dew", 226),
            //     new Song("The Rare Occasions", 194),
            //     new Song("Self Aware", 180),
            //     new Song("Rasputin ", 280),
            //     new Song("Too Sweet", 249),
            // ];

            // Console.WriteLine($"First song: {songs.First().Describe()}");
            // Console.WriteLine($"Last song: {songs.Last().Describe()}");
            // Console.WriteLine($"First song above 4min: {songs.FirstOrDefault(s=>s.DurationSeconds > 240) ?.Describe() ?? "none"}");
            // Console.WriteLine($"First song above 10min: {songs.FirstOrDefault(s=>s.DurationSeconds > 600) ?.Describe() ?? "none"}");

            // Task 4
            // List<TourBooking> bookigns = [
            //     new TourBooking("Ram", "Thailand", 45000, 2, true),
            //     new TourBooking("Shyam", "Mustang", 20000, 4, false),
            //     new TourBooking("Hari", "Bangkok", 40000, 5, true),
            //     new TourBooking("Sita", "Kathmandu", 9000, 4, false),
            //     new TourBooking("Geeta", "Bali", 80000, 6, true),
            //     new TourBooking("Falano", "Chitwan", 6000, 1, false),
            // ];

            // var expensiveTours = bookigns.Where(b=>b.Price>10000);
            // var longTours = bookigns.Where(b=> b.DurationInDay >4);
            // var premiumTours = bookigns.Where(b=>b.Price > 10000 && b.DurationInDay > 4);

            // Console.WriteLine($"Tours above Rs. 10000: {string.Join(",", expensiveTours.Select(b=>b.Destination))}");
            // Console.WriteLine($"Tours longer than 4 days: {string.Join(",", longTours.Select(b=>b.Destination))}");

            // // ---- Task 5 ----
            // var report = premiumTours
            //     .Select(b => new
            //     {
            //         b.CustomerName,
            //         b.Destination,
            //         Category = b.IsInternational ? "International" : "Domestic",
            //         b.Price
            //     })
            //     .OrderBy(r => r.Category)
            //     .ThenBy(r => r.Price);
            
            // Console.WriteLine("--- Market analysis report ---");
            // foreach (var row in report)
            // {
            //     Console.WriteLine($"{row.CustomerName,-8} {row.Destination,-10} {row.Category,-14} Rs. {row.Price}");
            // }
            // Console.WriteLine();

            //Task 6
            // //Part 1
            // Calculate cal = Calculator.Add;
            // Console.WriteLine($"Add(1,1) = {cal(1,1)}");

            // cal = Calculator.Subtract;
            // Console.WriteLine($"Subtract(1,1) = {cal(1,1)}");

            // // ---- Task 6, part 2 ----
            // double originalPrice = 5000;
            // Console.WriteLine($"Original price: Rs. {originalPrice}");
            // Console.WriteLine($"Festival (20% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.FestivalDiscount)}");
            // Console.WriteLine($"Seasonal (10% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.SeasonalDiscount)}");
            // Console.WriteLine($"No discount: Rs. {Pricing.CalculateFinalPrice(originalPrice, Discount.NoDiscount)}");
            // Console.WriteLine($"Lambda (30% off): Rs. {Pricing.CalculateFinalPrice(originalPrice, p => p * 0.70)}");
            // Console.WriteLine();

            // ---- Task 7 ----
            int[] sampleNumbers = [5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15];

            Console.WriteLine("Even numbers:");
            NumberProcessor.ProcessNumbers(sampleNumbers, n => n % 2 == 0);

            Console.WriteLine("Numbers greater than 10:");
            NumberProcessor.ProcessNumbers(sampleNumbers, n => n > 10);

        }
    }
}