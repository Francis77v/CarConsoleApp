namespace DataStructures;

public class Car
{
    public Car(int carId, string carName, string carColor)
    {
        this.carId = carId;
        this.carName = carName;
        this.carColor = carColor;
    }

    public int carId { get; set; }
    public string carName { get; set; }
    public string carColor { get; set; }
}