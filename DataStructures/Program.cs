using System.Collections.Generic;
using DataStructures;




Console.WriteLine($@"Select which app to use.
1. Car App
2. Car Wash App
");
string action = Console.ReadLine();

if (action == "1")
{
    CarApp.CarProgram();
} else if (action == "2")
{
    CarWash.CarWashApp();
}
else
{
    Console.Write("Bye");
}