using ru.topacademy.weather.sctructures.weak_load;

namespace ru.topacademy.weather
{
    class WeatherLoad
    {
        private List<WeakLoad> weakLoads = new List<WeakLoad>();

        public void addDay(DateTime date, int load) { weakLoads.Add(new WeakLoad(date, load)); }

        public DateTime[] getDates() { return weakLoads.ConvertAll(x => x.date).ToArray(); }

        public double[] getLoads() { return weakLoads.ConvertAll(x => (double)x.load).ToArray(); }
    }
}