using ru.topacademy.weather;
using ScottPlot;
using System.Diagnostics;

namespace servers
{
    class Program
    {
        public static void Main(string[] args)
        {
            var sl = new WeatherLoad();
            
            sl.addDay(new DateTime(2025, 10, 7), 21);
            sl.addDay(new DateTime(2025, 10, 8), 23);
            sl.addDay(new DateTime(2025, 10, 9), 19);
            sl.addDay(new DateTime(2025, 10, 10), 19);
            sl.addDay(new DateTime(2025, 10, 11), 21);
            sl.addDay(new DateTime(2025, 10, 12), 19);
            sl.addDay(new DateTime(2025, 10, 13), 17);
            sl.addDay(new DateTime(2025, 10, 14), 17);


            var myPlot = new Plot();

            DateTime[] xs = sl.getDates();
            
            double[] ys = sl.getLoads();

            myPlot.Add.SignalXY(xs, ys).LegendText = "Диаграмма отображения температуры за неделю";

            myPlot.YLabel("Температура");
            
            myPlot.XLabel("Дни");
            
            myPlot.Axes.DateTimeTicksBottom();

            myPlot.SavePng("weather_forecast.png", 700, 700);

            Process.Start(new ProcessStartInfo("weather_forecast.png") { UseShellExecute = true });
        }
    }
}