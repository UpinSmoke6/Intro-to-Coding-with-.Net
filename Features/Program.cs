Console.Title = "Features";
Console.WriteLine("Please Enter Text");
string strText = Console.ReadLine(); // Read user input from the console

if (String.IsNullOrWhiteSpace(strText))
{
    Console.WriteLine("\nYou did not enter any text.");
}
else
{
    Console.WriteLine ($"\nText Found: {strText}\n");
    Console.WriteLine ($"Text Length: {strText.Length}");
    string query = strText.StartsWith("C#") ? "Does" : "Does not";
    Console.WriteLine($"Text {query} start with \'C#\'");
    query = strText.EndsWith("steps") ? "Does" : "Does not";
    Console.WriteLine($"Text {query} end with \'steps\'");
    query = strText.Contains("easy") ? "Does" : "Does not";
    Console.WriteLine($"Text {query} contain \'easy\'");
}
Console.ReadKey(); //keep the console window open until a key is pressed.