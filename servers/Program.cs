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

            sl.addDay(new DateTime(2025, 10, 13), 20);
            //sl.addDay(new DateTime(2025, 10, 14), 50);
            //sl.addDay(new DateTime(2025, 10, 15), 10);
            //sl.addDay(new DateTime(2025, 10, 16), 30);
            //sl.addDay(new DateTime(2025, 10, 17), 70);

            for(int i = 1; i < 50; i++)
            {
                sl.addDay(DateTime.Now + new TimeSpan(i, 0, 0, 0), i);

                Console.WriteLine(new TimeSpan(i, 0, 0, 0));
            }

            var myPlot = new Plot();

            DateTime[] xs = sl.getDates();
            double[] ys = sl.getLoads();

            myPlot.Add.SignalXY(xs, ys);
            myPlot.Axes.DateTimeTicksBottom();

            myPlot.SavePng("demo.png", 400, 300);

            Process.Start(new ProcessStartInfo("demo.png")
            {
                UseShellExecute = true
            });
        }
    }
}