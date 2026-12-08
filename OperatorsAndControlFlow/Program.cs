namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1 ----
            Console.WriteLine("---- Task 1 ----");
            // TODO 1: start with 10 points
                // TODO 2: add 5 using +=, then double using *=
                // TODO 3: compare final points with 25 using >= and print the bool
                // TODO 4: use points++ and ++points in two separate expressions
            int points = 10;
            points += 5;
            points *= 2;
            int finalPoints = points;
            Console.WriteLine("The final points is: " + finalPoints);
            bool isTrue = finalPoints >= 25;
            Console.WriteLine("Atleast 25 points: " + isTrue);
            int points1 = points++;
            Console.WriteLine("points++ returns: " + points1 + " points is now: " + points);
            int points2 = ++points;
            Console.WriteLine("++points returns: " + points2 + " points is now: " + points);

            // ---- Task 2 ----
            Console.WriteLine("\n---- Task 2 ----");
            int marks = 10;                  // TODO 1: change these two values to test
            int attendance = 20;

            // TODO 2: grade A for 80+, B for 65–79, C for 50–64, otherwise Fail
            string grade = "";
            if (marks>=80)
            {
                grade = "A";
            }
            else if (marks>=65)
            {
                grade = "B";
            }
            else if (marks>=50)
            {
                grade = "C";
            }
            else
            {
                grade = "Fail";
            }
            // TODO 3: eligible when marks >= 50 AND attendance >= 75
            bool isEligible = marks >= 50 && attendance >= 75;

            Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine($"Pass eligible: {isEligible}");

            Console.WriteLine("\n---- Task 3 ----");
            // ---- Task 3 ----
            int choice = 2;                  // TODO 1: test with 1, 3 and 9
            Console.WriteLine("Library Menu");
            Console.WriteLine("1. Borrow   2. Return   3. Renew");
            Console.WriteLine($"Selected choice: {choice}");

            // TODO 2: switch on choice with cases 1, 2, 3 and a default
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You selcted Borrow.");
                    break;
                case 2:
                    Console.WriteLine("You selected Return.");
                    break;
                case 3:
                    Console.WriteLine("You selected Renew.");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
                // output: Playing the game?
            string? userName = null ;     
            string displayname = userName ?? "Guest";    // TODO 3: ?? displays "Guest"
            // TODO 4: ??= assigns "Guest" only when userName is null
            Console.WriteLine($"Display name = {displayname}");

            userName ??= "Guest";
            Console.WriteLine($"username after?? = : {userName}");
                   // ---- Task 4: Weekly Attendance ----
            int[] dailyAttendance = { 20, 22, 21, 24, 23 }; // TODO 1: Monday to Friday
            int total = 0;

            Console.WriteLine("Daily attendance:");          // TODO 2: foreach
            foreach (int present in dailyAttendance)
            {
                Console.WriteLine($"  {present}");
                total += present;
            }
            Console.WriteLine($"Total attendance: {total}");

            for (int i = 0; i < dailyAttendance.Length; i++) // TODO 3: for with an index
            {
                Console.WriteLine($"Day {i + 1}: {dailyAttendance[i]}");
            }

            int countdown = 3;                               // TODO 4: while
            while (countdown >= 1)
            {
                Console.WriteLine(countdown);
                countdown--;
            }

            bool runAgain = false;                           // TODO 5: do-while runs once
            do
            {
                Console.WriteLine("Attendance recorded");
            }
            while (runAgain);

            Console.WriteLine();

            // ---- Task 5: Exam Hall Seat Labels ----
            int seatCount = 0;
            for (int row = 1; row <= 3; row++)               // TODO 1: nested for loops
            {
                for (int seat = 1; seat <= 4; seat++)
                {
                    Console.WriteLine($"Row {row} - Seat {seat}");
                    seatCount++;
                }
            }
            Console.WriteLine($"Total seats: {seatCount}");

            Console.Write("Loop values: ");                  // TODO 2: continue skips 5, break stops at 8
            for (int i = 1; i <= 10; i++)
            {
                if (i == 5)
                {
                    continue;
                }
                if (i == 8)
                {
                    break;
                }
                Console.Write($"{i} ");
            }
            Console.WriteLine();

            Console.WriteLine();

            // ---- Task 6: Simple Division Calculator ----
            Console.Write("Enter the first integer: ");       // TODO 1: read two strings
            string firstInput = Console.ReadLine() ?? "";
            Console.Write("Enter the second integer: ");
            string secondInput = Console.ReadLine() ?? "";

            try                                             // TODO 2: parse and divide
            {
                int first = int.Parse(firstInput);
                int second = int.Parse(secondInput);
                int result = first / second;
                Console.WriteLine($"Result: {result}");
            }
            catch (FormatException)                          // TODO 3: bad number text
            {
                Console.WriteLine("Error: please enter whole numbers only.");
            }
            catch (DivideByZeroException)                     // TODO 3: division by zero
            {
                Console.WriteLine("Error: cannot divide by zero.");
            }
            finally                                           // TODO 4: always runs
            {
                Console.WriteLine("Calculation complete");
            }
        }
    }
}
