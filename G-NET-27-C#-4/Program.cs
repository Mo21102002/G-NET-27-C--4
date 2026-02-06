#region Q1:


//class program
//{
//    static void Main()
//    {
//        String ProductList = "";
//        for (int i = 1; i <= 5000; i++)
//        {
//            ProductList += "PROD-" + i + ",";
//        }

//        Console.WriteLine(ProductList);
//    }
//}

#region Task A:
//The code is inefficient because strings in C# are immutable.
//This means that every time a string is modified, a new string object is created in memory.
#endregion

#region Task B:
//Use StringBuilder:
//using System.Diagnostics;
//using System.Reflection.Metadata;
//using System.Text;

//class program
//{
//    static void Main()
//    {
//        StringBuilder ProductList = new StringBuilder();
//        for (int i = 1; i <= 5000; i++)
//        {
//            ProductList.Append("PROD-");
//            ProductList.Append(i);
//            ProductList.Append(",");
//        }

//        Console.WriteLine(ProductList.ToString());
//    }
//}
#endregion

#region Task C:
//Use String:
//using System.Diagnostics;
//using System.Text;

//class Program
//{
//    static void Main()
//    {
//        Stopwatch sw = Stopwatch.StartNew();

//        string productList = "";
//        for (int i = 1; i <= 5000; i++)
//        {
//            productList += "PROD-" + i + ",";
//        }

//        sw.Stop();
//        Console.WriteLine("String Time: " + sw.ElapsedMilliseconds + " ms");
//    }
//}


////Use StringBuilder:



//using System.Diagnostics;
//using System.Text;

//class Program
//{
//    static void Main()
//    {
//        Stopwatch sw = Stopwatch.StartNew();

//        StringBuilder productList = new StringBuilder();
//        for (int i = 1; i <= 5000; i++)
//        {
//            productList.Append("PROD-").Append(i).Append(",");
//        }

//        sw.Stop();
//        Console.WriteLine("StringBuilder Time: " + sw.ElapsedMilliseconds + " ms");
//    }
//}

#endregion
#endregion

#region Q2:
//class Program
//{
//    static void Main()
//    {
//        Console.Write("Enter a age:");
//        int age = Convert.ToInt32(Console.ReadLine());
//        Console.Write("Enter day of week (1-7, where 6=Fri, 7=Sat): ");
//        int day = Convert.ToInt32(Console.ReadLine());

//        Console.Write("Do you have a student ID? (yes/no): ");
//        string studentInput = Console.ReadLine().ToLower();
//        bool isStudent = studentInput == "yes";

//        double price = 0;
//        string breakdown = "";

//        if(age<5)
//        {
//            price = 0;
//            breakdown = "Free for children under 5.";
//        }
//        else if(age >= 5 && age <= 12)
//        {
//            price = 30;
//            breakdown = "Child ticket: $10.";
//        }
//        else if (age > 13 && age <= 59)
//        {
//            price = 50;
//            breakdown = "Adult ticket: $20.";
//        }
//        else
//        {
//            price = 25;
//            breakdown = "Senior ticket: $15.";
//        }

//        if(price>0&&(day==6||day==7))
//        {
//            price += 10;
//            breakdown += "Weekend surcharge: +10 EGP\n";
//        }
//        if (price > 0 && isStudent)
//        {
//            double discount = price * 0.20;
//            price -= discount;
//            breakdown += $"Student discount (20%): -{discount} EGP\n";
//        }
//        Console.WriteLine("\n--- Price Breakdown ---");
//        Console.WriteLine(breakdown);
//        Console.WriteLine($"Final Ticket Price: {price} EGP");
//    }
//}
#endregion

#region Q3:
//Console.Write("Enter The FileExtention:");
//string fileExtention = Convert.ToString(Console.ReadLine());

//string fileType;

//switch (fileExtention.ToLower())
//{
//    case ".pdf":
//        fileType = "PDF Document";
//        break;
//    case ".jpg":
//    case ".jpeg":
//    case ".png":
//        fileType = "Image File";
//        break;
//    case ".docx":
//    case ".doc":
//        fileType = "Word Document";
//        break;

//    case ".xlsx":
//    case ".xls":
//        fileType = "Excel Document";
//        break;
//    default:
//        fileType = "Unknown File Type";
//        break;
//}
//Console.WriteLine($"The file type for extension '{fileExtention}' is: {fileType}");

#endregion

#region Q4:

//Console.Write("Enter the temperature in Celsius: ");
//int temperatiure = Convert.ToInt32(Console.ReadLine());

//string weatherAdvice =
//    temperatiure switch
//    {
//        < 0 => "Freezing! Stay indoors.",
//        < 15 => "Cold. Wear a jacket.",
//        < 25 => "Pleasant weather.",
//        < 35 => "Warm. Stay hydrated.",
//        _ => "Hot! Avoid sun exposure."
//    };

//Console.WriteLine(weatherAdvice);

#endregion

#region Q5:
//using System;
//using static System.Formats.Asn1.AsnWriter;

//class Program
//{
//    static void Main()
//    {
//        string password;
//        int attempts = 0;
//        bool isValid;

//        do
//        {
//            isValid = true;
//            bool hasUppercase = false;
//            bool hasDigit = false;
//            bool hasSpace = false;

//            Console.Write("Enter password: ");
//            password = Console.ReadLine();

//            attempts++;

//            // Check length
//            if (password.Length < 8)
//            {
//                Console.WriteLine("- Password must be at least 8 characters long.");
//                isValid = false;
//            }

//            // Check characters using foreach
//            foreach (char c in password)
//            {
//                if (char.IsUpper(c))
//                    hasUppercase = true;

//                if (char.IsDigit(c))
//                    hasDigit = true;

//                if (char.IsWhiteSpace(c))
//                    hasSpace = true;
//            }

//            if (!hasUppercase)
//            {
//                Console.WriteLine("- Password must contain at least one uppercase letter.");
//                isValid = false;
//            }

//            if (!hasDigit)
//            {
//                Console.WriteLine("- Password must contain at least one digit.");
//                isValid = false;
//            }

//            if (hasSpace)
//            {
//                Console.WriteLine("- Password must not contain spaces.");
//                isValid = false;
//            }

//            if (!isValid && attempts < 5)
//            {
//                Console.WriteLine("Please try again.\n");
//            }

//        } while (!isValid && attempts < 5);

//        if (isValid)
//        {
//            Console.WriteLine("Password accepted!");
//        }
//        else
//        {
//            Console.WriteLine("Account locked");
//        }
//    }
//}

#endregion

#region Q6:
//(a):

//class Program
//{
//    static void Main()
//    {
//        int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };

//        Console.WriteLine("Failing scores (below 50):");
//        foreach (int score in scores)
//        {
//            if (score < 50)
//            {
//                Console.WriteLine(score);
//            }
//        }
//    }
//}

//(b):

using System.Collections.Generic;

//class Program
//{
//    static void Main()
//    {
//        int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
//        foreach (int score in scores)
//        {

//            if (score > 90)
//            {
//                Console.WriteLine("First score above 90:"+ score);
//                break;
//            }
//        }
//    }
//}

//(c):

//class Program
//{
//    static void Main()
//    {
//        int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
//        int sum = 0;
//        int count = 0;

//        foreach (int score in scores)
//        {
//            if (score >= 40) // exclude absent students
//            {
//                sum += score;
//                count++;
//            }
//        }

//        double average = (double)sum / count;
//        Console.WriteLine("Class average (excluding absent students): " + average);
//    }
//}

//(d):
//class Program
//{
//    static void Main()
//    {
//        int[] scores = { 85, 42, 91, 67, 55, 78, 39, 88, 72, 95, 60, 48 };
//        int countA = 0, countB = 0, countC = 0, countD = 0, countF = 0;

//        foreach (int score in scores)
//        {
//            if (score >= 90)
//                countA++;
//            else if (score >= 80)
//                countB++;
//            else if (score >= 70)
//                countC++;
//            else if (score >= 60)
//                countD++;
//            else
//                countF++;
//        }

//        Console.WriteLine("\nGrade Distribution:");
//        Console.WriteLine("A (90-100): " + countA);
//        Console.WriteLine("B (80-89): " + countB);
//        Console.WriteLine("C (70-79): " + countC);
//        Console.WriteLine("D (60-69): " + countD);
//        Console.WriteLine("F (Below 60): " + countF);

//    }
//}

#endregion


