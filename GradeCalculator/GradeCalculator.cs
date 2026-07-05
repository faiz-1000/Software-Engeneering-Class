using System; // import the System namespace for console input/output

class GradeCalculator // define a class named GradeCalculator
{
    static void Main() // main method: program entry point
    {
        Console.WriteLine("Enter your numeric grade (0-100):"); // ask the user for a grade
        string? input = Console.ReadLine(); // read the typed input from the console

        if (string.IsNullOrWhiteSpace(input)) // check whether the user entered anything
        {
            Console.WriteLine("No input provided. Please run the program again and enter a number."); // warn if input is missing
            return; // exit the program early
        }

        bool isValidNumber = double.TryParse(input, out double grade); // try to parse the input safely

        if (!isValidNumber || grade < 0 || grade > 100) // if parsing failed or grade is out of range
        {
            Console.WriteLine("Invalid grade. Please enter a number from 0 to 100."); // show an error message
            return; // exit the program early
        }

        string letterGrade; // declare a variable to hold the letter grade result

        if (grade >= 90) // if the numeric grade is 90 or above
            letterGrade = "A"; // assign an A
        else if (grade >= 80) // otherwise if the grade is 80 or above
            letterGrade = "B"; // assign a B
        else if (grade >= 70) // otherwise if the grade is 70 or above
            letterGrade = "C"; // assign a C
        else if (grade >= 60) // otherwise if the grade is 60 or above
            letterGrade = "D"; // assign a D
        else // otherwise for grades below 60
            letterGrade = "F"; // assign an F

        Console.WriteLine($"Your letter grade is: {letterGrade}"); // print the letter grade to the console
        Console.WriteLine("Press Enter to exit..."); // ask the user to press Enter before closing
        Console.ReadLine(); // wait for the user to press Enter
    }
}
