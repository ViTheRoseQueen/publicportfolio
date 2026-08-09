/* Variables are used to store data in a program. In C#, you must declare a variable before you can use it. A variable declaration specifies the type of data the variable will hold, as well as its name.

string firstName = "Violet"; // This line of code declares a variable named firstName of type string and initializes it with the value "Violet".

 Strings should be in Camel Case, which means the first letter of the variable name is lowercase, and the first letter of each subsequent word is uppercase. For example, firstName is in Camel Case, while FirstName is in Pascal Case.

char userOperation = 'A'; // This line of code declares a variable named userOperation of type char and initializes it with the value 'A'.

int gameScore = 100; // This line of code declares a variable named gameScore of type int and initializes it with the value 100.

decimal particlesPerMillion = 0.000001m; // This line of code declares a variable named particlesPerMillion of type decimal and initializes it with the value 0.000001m. The 'm' suffix indicates that the value is a decimal literal.

bool processedCustomer = true; // This line of code declares a variable named processedCustomer of type bool and initializes it with the value true.
*/ 

// string firstName;
// firstName = "Violet"; // This line of code assigns the value "Violet" to the variable firstName.

// string firstName;
// "Violet" = firstName; // This line of code throws an error because the variable firstName is on the right side of the assignment operator, which is not allowed. The variable must be on the left side of the assignment operator. "=" is the assignment operator, which assigns the value on the right side to the variable on the left side.
// "CS0131: The left-hand side of an assignment must be a variable, property or indexer" is the error message that is thrown when you try to assign a value to a variable that is on the right side of the assignment operator.

// int firstName; // This line of code throws an error because the variable firstName is already declared as a string, and you cannot declare a variable with the same name but a different type. The variable name must be unique within its scope.

// "CS0029: Cannot implicitly convert type 'string' to 'int'" is the error message that is thrown when you try to declare a variable with the same name but a different type.

//string firstName;
//firstName = "Violet";
// Console.WriteLine(firstName); // This line of code prints the value of the variable firstName to the console. The Console.WriteLine method is used to output text to the console, and it automatically adds a new line after the text.

 /* string firstName;
firstName = "Violet";
Console.WriteLine(firstName);
firstName = "Vi";
Console.WriteLine(firstName);
*/

// var message = "Hello World!"; // This line of code declares a variable named message using the var keyword, which allows the compiler to infer the type of the variable based on the value assigned to it. In this case, the type of message is inferred to be string because it is initialized with a string literal.

string firstName = "Violet";
int messageCount = 3;
decimal temperature = 34.4m;

Console.WriteLine("Hello " + firstName + "! You have " + messageCount + " new messages. The current temperature is " + temperature + " degrees Celsius."); // This line of code prints a message to the console that includes the values of the variables firstName, messageCount, and temperature. The + operator is used to concatenate the string literals and variable values into a single string that is printed to the console.

// End result should be "Hello Violet! You have 3 new messages. The current temperature is 34.4 degrees Celsius."