


// if(6 >= 3)
// {
//     Console.WriteLine("Hello, World!");
// }



// string namn = Console.ReadLine().ToLower();

// if (namn == "kalleanka")
// {
//     Console.WriteLine("welcome");

// }



// username == "kalleanka" || password == "12345

/*Console.WriteLine("Enter username:");
string username = Console.ReadLine();

Console.WriteLine("Enter password:");
string password = Console.ReadLine();

if (username == "kalleanka" && password == "12345")
{
    Console.WriteLine("Welcome!");
    Console.ReadLine();
}
else
{
    Console.WriteLine("Wrong username or password");
    Console.ReadLine();
}

Console.ReadLine(); 


// for (int i = 0; i < 32; i++)
// {
    // Console.WriteLine("hello, world gng");
// }

// Console.ReadKey()


string password = "";

while (password != "12345")
{
    Console.WriteLine("enter yo pass cuh");
    password = Console.ReadLine();

    if (password != "12345")
    {
        Console.WriteLine("fuh nah cuh");
        Console.ReadLine();

    }

}

Console.WriteLine("come in bruh yo ass is hella late");

Console.ReadLine();



Console.WriteLine("Skriv ett nummer:");

string text = Console.ReadLine();

if (int.TryParse(text, out int nummer))
{
    int resultat = nummer * 2;
    Console.WriteLine(resultat);
}
else
{
    Console.WriteLine("det där är inte en siffra!");
}

Console.ReadLine();*/

int x = 5;

while (x != 0)
{
    Console.WriteLine("skriv ett random nummer");
    string y = Console.ReadLine();

    int z = 1;

    int.TryParse(y, out z);

    if (z > 5)
    {
        Console.WriteLine("högre än 5 cuh");
    }

    x--;

}
Console.ReadLine();









