namespace ru.topacademy.server.sctructures.day_load
{
    struct DayLoad
    {
        public DateTime date;

        public int load;

        public DayLoad(DateTime date, int load) { this.date = date; this.load = load; }
    }
}