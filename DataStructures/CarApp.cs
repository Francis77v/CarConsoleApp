namespace DataStructures;

public static class CarApp
{
    public static void CarProgram()
    {
        Stack<Car> carStack = new Stack<Car>();
        Stack<Car> redoCarStack = new Stack<Car>();
        carStack.Push(new Car(1, "Toyota", "Red"));
        carStack.Push(new Car(2, "Egg", "Black"));
        carStack.Push(new Car(3, "Bug", "White"));
        carStack.Push(new Car(4, "Nissan", "Pink"));
        carStack.Push(new Car(5, "Tundra", "Yellow"));
        carStack.Push(new Car(6, "Kia", "Green"));
        carStack.Push(new Car(7, "Byd", "Blue"));

        bool condition = true;

        while (condition)
        {
            Console.WriteLine($@"What do you want to do?
1. Add car.
2. Undo.
3. Redo.
4. Peek car.
");
            string action = Console.ReadLine();

            switch (action)
            {
                case "1":
                    var lastCar = carStack.Peek();
                    Console.Write("Enter Car Name: ");
                    string carName = Console.ReadLine();
                    Console.Write("Enter Car Color: ");
                    string carColor = Console.ReadLine();
                    int id = lastCar.carId + 1;
                    carStack.Push( new Car(id, carName, carColor));
            
                    break;
                case "2":
                    var undo = carStack.Pop();
                    redoCarStack.Push(undo);
                    break;
                case "3":
                    var redo = redoCarStack.Pop();
                    carStack.Push(redo);
                    break;
                case "4":
                    var car = carStack.Peek();
                    Console.WriteLine($"{car.carId} : {car.carName}");
                    break;
                default:
                    Console.WriteLine("Invalid action.");
                    break;
            }
        }
    }
}