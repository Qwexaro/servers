using ru.topacademy.server;
using ScottPlot;
using System.Diagnostics;

namespace servers
{
    class Program
    {
        public static void Main(string[] args)
        {
            var sl = new ServerLoad();

            var rand = new Random();

            //for(int i = 1; i < 7; i++) sl.addDay(DateTime.Now + new TimeSpan(i, 0, 0, 0), rand.Next(100));



            var myPlot = new Plot();

            DateTime[] xs = sl.getDates();
            
            double[] ys = sl.getLoads();

            myPlot.Add.SignalXY(xs, ys);
            
            myPlot.Axes.DateTimeTicksBottom();

            myPlot.SavePng("weather_forecast.png", 1400, 1300);

            Process.Start(new ProcessStartInfo("weather_forecast.png") { UseShellExecute = true });
        }
    }
}