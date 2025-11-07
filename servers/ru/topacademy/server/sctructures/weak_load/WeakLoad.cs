namespace ru.topacademy.server.sctructures.weak_load
{
    struct WeakLoad
    {
        public DateTime date;

        public int load;

        public WeakLoad(DateTime date, int load) { this.date = date; this.load = load; }
    }
}