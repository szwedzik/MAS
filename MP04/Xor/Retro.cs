namespace MP04.Xor;

public class Retro
{
    private Car _car;
    private List<Car> _cars = new List<Car>();

    public void addCar(Car car)
    {
        _cars.Add(car);
    }
    
    public void removeCar(Car car)
    {
        _cars.Remove(car);
    }
    
    public void ShowCars()
    {
        if(_cars.Count == 0)
        {
            Console.WriteLine("No cars to show");
            return;
        }
        
        foreach (var car in _cars)
        {
            Console.WriteLine(car);
        }
    }
    
}