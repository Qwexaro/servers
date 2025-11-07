using ru.topacademy.server.sctructures.day_load;

namespace ru.topacademy.server
{
    class ServerLoad
    {
        private List<DayLoad> dayLoads = new List<DayLoad>();

        public void addDay(DateTime date, int load) { dayLoads.Add(new DayLoad(date, load)); }

        public DateTime[] getDates() { return dayLoads.ConvertAll(x => x.date).ToArray(); }

        public double[] getLoads() { return dayLoads.ConvertAll(x => (double)x.load).ToArray(); }
    }
}