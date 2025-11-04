using System;

class Program
{
    static void Main()
    {
        double temperaturaCelsjusz = 25;
        double temperaturaFahrenheit = temperaturaCelsjusz * 9 / 5 + 32;
        double temperaturaCelsjuszPonownie = (temperaturaFahrenheit - 32) * 5 / 9;

        Console.WriteLine($"Temperatura w Celsjuszach: {temperaturaCelsjusz:F2}°C");
        Console.WriteLine($"Temperatura w Fahrenheitach: {temperaturaFahrenheit:F2}°F");
        Console.WriteLine($"Po przeliczeniu z powrotem: {temperaturaCelsjuszPonownie:F2}°C");

        if (temperaturaCelsjusz < 0)
        {
            Console.WriteLine("Uwaga: temperatura poniżej zera!");
        }
    }
}