// write to console to tell the user what to do
Console.WriteLine("Type in a message, and it'll be echoed back 3 times.");

// declare the variable for storing the user input

// camelCase
string UserInput;

UserInput = Console.ReadLine(); // comes from the modules

//string interpolation
Console.Write($"{UserInput}            {UserInput}                {UserInput}");

//echo 3 times

/*
Console.WriteLine(UserInput);
Console.WriteLine(UserInput);
Console.WriteLine(UserInput); // repeats user input 3 times
*/
Console.Write(UserInput + " "+ UserInput + " "+ UserInput);