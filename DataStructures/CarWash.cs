namespace DataStructures;

public static class CarWash
{
    
    public static void CarWashApp()
    {
        Queue<Car> carQueue = new Queue<Car>();
        // list of washed car and still pending
        Stack<Car> carStack = new Stack<Car>();
        bool condition = true;
        while (condition)
        {
            Console.WriteLine($@"Which Action?
1. Add car to queue.
2. Wash next car.
3. View next car.
4. Display all car from queue.
5. Exit
");
            string action = Console.ReadLine();

            switch (action)
            {
                case "1":
                    var lastCar = carQueue.Count;
                    Console.Write("Car Name: ");
                    string carName = Console.ReadLine();
                    Console.Write("Car Color");
                    string carColor = Console.ReadLine();
                    int id = lastCar + 1;
                    carQueue.Enqueue( new Car(id, carName, carColor));
                    break;
                case "2":
                    if (carQueue.Count == 0)
                    {
                        Console.WriteLine("No car in queue yet.");
                        break;
                    }
                    var nextCar = carQueue.Dequeue();
                    carStack.Push( new Car(nextCar.carId, nextCar.carName, nextCar.carColor));
                    break;
                case "3":
                    if (carQueue.Count == 0)
                    {
                        Console.WriteLine("No car in queue yet.");
                        break;
                    }
                    var viewNextCar = carQueue.Peek();
                    Console.WriteLine(viewNextCar.carName);
                    break;
                case "4":
                    if (carQueue.Count == 0)
                    {
                        Console.WriteLine("No car in queue yet.");
                        break;
                    }
                    Console.WriteLine("Cars in queue");
                    foreach (var car in carQueue)
                    {
                        Console.WriteLine($"{car.carId} : {car.carName} -> {car.carColor}");
                    }
                    break;
                case "5":
                    // if (carStack.Count == 0)
                    // {
                    //     Console.WriteLine("No car is being washed");
                    //     break;
                    // }
                    // var carInWash = carStack.Peek();
                    condition = false;
                    // Console.WriteLine($"{carInWash.carId} : {carInWash.carName} -> {carInWash.carColor}");
                    break;
            }
        }
        
    }
}