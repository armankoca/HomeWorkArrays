/*
 * Create an array of three names.
 * Ask the user which number to select.
 * When the user gives a number, return that name.
 * Make sure to check for invalid numbers.
 */

string[] names = { "Alice", "Bob", "Charlie" };
Console.Write("Select a number (1-3): ");
bool isValid = int.TryParse(Console.ReadLine(), out int index);
if (!isValid || index < 1 || index > names.Length)
{
    Console.WriteLine("Invalid number. Please select a number between 1 and 3.");
}
else
{
    Console.WriteLine($"You selected: {names[index - 1]}");
}