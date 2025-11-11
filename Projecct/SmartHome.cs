using System;
public delegate void StateChangedEventHandler(bool isOn);
public class SmartLight
{
    private bool _isOn = false;
    public int Brightness { get; set; } = 100;
    public event StateChangedEventHandler? OnStateChanged;
    public bool IsOn
    {
        get => _isOn;
        private set
        {
            if (_isOn != value)
            {
                _isOn = value;
                OnStateChanged?.Invoke(_isOn);
            }
        }
    }
    public void TurnOn(string message)
    {
        IsOn = true;
        Console.WriteLine($"[Лампочка] Включена (триггер: движение)");
    }

    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine($"[Лампочка] Выключена (прошло время без движения)");
    }
    public void Toggle()
    {
        IsOn = !IsOn;
    }
}