// Console.WriteLine("Hello\nWorld!"); // This line of code prints the string "Hello" followed by a new line and then "World!" to the console. The "\n" is an escape sequence that represents a new line character, which causes the text following it to be printed on a new line. The Console.WriteLine method is used to output text to the console, and it automatically adds a new line after the text.

// Console.WriteLine("Hello\tWorld!"); // This line of code prints the string "Hello" followed by a tab space and then "World!" to the console. The "\t" is an escape sequence that represents a tab character, which creates a horizontal space between the two words. The Console.WriteLine method is used to output text to the console, and it automatically adds a new line after the text.

// Console.WriteLine("Hello "World" !"); (Command throws an error because double quotes are used for strings, and the string contains double quotes. To include double quotes within a string, you can use the escape sequence \" to represent a double quote character.).

// Console.WriteLine("Hello \"World\" !"); // This line of code prints the string "Hello "World" !" to the console. The escape sequence \" is used to include double quotes within the string, allowing the string to be printed correctly without causing a syntax error. The Console.WriteLine method is used to output text to the console, and it automatically adds a new line after the text.

// You cannot use a backslash for file paths in C# because the backslash is an escape character. To represent a backslash in a string, you can use a double backslash (\\) or use the @ symbol before the string to create a verbatim string literal.

// Console.WriteLine("C:\\Users\\User\\Documents\\file.txt"); // This line of code prints the file path "C:\Users\User\Documents\file.txt" to the console. The double backslashes (\\) are used to represent a single backslash in the string, allowing the file path to be printed correctly without causing a syntax error. The Console.WriteLine method is used to output text to the console, and it automatically adds a new line after the text.

// Console.WriteLine("Generating Invoices for customer \"SakuraStorm Industries\" ... \n");
// Console.WriteLine("Invoice: 1021\t\t Complete!");
// Console.WriteLine("Invoice: 1022\t\t Complete!");
// Console.Write("\nOutput Directory:\t");
// Console.Write(@"c:\invoices");

// Console.WriteLine(@" c:\source\repos
//         (This is where your code goes)");
// This line of code prints the string " c:\source\repos\n        (This is where your code goes)" to the console. The @ symbol before the string creates a verbatim string literal, which allows the backslashes in the file path to be treated as literal characters rather than escape characters. The Console.WriteLine method is used to output text to the console, and it automatically adds a new line after the text.

// Kon'nichiwa World
// Console.WriteLine("\u3053\u3093\u306B\u3061\u306F World!"); // This line of code prints the string "こんにちは World!" to the console. The escape sequences \u3053, \u3093, \u306B, and \u3061 represent the Unicode characters for the Japanese greeting "こんにちは" (Kon'nichiwa), which means "Hello" in English. The Console.WriteLine method is used to output text to the console, and it automatically adds a new line after the text.

// To generate Japanese invoices:
// Nihon no seikyū-sho o seisei suru ni wa:
// Console.Write("\n\n\u65e5\u672c\u306e\u8acb\u6c42\u66f8\u3092\u751f\u6210\u3059\u308b\u306b\u306f\uff1a\n\t");
// User command to run an application
// Console.WriteLine(@"c:\invoices\app.exe -j");


//==============================================================================================

// String Interpolation
// String interpolation is a feature in C# that allows you to embed expressions within string literals, making it easier to create formatted strings. Instead of using concatenation with the + operator, you can use the $ symbol before the string and include expressions inside curly braces {}. The expressions will be evaluated and their values will be inserted into the string at runtime.

//string firstName = "Violet";
//string message = $"Hello {firstName}!"; // This line of code declares a variable named message and initializes it with a string that includes the value of the variable firstName using string interpolation. The $ symbol before the string indicates that it is an interpolated string, and the expression {firstName} will be replaced with the value of the variable firstName at runtime.
//Console.WriteLine(message); // This line of code prints the value of the variable message to the console. The Console.WriteLine method is used to output text to the console, and it automatically adds a new line after the text.

/* int version = 11;
string updateText = "Update to Windows";
string message = $"{updateText} {version}!";
Console.WriteLine(message); */

/* string projectName = "First-Project";
Console.WriteLine($@"C:\Output\{projectName}\Data");
*/


string projectName = "ACME";

string russianMessage = "\u041f\u043e\u0441\u043c\u043e\u0442\u0440\u0435\u0442\u044c \u0440\u0443\u0441\u0441\u043a\u0438\u0439 \u0432\u044b\u0432\u043e\u0434";

Console.WriteLine("View English Output: " + $@"C:\Excercise\{projectName}\data.txt");
Console.WriteLine($"{russianMessage}: " + $@"C:\Excercise\{projectName}\ru-RU\data.txt");