using static TemperatureSensore;

namespace Projecct
{
    internal class Program
    {
        public delegate void MessageHandler(string text);
        public delegate void NumberHandler(int number);
        static void Main(string[] args)
        {
            //string? name = null;
            //Console.WriteLine(name?.Length);
            //string? name2 = null;
            //string result = name ?? "Default";
            //Console.WriteLine(result);
            //int? number = null;
            //Console.WriteLine(number);
            //number = 10;
            //Console.WriteLine(number);
            //MessageHandler handler = ShowMessage;
            //handler("Hello");
            //NumberHandler handler2 = Double;
            //handler2 += Square;
            //handler2(15);
            //    Player player = new();
            //    player.OnDeath += PlayerDie;
            //    player.OnDeath += ShowGame;
            //    player.TakeDamage(100);
            //    var tempSensor = new TemperatureSensor();
            //    var motionSensor = new MotionSensor();

            //}
            //static void PlayerDie()
            //{
            //    Console.WriteLine("Враги победили!");
            //}
            //static void ShowGame()
            //{
            //    Console.WriteLine("Game Over");
            //}
            //static void Double(int num){
            //    Console.WriteLine($"Удвоенно: {num * 2}");
            //}
            //static void Square(int num)
            //{
            //    Console.WriteLine($"Квадрат: {num * num}");
            //}

            //static void ShowMessage(string message)
            //{
            //    Console.WriteLine($"Message: {message}");
            //}

            //var tempSensor = new TemperatureSensor();
            //var motionSensor = new MotionSensor();
            //var smartLight = new SmartLight();

            //tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
            //motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
            //motionSensor.OnMotionDetected += smartLight.TurnOn;

            //Симуляция работы датчиков
            //Console.WriteLine("Симуляция умного дома");

            //tempSensor.CheckTemperature(15);  
            //tempSensor.CheckTemperature(35);  

            //motionSensor.DetectMotion(false); 
            //motionSensor.DetectMotion(true); 

            //Имитация работы лампочки
            //Thread.Sleep(3000);
            //smartLight.TurnOff();

            //Console.WriteLine("\n" + new string('=', 50));
            //Console.WriteLine("ВЫПОЛНЕНИЕ САМОСТОЯТЕЛЬНЫХ ЗАДАНИЙ");
            //Console.WriteLine(new string('=', 50));

            //Задание 1
            MathTools math = new MathTools();
            Console.WriteLine($"Add(5, 3) = {math.Add(5, 3)}");
            Console.WriteLine($"Multiply(5, 3) = {math.Multiply(5, 3)}");

            // Задание 3 - Делегаты
            Logger logger = LogToConsole;
            logger("Тестовое сообщение через делегат");

            //Задание 4
            Thermometer thermometer = new Thermometer();
            thermometer.TemperatureTooHigh += (temp) =>
                Console.WriteLine($"ПРЕДУПРЕЖДЕНИЕ: Температура {temp}°C слишком высокая!");

            thermometer.Measure(95);  
            thermometer.Measure(105); 

            //Задание 5
            PrintLength("Hello World");
            PrintLength(null);

            //Задание 6
            Console.WriteLine("\n--- Задание 6 - Расширенный умный дом ---");
            SmartLight advancedLight = new SmartLight();
            advancedLight.OnStateChanged += (isOn) =>
                Console.WriteLine(isOn ? "Свет включён" : "Свет выключен");

            advancedLight.Toggle(); // Включить
            advancedLight.Toggle(); // Выключить
        }

        //Задание 3
        public delegate void Logger(string message);

        static void LogToConsole(string message)
        {
            Console.WriteLine($"[Лог] {message}");
        }

        //Задание 5
        static void PrintLength(string? input)
        {
            if (input != null)
            {
                Console.WriteLine($"Длина строки '{input}': {input.Length}");
            }
            else
            {
                Console.WriteLine("Строка отсутствует (null)");
            }
        }
    }
}
        
