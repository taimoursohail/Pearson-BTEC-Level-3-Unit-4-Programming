namespace Unit4Programming;

public static class Program
{
    public static void Main(string[] args)
    {
        /* Understanding Data types and Variable Concept
           - Variables
            - Premitive Data Types (Actually Value Types)
            1) string
            2) int
            3) double
            4) char
            5) bool
         */

        /*
        string Name = "Taimour Sohail";
        string Address = "Bahria Town Karachi";
        string SchoolName = "Al-Nafi International College";
        int Age = 23;
        double latitude = 25.061284358312367;
        double longitude = 67.32018807120261;
        double[] coordinates = { latitude, longitude };
        char Gender = 'M';
        bool Student = true;


        Console.WriteLine("Name: " + Name + ", Address: " + Address + ", Age: " + Age + ", Location: " + latitude + "," + longitude + ", Single Char: " + Gender + ", Student: " + Student);
        Console.WriteLine();
        Console.WriteLine($"My is {Name}. I live in {Address} and I am {Age} Y/O, also I am student of {SchoolName} which is {Student}. \n My GPS coordinates: {coordinates[0]}, {coordinates[1]}");
        Console.WriteLine();

        // Type Casting:
        Console.WriteLine("Type Casting Lecture 👇");

        // --------Task 01

        int Count = 10;
        string Num = "100";
        int IntNum = Convert.ToInt32(Num);

        Console.WriteLine(IntNum - Count);

        // -------- Task 02 (Swap the Decimal Value )
        decimal Num1 = 10.2M; 
        int Num2 = 1;

        int Num3 = Convert.ToInt32(Num1);
        Num1 = Num2;
        Num2 = Num3;

        Console.WriteLine($"Variable1 = {Num1}, Variable2 = {Num2}");


        // -------- Task 03 (Change into Int)
        string CellNum = "03007836331";
        long NewNum = Convert.ToInt64(CellNum);

        Console.WriteLine("0"+NewNum);


        // -------- Task 04 (change into 0 / 1)
        bool gender = false;
        long answer = Convert.ToInt64(gender);

        Console.WriteLine(answer);

        // -------- Task 05 (Check the Case Sensitivity)
        int count1 = 100;
        int Count1 = 500;

        Console.WriteLine(Count1);

        // -------- Task 06 (Swap the Int Value)

        count1 = Count1;
        Console.WriteLine($"First Variable: {count1}, Second Variable: {Count1}");

        */

        /*

        // Append or String Concatination / Interpolation / String Methods (Assisgment task 01):

        Console.WriteLine("Concetination/Append Lecture 👇");
        Console.WriteLine();

        string Name = "TAIMOUR";
        string FatherName = "SOHAIL";
        string Cell = "03207882433";
        string Address = "Precinct 02 Bahria Town Karachi, Karachi";

        string HighestGrade = "Matric";
        int GraduationYear = 2022;
        string InstitueName = "White House Grammer School";

        string Vision = "To become Software Engineer";

        string Hobby1 = "Golfing";
        string Hobby2 = "Coding";

        string NextOfKin = "Brother";
        string ProgrammingLanguage = "C#";

        string Skill = "Website Development";
        int YearsOfExperiance = 1;

        Console.WriteLine("_______________________________");
        Console.WriteLine("     Personal Information      ");
        Console.WriteLine("_______________________________");
        Console.WriteLine("Name: " + Name.ToUpper());
        Console.WriteLine("Father Name: " + FatherName.ToUpper());
        Console.WriteLine("Cell Phone Number: " + Cell);
        Console.WriteLine("Address: " + Address);
        Console.WriteLine();

        Console.WriteLine("          Qualification        ");
        Console.WriteLine("_______________________________");
        Console.WriteLine($"Highest Qualification is {HighestGrade} and had completed in {GraduationYear} at {InstitueName}.");
        Console.WriteLine();

        Console.WriteLine("            Vision             ");
        Console.WriteLine("_______________________________");
        Console.WriteLine(Vision);
        Console.WriteLine();

        Console.WriteLine("            Hobbies            ");
        Console.WriteLine("_______________________________");
        Console.WriteLine($"My Hobbies are {Hobby1} and {Hobby2}");
        Console.WriteLine();

        Console.WriteLine("          Next of Kin          ");
        Console.WriteLine("_______________________________");
        Console.WriteLine($"My next of Kin is my {NextOfKin}");
        Console.WriteLine();

        Console.WriteLine("          Experience           ");
        Console.WriteLine("_______________________________");
        Console.WriteLine($"I am learning {ProgrammingLanguage} programming language.");
        Console.WriteLine();

        Console.WriteLine("             Skills            ");
        Console.WriteLine("_______________________________");
        Console.WriteLine($"I have {YearsOfExperiance} years of experiance in {Skill} field");
        Console.WriteLine();

        */

        /*

        // Understand the Array Concept:

        // datatype [] VariabaleName = new datatype[number of values] {element1, element2, element3, ...}; --- > (Basic Syntax)

        // Method 1
        // Declare an arrays;
        int[] numbers = new int[3] { 1, 2, 3 };
        string[] cars = new string[3] { "Ford", "Nissan", "Daihatsu" };

        Console.WriteLine($"Method 1 Numbers are {numbers[0]}, {numbers[1]}, {numbers[2]}");
        Console.WriteLine($"Method 1 String hold {cars[0]}, {cars[1]}, {cars[2]} elements");


        Console.WriteLine();
        // Method 2
        // Declare an arrays;
        int[] Numbers;
        string[] Cars;

        // Allocate memory for arrays;
        Numbers = new int[5];
        Cars = new string[5];

        // Assigning their Values in arrays;
        Numbers = [100, 200, 300, 400, 500];
        Cars = ["Volvo", "BMW", "Toyota", "Subaru", "Kia"];

        Console.WriteLine($"Method 2 Numbers are {Numbers[0]}, {Numbers[1]}, {Numbers[2]}, {Numbers[3]}, and {Numbers[4]}");
        Console.WriteLine($"Method 2 String hold {Cars[0]}, {Cars[1]}, {Cars[2]}, {Cars[3]}, and {Cars[4]} elements");

        Console.WriteLine();

        // Arrays can be without memory allocation:
        string[] names = { "Taimour", "Maaz", "Taha" };
        Console.WriteLine($"Name Array hold {names[0]}, {names[1]}, and {names[2]} elements");
        
        Console.WriteLine();
        */

        /* Understand the Loop Concept:
          
            Tasks. 
                Loop
                1) 100 to 10
                2) 10 20 30 to 1000
                3) 2,4,8,16,32,64
                4) 35,20,15,10
                5) print ur name 10 times => String Data type Task
                6) print 0,100,200,300    

        */

        // For Loop
        
        string[] ColorName = new string[5] { "Red", "Green", "Blue", "Black", "White" };
        int FirstColor = ColorName.IndexOf("Red");


        Console.WriteLine("---- String Data type Task ----");

        for (int i = 0; i < ColorName.Length; i++)
        {
            Console.WriteLine(ColorName[i]);
        }

        Console.WriteLine();


        Console.WriteLine("---- Numbers Data type Task ----");

        int[] counts = new int[1001];
        
        for (int a = 0; a <= 1000; a++)
        {
            counts[a] = a; // for array new value assigment, "var[indexnumber] = newvalue"
            
            //Console.WriteLine(counts[a]);
        }

        // 1

        Console.WriteLine("NEW TASK 01");

        for (int NewTask1 = 100; NewTask1 >= 0; NewTask1--)
        {
            Console.WriteLine(counts[NewTask1]);
        }


        // 2

        Console.WriteLine("NEW TASK 02");

        for (int NewTask2 = counts[10]; NewTask2 <= 1000; NewTask2 = NewTask2 + 10)
        {
            Console.WriteLine(counts[NewTask2]);
        }


        // 3
        Console.WriteLine("NEW TASK 03");

        for (int NewTask3 = 2; NewTask3 <= 64; NewTask3 = NewTask3 + 2)
        {
            Console.WriteLine(counts[NewTask3]);
        }

        // 4
        Console.WriteLine("NEW TASK 04");

        for (int NewTask4 = 35; NewTask4 >= 10; NewTask4 = NewTask4 - 5)
        {
            if ( NewTask4 == 30 || NewTask4 == 25)
            {
                continue;
            }
            Console.WriteLine(counts[NewTask4]);
        }

        // 5
        Console.WriteLine("NEW TASK 05");

        string MyName = "Taimour Bin Sohail";

        for (int NewTask5 = 0; NewTask5 <= 10; NewTask5++)
        {
            Console.WriteLine(MyName);
        }

        // 6
        Console.WriteLine("NEW TASK 06");

        for (int NewTask6 = 0; NewTask6 <= 300; NewTask6 = NewTask6 + 100)
        {
            Console.WriteLine(counts[NewTask6]);

        }

        Console.ReadLine();
    }
}
