using System;

public delegate void TemperatureTooHighEventHandler(int temperature);

public class Thermometer
{
    public event TemperatureTooHighEventHandler? TemperatureTooHigh;

    public void Measure(int value)
    {
        Console.WriteLine($"Измерена температура: {value}°C");

        if (value > 100)
        {
            TemperatureTooHigh?.Invoke(value);
        }
    }
}