using HelloWorld.Math;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;

namespace HelloWorld
{
    public enum ShippingMethod
    {
        RegularAirMail = 1,
        RegisteredAirMail = 2,
        Express = 3
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World");
            byte number = 2;
            int count = 10;
            float totalPrice = 20.78f;
            char character = 'A';
            string firstName = "Zaid";
            bool isWorking = false;

            var number2 = 2;
            var character2 = 'B';

            Console.WriteLine(number);
            Console.WriteLine(count);
            Console.WriteLine(totalPrice);
            Console.WriteLine(character);
            Console.WriteLine(firstName);
            Console.WriteLine(isWorking);
            Console.WriteLine(number2);
            Console.WriteLine(character2);

            Console.WriteLine("{0} {1}", byte.MinValue, byte.MaxValue);

            const float Pi = 3.14f;
            Console.WriteLine(Pi);

            //implicit type conversion
            //byte b = 1;
            //int i = b;
            //Console.WriteLine(i);

            //int i = 1;
            //byte b = (byte)i;
            //Console.WriteLine(b);

            //int i = 1000;
            //byte b = (byte)i;
            //Console.WriteLine(b);

            //var number = "1234";
            //int i = Convert.ToInt32(number);
            //Console.WriteLine(i);

            /*
            try
            {
                var number = "1234";
                byte b = Convert.ToByte(number);
                Console.WriteLine(b);
            }
            catch (Exception)
            {

                Console.WriteLine("The number could not be converted to a byte");
            }
            */

            /*
            try
            {
                string str = "true";
                bool b = Convert.ToBoolean(str);
                Console.WriteLine(b);
            }
            catch (Exception)
            {

                Console.WriteLine("The number could not be converted to a byte");
            }
            */

            //var a = 10;
            //var b = 3;
            //Console.WriteLine((float)a / (float)b);
            //Console.WriteLine(a < b);
            //Console.WriteLine(a != b);

            //int num = 1000;
            //byte b = (byte) num;
            //Console.WriteLine(b);

            //Person john = new Person();
            ////var john = new Person();
            //john.firstName = "John";
            //john.lastName = "Smith";
            //john.introduce();


            //Calculator calculator = new Calculator();
            //var result = calculator.Add(1, 2);
            //Console.WriteLine(result);


            //int[] number = new int[3];
            ////var number = new int[3];
            //number[0] = 1;

            //Console.WriteLine(number[0]);
            //Console.WriteLine(number[1]);
            //Console.WriteLine(number[2]);

            //var names = new string[3] { "Jack", "John", "Mary" };
            //Console.WriteLine(names[0]);
            //Console.WriteLine(names[1]);
            //Console.WriteLine(names[2]);

            //int i = 1;
            //Int32 j = 1;
            //Console.WriteLine(i);
            //Console.WriteLine(j);


            ////string firstName = "Mohd";
            //var firstName = "Mohd";

            //string lastName = "Zaid";  // we can use sting keyword. The string keyword in C# maps to String class in .Net framework
            ////String lastName = "Zaid";  // here we used String keyword from .Net framework, where String is a class in System Namespace.

            //var fullName = firstName + " " + lastName;
            //var myFullName = string.Format("My name is {0} {1}", firstName, lastName); //Format is a static method of String class in .Net framework and it can be accessed direcly with class name without creating the objects.
            //Console.WriteLine(fullName);
            //Console.WriteLine(myFullName);

            //var names = new string[3] { "John", "Jack", "Mary" };
            //var formattedNames = string.Join(",", names);
            //Console.WriteLine(formattedNames);


            ////verbanium string
            //var text = "Hi John\nLook into the following paths\nc:\\folder1\\folder2\nc:\\folder3\\folder4";
            //Console.WriteLine(text);
            /*
            var text2 = @"Hi John
Look into the following paths
c:\folder1\folder2
c:\folder3\folder4";
            Console.WriteLine(text2);
            */

            //var method = ShippingMethod.Express;
            //Console.WriteLine((int)method);

            //var methodId = 3;
            //Console.WriteLine((ShippingMethod)methodId);

            //var methodName = "Express";
            //var shippingMethod = (ShippingMethod)Enum.Parse(typeof(ShippingMethod), methodName);
            //Console.WriteLine(shippingMethod);


            //var a = 10;
            //var b = a;
            //b++;
            //Console.WriteLine(string.Format("a: {0}, b: {1}", a, b));

            //var array1 = new int[3] { 1, 2, 3 };
            //var array2 = array1;
            //array2[0] = 0;
            //Console.WriteLine(string.Format("array1[0]: {0}, array2[0]: {1}", array1[0], array2[0]));

            //int hour = 10;
            //if (hour > 0 && hour < 12)
            //    Console.WriteLine("It's morning");
            //else if (hour >= 12 && hour < 18)
            //    Console.WriteLine("It's afternoon");
            //else
            //    Console.WriteLine("it's evening");

            //bool isGoldCustomer = true;
            //float price = (isGoldCustomer) ? 19.95f : 29.95f;
            //Console.WriteLine(price);

            //var season = Season.Autumn;
            //switch (season)
            //{
            //    case Season.Autumn:
            //        Console.WriteLine("It's Autumn and a beautiful season");
            //        break;

            //    case Season.Summer:
            //        Console.WriteLine("It's perfect to go to beach");
            //        break;

            //    default:
            //        Console.WriteLine("I dont understand that season!");
            //        break;
            //}

            //for (int i = 1; i <= 10; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            //for (var i = 10; i >= 1; i--)
            //{
            //    if(i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}

            ////for each loop
            //var name = "John Smith";
            //for (var i = 0; i < name.Length; i++)
            //{
            //    Console.WriteLine(name[i]);
            //}

            //var name = "John Smith";
            //foreach (var character in name)
            //{
            //    Console.WriteLine(character);
            //}

            //var numbers = new int[] { 1, 2, 3, 4 };
            //foreach (var number in numbers)
            //{
            //    Console.WriteLine(number);
            //}

            ////Demo while loops
            //var i = 0;
            //while(i <= 10)
            //{
            //    if(i % 2 == 0)
            //        Console.WriteLine(i);
            //    i++;
            //}


            //while (true)
            //{
            //    Console.Write("Type your name: ");
            //    var input = Console.ReadLine();

            //    if (String.IsNullOrWhiteSpace(input))
            //        break;
            //    Console.WriteLine("@Echo: " + input);
            //}


            //// Random class
            //var random = new Random();
            //for (var i = 0; i < 10; i++)
            //{
            //    Console.Write((char)random.Next(97, 123));
            //}

            //var random = new Random();
            //const int passwordLength = 10;
            //var buffer = new char[passwordLength];
            //for (var i = 0; i < passwordLength; i++)
            //    buffer[i] = (char)('a' + random.Next(0, 26));

            //var password = new String(buffer);  // converting array into string
            //Console.WriteLine(password);

            // PROFRAM 1:
            //int count = 0;
            //for (var i = 1; i <= 100; i++)
            //{
            //    if (i % 3 == 0)
            //    {
            //        count++;
            //    }
            //}
            //Console.WriteLine(count);


            // PROGRAM 2:
            //int sum = 0;
            //while (true)
            //{
            //    Console.WriteLine("Enter a number or ok");
            //    var input = Console.ReadLine();
            //    if (input == "ok" || String.IsNullOrWhiteSpace(input))
            //        break;
            //    sum = sum + Convert.ToInt32(input);
            //}
            //Console.WriteLine(sum);


            // PROGRAM 3:
            //Console.Write("Enter a number: ");
            //var number = Convert.ToInt32(Console.ReadLine());
            //var factorial = 1;
            //for (var i = number; i >= 1; i--)
            //{
            //    factorial = factorial * i;
            //}
            //Console.WriteLine(factorial);


            // PROGRAM 4:
            //var random = new Random();
            //var randNumber = random.Next(1, 10);    //Next(min, max) method generates a random integer. minValue → inclusive (included), maxValue → exclusive (not included)
            //var isWon = false;
            //Console.WriteLine("The secret number between 1 to 10 is: " + randNumber);
            //for (var i = 1; i <= 4; i++)
            //{
            //    Console.WriteLine("Guess the Number: ");
            //    var guessedNumber = Convert.ToInt32(Console.ReadLine());
            //    if (guessedNumber == randNumber)
            //    {
            //        Console.WriteLine("You Won!");
            //        isWon = true;
            //        break;
            //    }
            //}
            //if (!isWon)
            //    Console.WriteLine("You Lost!");


            // PROGRAM 5:
            //Console.Write("Enter numbers separated by commas: ");
            //var input = Console.ReadLine();
            //var numbers = input.Split(',');  //Split(','): takes one string and splits it into multiple strings wherever it finds a comma (,). return array of string
            //var max = Convert.ToInt32(numbers[0]);
            //for (var i = 1; i < numbers.Length; i++)
            //{
            //    var number = Convert.ToInt32(numbers[i]);

            //    if (number > max)
            //        max = number;
            //}
            //Console.WriteLine($"Largest number: {max}");

            // PROGRAM 6:
            //Console.Write("Enter a number between 1 to 10: ");
            //var number = Console.ReadLine();
            //if (Convert.ToInt32(number) >= 1 && Convert.ToInt32(number) <= 10)
            //    Console.WriteLine("Valid");
            //else
            //    Console.WriteLine("Invalid");

            //// PROGRAM 7:
            //Console.WriteLine("Enter two numbers:");
            //var input = Console.ReadLine().Split(' ');
            //int a = int.Parse(input[0]);   //int.Parse() converts a string that contains digits into an integer.
            //int b = int.Parse(input[1]);
            //if (a > b)
            //    Console.WriteLine(a);
            //else
            //    Console.WriteLine(b);


            // PROGRAM 8:
            //Console.Write("Enter the speed limit: ");
            //var speedLimit = int.Parse(Console.ReadLine());
            //Console.Write("Enter the speed of car: ");
            //var speedCar = int.Parse(Console.ReadLine());
            //int demeritPoints = 0;
            //if (speedCar > speedLimit)
            //{
            //    demeritPoints = demeritPoints + ((speedCar - speedLimit) / 5);
            //    Console.WriteLine("Your demerit Points are: " + demeritPoints);
            //    if (demeritPoints > 12)
            //        Console.WriteLine("License Suspended");
            //}
            //else
            //    Console.WriteLine("Ok");


            //// ARRAYS:
            ////int[] numbers = new int[] { 3, 5, 6, 4, 99, 6 };
            //var numbers = new[] { 3, 5, 6, 4, 99, 6 };

            //// Length
            //Console.WriteLine("Length: " + numbers.Length);

            ////IndexOf()
            //var index = Array.IndexOf(numbers, 6);
            //Console.WriteLine(index);

            //// Clear()  -> setting items to zero (for integer array)
            //Array.Clear(numbers, 0, 2);
            //foreach (var n in numbers)
            //{
            //    Console.WriteLine(n);
            //}

            //// Copy()
            //int[] another = new int[3];
            //Array.Copy(numbers, another, 3);
            //Console.WriteLine("Effects of Copy(): ");
            //foreach (var n in another)
            //    Console.WriteLine(n);

            //// Sort()
            //Console.WriteLine("Effects of Sort(): ");
            //Array.Sort(numbers);
            //foreach (var n in numbers)
            //    Console.WriteLine(n);

            //// Reverse()
            //Console.WriteLine("Effects of Reverse(): ");
            //Array.Reverse(numbers);
            //foreach (var n in numbers)
            //    Console.WriteLine(n);


            //var numbers = new List<int>() { 1, 2, 3, 4 };
            //numbers.Add(1);
            //numbers.AddRange(new int[3] { 5, 6, 7 });
            //foreach (var number in numbers)
            //{
            //    Console.WriteLine(number);
            //}
            //Console.WriteLine();
            //Console.WriteLine("Index of 1: " + numbers.IndexOf(1));
            //Console.WriteLine("Last Index of 1: " + numbers.LastIndexOf(1));

            //Console.WriteLine("Count: " + numbers.Count);

            //numbers.Remove(1);  // remove only first 1
            //foreach (var number in numbers)
            //    Console.WriteLine(number);

            ////// #Note: we cant remove list elements inside foreach loop
            //foreach (var number in numbers)
            //{
            //    if (number == 1)
            //        numbers.Remove(number);
            //}

            //foreach (var number in numbers)
            //    Console.WriteLine(number);

            //for (var i = 0; i < numbers.Count; i++)
            //{
            //    if (numbers[i] == 1)
            //        numbers.Remove(numbers[i]);
            //}
            //foreach (var number in numbers)
            //    Console.WriteLine(number);

            //numbers.Clear();
            //Console.WriteLine("Count: " + numbers.Count);



            //// PROGRAM 1:
            //var friends = new List<string>();

            //while (true)
            //{
            //    Console.Write("Enter a name (press Enter to finish): ");
            //    var input = Console.ReadLine();

            //    // stop when user presses Enter without typing anything
            //    if (string.IsNullOrWhiteSpace(input))
            //        break;

            //    friends.Add(input);
            //}

            //// Display message based on number of names
            //if (friends.Count == 0)
            //{

            //}
            //else if (friends.Count == 1)
            //{
            //    Console.WriteLine(friends[0] + " likes your post.");
            //}
            //else if (friends.Count == 2)
            //{
            //    Console.WriteLine(friends[0] + ", " + friends[1] + " likes your post.");
            //}
            //else
            //{
            //    Console.WriteLine($"{friends[0]}, {friends[1]} and {friends.Count - 2} others like your post.");
            //}


            // PROGRAM 2:

            //Console.Write("Enter a name: ");
            //var name = Console.ReadLine();

            //// convert string to a character array
            //var characterArray = name.ToCharArray();

            //// reverse the array
            //Array.Reverse(characterArray);

            //string reversedName = new String(characterArray);
            //Console.WriteLine(reversedName);


            // PROGRAM 3:
            //var numbers = new List<int>();
            //while (numbers.Count < 5)
            //{
            //    Console.Write("Enter a number: ");
            //    var input = Convert.ToInt32(Console.ReadLine());
            //    if (numbers.Contains(input))
            //    {
            //        Console.WriteLine("Error! This number has already been entered. Please try again");
            //    }
            //    else
            //    {
            //        numbers.Add(input);
            //    }
            //}
            //// sort the numbers
            //numbers.Sort();
            //Console.WriteLine("Sorted Numbers: ");
            //foreach (var number in numbers)
            //    Console.WriteLine(number);


            //// PROGRAM 4:
            //var numbers = new List<int>();
            //while(true)
            //{
            //    Console.Write("Enter a number or type 'Quit' to exit: ");
            //    var input = Console.ReadLine();
            //    if (input == "Quit")
            //        break; 
            //    else
            //    {
            //        numbers.Add(Convert.ToInt32(input));
            //    }
            //}
            //// creating list of unique numbers
            //var uniqueNumbers = new List<int>();
            //foreach(var number in numbers)
            //{
            //    if(!uniqueNumbers.Contains(number))
            //        uniqueNumbers.Add(number);
            //}

            //uniqueNumbers.Sort();
            //Console.WriteLine("Sorted List  is: ");
            //foreach (var number in uniqueNumbers)
            //    Console.WriteLine(number);


            // PROGRAM 5:
            //while(true)
            //{
            //    Console.Write("Enter a list of comma-separated numbers: ");
            //    var input = Console.ReadLine();

            //    // check for empty input
            //    if (String.IsNullOrWhiteSpace(input))
            //    {
            //        Console.WriteLine("Invalid List");
            //        continue;
            //    }

            //    // convert input to a list of integers
            //    var numbers = new List<int>();
            //    var currentNumber = "";
            //    for(int i = 0; i < input.Length; i++)
            //    {
            //        char c = input[i];
            //        if(c == ',')
            //        {
            //            if(currentNumber != "")
            //            {
            //                numbers.Add(int.Parse(currentNumber));
            //                currentNumber = "";
            //            }
            //        }
            //        else if (c != ' ')
            //        {
            //            currentNumber = currentNumber + c;
            //        }
            //    }

            //    // Add the last number
            //    if (currentNumber != "")
            //        numbers.Add(int.Parse(currentNumber));

            //    if(numbers.Count < 5)
            //    {
            //        Console.WriteLine("Invalid List");
            //        continue;
            //    }

            //    numbers.Sort();
            //    Console.WriteLine("The 3 smallest numbers are: ");
            //    Console.WriteLine(numbers[0] + ", " + numbers[1] + ", " + numbers[2]);
            //    break;
            //}


            //DATE TIME 
            //var dateTime = new DateTime(2026, 5, 10);
            //var now = DateTime.Now;
            //var today = DateTime.Today;

            //Console.WriteLine(dateTime);
            //Console.WriteLine(now);
            //Console.WriteLine(today);

            //Console.WriteLine("Hours: " + now.Hour);
            //Console.WriteLine("Minutes: " + now.Minute);

            //var tomorrow = now.AddDays(1);
            //var yesterday = now.AddDays(-1);
            //Console.WriteLine(tomorrow);
            //Console.WriteLine(yesterday);

            //Console.WriteLine(now.ToLongDateString());
            //Console.WriteLine(now.ToShortDateString());
            //Console.WriteLine(now.ToLongTimeString());
            //Console.WriteLine(now.ToShortTimeString());
            //Console.WriteLine(now.ToString("yyyy-MM-dd HH:mm"));


            // TIME SPAN
            //var timeSpan = new TimeSpan(1, 2, 3);
            ////var timeSpan1 = new TimeSpan(1, 0, 0);
            //var timeSpan1 = TimeSpan.FromHours(1);
            //Console.WriteLine(timeSpan);
            //Console.WriteLine(timeSpan1);

            //var start = DateTime.Now;
            //var end = DateTime.Now.AddMinutes(2);
            //var duration = end - start;   // represent timespan of 2 minutes
            //Console.WriteLine("Durartion: " + duration);

            //// properties of timspan
            //Console.WriteLine("Minutes: " + timeSpan.Minutes);
            //Console.WriteLine("TotalMinutes: " + timeSpan.TotalMinutes);

            //// Add
            //Console.WriteLine("Add Example: " + timeSpan.Add(TimeSpan.FromMinutes(8)));
            //Console.WriteLine("Subtract Example: " + timeSpan.Subtract(TimeSpan.FromMinutes(2)));

            //// ToString
            //Console.WriteLine("ToString: " + timeSpan.ToString());

            //// Parse
            //Console.WriteLine("Parse: " + TimeSpan.Parse("01:02:03"));



            // STRINGS
            //var fullName = "Mohd Zaid ";
            //Console.WriteLine("Trim: '{0}'", fullName.Trim());
            //Console.WriteLine("ToUpper: '{0}'", fullName.Trim().ToUpper());


            //var index = fullName.IndexOf(' ');
            //var firstName = fullName.Substring(0, index);
            //var lastName = fullName.Substring(index + 1);
            //Console.WriteLine("FirstName: " + firstName);
            //Console.WriteLine("LastName: " + lastName);

            //var names = fullName.Split(' ');
            //Console.WriteLine("FirsName: " + names[0]);
            //Console.WriteLine("LastName: " + names[1]);

            //Console.WriteLine(fullName.Replace("Mohd", "Mohammad"));

            //if (String.IsNullOrEmpty(" ".Trim()))
            //    Console.WriteLine("Invalid");

            //if (String.IsNullOrWhiteSpace(" "))
            //    Console.WriteLine("Invalid");

            //var str = "25";
            //var age = Convert.ToByte(str);
            //Console.WriteLine(age);

            //float price = 29.95f;
            //Console.WriteLine(price.ToString("C0"));



            // SUMMARISING TEXT
            //var sentence = "This is going to be really really really really really long text.";
            //var summary = StringUtility.SummarizeText(sentence, 27);
            //Console.WriteLine(summary);



            // STRING BUILDER  --> Mutable string we can chage string on the go
            //var builder = new StringBuilder("Hello World")
            //.Append('-', 10)
            //.AppendLine()
            //.Append("Header")
            //.AppendLine()
            //.Append('-', 10)
            //.Replace('-', '+')
            //.Remove(0, 10)
            //.Insert(0, new string('-', 10));

            //Console.WriteLine(builder);

            //Console.WriteLine("First char: " + builder[0]);



            // PROBLEM 1:
            //Console.Write("Write few numbers separated by a hyphens: ");
            //var input = Console.ReadLine();

            //// split the input and convert into integers
            //var parts = input.Split('-');
            //var numbers = new List<int>();
            //foreach (var part in parts)
            //{
            //    numbers.Add(int.Parse(part));
            //}

            //bool isConsecutive = true;
            //// check consecutiveness
            //for (int i = 1; i < numbers.Count; i++)
            //{
            //    int diff = numbers[i] - numbers[i - 1];
            //    if (diff != 1 && diff != -1)
            //    {
            //        isConsecutive = false;
            //        break;
            //    }
            //}

            //if (isConsecutive)
            //    Console.WriteLine("Consecutive");
            //else
            //    Console.WriteLine("Not Consecutive");



            // PROBLEM 2:
            //Console.Write("Enter numbers separated by hyphens. ");
            //var input = Console.ReadLine();

            //// exit if no input is given:
            //if (string.IsNullOrWhiteSpace(input))
            //    return;

            //var parts = input.Split('-');
            //var numbers = new List<int>();

            //bool hasDuplicate = false;

            //foreach (var part in parts)
            //{
            //    int number = int.Parse(part);
            //    if(numbers.Contains(number))
            //    {
            //        hasDuplicate = true;
            //        break;
            //    }
            //    numbers.Add(number);
            //}
            //if(hasDuplicate)
            //{
            //    Console.WriteLine("Dupliate");
            //    foreach(var number in numbers) { Console.WriteLine(number); }
            //}


            // PROBLEM 3:
            //Console.Write("Enter time (24-hour format, e.g. 19:00): ");
            //var input = Console.ReadLine();

            //// empty input is invalid
            //if (string.IsNullOrWhiteSpace(input))
            //{
            //    Console.WriteLine("Invalid Time");
            //    return;
            //}

            //var parts = input.Split(':');

            //// must be exactly HH:MM
            //if (parts.Length != 2)
            //{
            //    Console.WriteLine("Invalid Time");
            //    return;
            //}

            //bool isHourValid = int.TryParse(parts[0], out var hour);
            //bool isMinuteValid = int.TryParse(parts[1], out var minute);

            //if (isHourValid && isMinuteValid && hour >= 0 && hour <= 23 && minute >= 0 && minute <= 59)
            //    Console.WriteLine("Ok");
            //else
            //    Console.WriteLine("Invalid Time");


            // PROBLEM 4:
            //Console.Write("Enter a few words separated by space: ");
            //var input = Console.ReadLine();

            //if (String.IsNullOrWhiteSpace(input))
            //    return;

            //var words = input.Split(' ');
            //var pascalCase = "";

            //var pascalCaseList = new List<string>();
            //foreach (var word in words)
            //{
            //    string lowerWord = word.ToLower();
            //    pascalCase += char.ToUpper(lowerWord[0]) + lowerWord.Substring(1);
            //    pascalCaseList.Add(pascalCase);
            //    pascalCase = "";
            //}
            //string result = String.Join(" ", pascalCaseList);
            //Console.WriteLine(result);


            // PROBLEM 5:
            //Console.Write("Enter a word: ");
            //var input = Console.ReadLine();
            //int vowelCount = 0;

            //for (int i = 0; i < input.Length; i++)
            //{
            //    if (input[i] == 'a' || input[i] == 'e' || input[i] == 'i' || input[i] == 'o' || input[i] == 'u' ||
            //        input[i] == 'A' || input[i] == 'E' || input[i] == 'I' || input[i] == 'O' || input[i] == 'U')
            //        vowelCount++;
            //}
            //Console.WriteLine(vowelCount);


            //other approach;
            //Console.Write("Enter a word: ");
            //var input = Console.ReadLine();

            //int vowelCount = 0;
            //string vowels = "aeiou";

            //foreach (var c in input.ToLower())
            //{
            //    if (vowels.Contains(c))
            //    {
            //        vowelCount++;
            //    }
            //}
            //Console.WriteLine(vowelCount);


            // Demo FILE and FILEINFO
            //var path = @"c:\somefile.jpg";
            //File.Copy(@"c:\temp\myfile.jpg", @"d:\temp\myfile.jpg", true);
            //File.Delete(path);
            //if(File.Exists(path))
            //{
            //    //
            //}
            //var content = File.ReadAllText(path);

            //var fileInfo = new FileInfo(path);
            //fileInfo.CopyTo("...");
            //fileInfo.Delete();
            //if(fileInfo.Exists)
            //{
            //    //
            //}


            // Demo: DIRECTORY and DERECTORY INFO
            //Directory.CreateDirectory(@"c:\\temp/folder1");
            //var files = Directory.GetFiles(@"c:\Projects\CSharpFundamentals", "*.sln*", searchOption: SearchOption.AllDirectories);
            //foreach (var file in files)
            //{
            //    Console.WriteLine(file);
            //}

            //var direcotries = Directory.GetDirectories(@"c:\Projects\CSharpFundamentals", "*.*", searchOption: SearchOption.AllDirectories);
            //foreach (var direcory in direcotries)
            //    Console.WriteLine(direcory);

            //Directory.Exists("...");

            //var directoryInfo = new DirectoryInfo("...");
            //directoryInfo.GetFiles();
            //directoryInfo.GetDirectories();


            //var path = @"C:\Projects\CSharpFundamentals\HelloWorld\HelloWorld.sln";

            //var dotIndex = path.IndexOf('.');
            //Console.WriteLine(path.Substring(dotIndex));
            //Console.WriteLine("Extension: " + Path.GetExtension(path));
            //Console.WriteLine("File Name: " + Path.GetFileName(path));
            //Console.WriteLine("File Name without Extension: " + Path.GetFileNameWithoutExtension(path));
            //Console.WriteLine("Directory Name: " + Path.GetDirectoryName(path));



            // PROBLEM 1:
            //var path = @"C:\Users\DELL\File1.txt";
            //if (!File.Exists(path))
            //{
            //    Console.WriteLine("File not found");
            //    return;
            //}

            //var text = File.ReadAllText(path);

            //// Split text into words using spaces and new lines
            //var words = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            //Console.WriteLine("Number of words:" + words.Length);


            // PROBLEM 2:
            //var path = @"C:\Users\DELL\File1.txt";
            //if (!File.Exists(path))
            //{
            //    Console.WriteLine("file not found");
            //    return;
            //}

            //var text = File.ReadAllText(path);
            //var words = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            //var longestWord = "";
            //foreach (var word in words)
            //{
            //    if (word.Length > longestWord.Length)
            //        longestWord = word;
            //}
            //Console.WriteLine("Longest Word: " + longestWord);


            // Ctrl+F5 -> Run without debug
            // F5 -> Run in the debug mode
            // Shift+F5 -> Stop the debug mode
            // F9 -> Breakpoint
            // F10 -> Step Over
            // F11 -> Step Into
            // Shift+F11 -> Step Out

            //Added Single line of Comment
            //Added Single line of comment from GitHub
            //Added Single line of comment from Local

        }

    }
}
