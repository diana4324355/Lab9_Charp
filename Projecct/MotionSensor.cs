using System;

public class MotionSensor
{
    public event MotionEventHandler? OnMotionDetected;

    public void DetectMotion(bool motionDetected)
    {
        if (motionDetected)
        {
            OnMotionDetected?.Invoke($"Обнаружено движение в коридоре! (время: {DateTime.Now})");
        }
        else
        {
            Console.WriteLine("Движение не обнаружено");
        }
    }
}