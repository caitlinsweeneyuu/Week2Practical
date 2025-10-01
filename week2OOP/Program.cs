// See https://aka.ms/new-console-template for more information

void PrintMenu()
{
    Console.WriteLine("Please enter a valid option from below:");
    Console.WriteLine("1. Hello in French");
    Console.WriteLine("2. Hello in Spanish");
    Console.WriteLine("3. Hello in German");
    Console.WriteLine("4. Hello in Italian");
    Console.WriteLine("Exit application");
}

void InputOption()
{
    try
    {
        int userInput = Convert.ToInt32(Console.ReadLine());
    } 
    catch (Exception ex) 
    { 
        Console.WriteLine("Please enter a valid option");
    }
    
}

void GetMessage(int option)
{
    switch (option)
    {
        case 1:
            Console.WriteLine("Bonjour");
            break;
        case 2:
            Console.WriteLine("Hola");
            break;
        case 3:
            Console.WriteLine("Hallo");
            break;
        case 4:
            Console.WriteLine("Ciao");
            break;
        default:
            Console.WriteLine("Exiting application");
            break;

    }
}

void Main()
{
    PrintMenu();
    int option = InputOption();
    GetMessage(option);
}

