using System; // Imports the System namespace for console input and output.

class Program // Declares the main class of the program.
{ // Begins the class body.
    static void Main() // Declares the program's entry point.
    { // Begins the Main method body.
        int marks; // Declares a variable to store the student's marks.
        string input; // Declares a variable to store the raw user input.
        bool isValid; // Declares a flag to track whether the input is valid.

        do // Starts a loop that repeats until valid input is entered.
        { // Begins the loop body.
            Console.Write("Enter your marks: "); // Prompts the user to enter their marks.
            input = Console.ReadLine(); // Reads the input entered by the user.
            isValid = int.TryParse(input, out marks); // Tries to convert the input to an integer.
            if (!isValid) // Checks whether the input was invalid.
            { // Begins the invalid-input block.
                Console.WriteLine("Please enter a valid number."); // Tells the user to enter a valid number.
            } // Ends the invalid-input block.
        } while (!isValid); // Repeats the loop while the input is invalid.

        if (marks >= 50) // Checks whether the marks meet the admission threshold.
        { // Begins the admission block.
            Console.WriteLine("Admission granted."); // Displays a message for admitted students.
        } // Ends the admission block.
        else // Handles the case where the marks are below the threshold.
        { // Begins the rejection block.
            Console.WriteLine("Admission denied."); // Displays a message for rejected students.
        } // Ends the rejection block.
    } // Ends the Main method.
} // Ends the class.
