public delegate void TemperatureEventHandler(string messege);
public delegate void MotionEventHandler(string messege);
public class TemperatureSensore
{
    public event TemperatureEventHandler OnOverheat;
    public void CheckTemperature(int currentTemp) {
        if (currentTemp > 30) {
            OnOverheat?.Invoke($"!!Температура критическая: {currentTemp}°C!");
        }
    }
    public class MotionSensor {
        public event MotionEventHandler OnMotionDetected;
        public void DetectMotion(bool isMotion) {
            if (isMotion) {
                OnMotionDetected?.Invoke("!!обнаруженно движение в коридоре!");
            }
        }
    }
    public class Notifier {
        public static void SendTemperatureAlert(string massage) {
            Console.WriteLine($"[Уведомление] {massage} ");

        }
        public static void LogMotionEvent(string massage) {
            Console.WriteLine($"[Лог] {massage} (время: {DateTime.Now})");
        }
    }
    
}