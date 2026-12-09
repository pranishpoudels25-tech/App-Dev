namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
            // int points = 10;
            // Console.WriteLine("Initial poitns: " + points);

            // points += 5; // adding 5 using pre-increment
            // points *= 2; // doubling the points.
            // Console.WriteLine("Final poitns: " + points);

            // Console.WriteLine("Is the final points is >= 25 ? "+ (points>=25));

            // int postInc = points++;
            // Console.WriteLine($"points++ returned {postInc}; points is now {points}");

            // int preInc = ++points;
            // Console.WriteLine($"++points returned {preInc}; points is now {points}");

            // Task 2
            // int marks = 40;
            // int attendance = 90;

            // string grade = "";

            // if (marks>80){grade = "A";}
            // else if (65<= marks &&  marks<=79){grade = "B";}
            // else if (50<= marks &&  marks<=64){grade = "C";}
            // else {grade = "F";}

            // bool isEligible = false;

            // if( marks>=50 && attendance>=75){isEligible=true;}
            // else {isEligible=false;}

            // Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
            // Console.WriteLine($"Grade: {grade}");
            // Console.WriteLine($"Pass eligible: {isEligible}");


            // Task 3
            // int choice = 2;
            // Console.WriteLine("Library Menu");
            // Console.WriteLine("1. Borrow   2. Return   3. Renew");
            // Console.WriteLine($"Selected choice: {choice}");

            // switch (choice)
            // {
            //     case 1:
            //         Console.WriteLine("Selected - Borrow.");
            //         break;
            //     case 2:
            //         Console.WriteLine("Selected - Return.");
            //         break;
            //     case 3:
            //         Console.WriteLine("Selected - Renew.");
            //         break;
            //     default:
            //         Console.WriteLine("Invalid choice.");
            //         break;

            // }

            // string? userName = null;
            // Console.WriteLine("Display name: "+(userName ?? "Guest"));

            // Console.WriteLine($"userName before using '??=': {userName}");
            // userName ??= "Guest";
            // Console.WriteLine($"userName after using '??=': {userName}");


            // Task 4
            // int[] dailyAttendance = { 20, 22, 21, 24, 23 }; 
            // int total = 0;

            // foreach (int item in dailyAttendance)
            // {
            //     Console.WriteLine(item);
            //     total += item;
            // }
            // Console.Write("Total attendance: "+total);
            // Console.WriteLine();

            // for (int i = 0; i < dailyAttendance.Length; i++)
            // {
            //     Console.WriteLine($"Day {i+1} : {dailyAttendance[i]}");
            // }
            // Console.WriteLine();

            // int count = 3;
            // while (count>=1)
            // {
            //     Console.WriteLine(count);
            //     count--;
            // }

            // bool runAgain = false;
            // do
            // {
            //     Console.WriteLine("Attendance recorded");
            // } while (runAgain);


            // Task 5
            // TODO 1: nested for loops printing "Row 1 - Seat 1" to "Row 3 - Seat 4"
            // TODO 1: count and print the total number of seats
            // Console.Write("Loop values: ");
            // int seatCount = 0;

            // for (int row = 1; row <= 3; row++)
            // {
            //     for (int seat = 1; seat <= 4; seat++)
            //     {
            //         Console.WriteLine($"Row {row} - Seat {seat}");
            //         seatCount++;
            //     }
            // }
            // Console.WriteLine($"Total seats: {seatCount}");

            
            // // TODO 2: for 1 to 10, continue at 5 and break at 8
            // for (int i = 1; i <= 10; i++)
            // {
            //     if (i == 5)
            //     {
            //         continue;                // skip 5
            //     }
            //     if (i == 8)
            //     {
            //         break;                   // break at 8
            //     }
            //     Console.Write($"{i} ");
            // }
            // Console.WriteLine();


            // Task 6
            // TODO 1: ask for two integers with Console.ReadLine()
            Console.Write("Enter the first integer: ");
            string firstInt = Console.ReadLine() ?? "";
            Console.Write("Enter the second integer: ");
            string secondInt = Console.ReadLine() ?? "";
            // TODO 2: inside try, int.Parse both inputs and divide first by second
            try
            {
                int first = int.Parse(firstInt);
                int second = int.Parse(secondInt);
                int result = first / second; 
                Console.WriteLine(first +" Divided by " + second + " is: " + result);
            } 
            // TODO 3: catch FormatException and DivideByZeroException separately
            catch (FormatException)
            {
                Console.WriteLine("Error: please enter whole numbers only.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: cannot divide by zero.");
            }
            // TODO 4: finally prints "Calculation complete"
            finally
            {
                Console.WriteLine("Calculation complete");
            }
            

        }
    }
}