//switch case version

calculatorApp();


void calculatorApp()
{

    try
    {

        //variable list
        int firstNumber = 0;
        int secondNumber = 0;
        int result = 0;
        int operationchoice = 0;

        //function calls

        inputs();
        operations();

        //functions

        void inputs()
        {

            Console.WriteLine("Type in your first number: ");

            firstNumber = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Type in your second number: ");

            secondNumber = Convert.ToInt32(Console.ReadLine());
        }

        void operations()
        {

            int choice = 0;

            //output text - all possible choices for input from user
            Console.WriteLine("Choose an operation by entering a number from the following list: ");
            Console.WriteLine("1 - Addition");
            Console.WriteLine("2 - Subtraction");
            Console.WriteLine("3 - Divide");
            Console.WriteLine("4 - Multiply");

            //receive user input
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {

                case 1:
                    result = firstNumber + secondNumber;
                    Console.WriteLine($"Adding {firstNumber} to {secondNumber} equals {result}");
                    break;

                case 2:
                    result = firstNumber - secondNumber;
                    Console.WriteLine($"Subtracting {firstNumber} from {secondNumber} equals {result}");
                    break;

                case 3:
                    result = firstNumber / secondNumber;
                    Console.WriteLine($"Divide {firstNumber} by {secondNumber} equals {result}");
                    break;

                case 4:
                    result = firstNumber * secondNumber;
                    Console.WriteLine($"Multiplying {firstNumber} by {secondNumber} equals {result}");
                    break;

                default:
                    Console.WriteLine("Invalid operation.");
                    return;

            }
            Console.WriteLine($"Result: {result}");
        }

    }
    catch (FormatException ex)
    {
        //when input is not valid
        Console.WriteLine("Please enter a valid number.");
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"You cannot divide by zero");
    }
    finally
    {
        Console.WriteLine("Operation completed.");
    }
 }