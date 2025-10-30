using ru.topacademy.forecast.enums.time_of_day;

namespace ru.topacademy.forecast.structures.time
{
    struct Time
    {
        public DateTime date;
        public TimeOfDay forecast;

        public Time(DateTime date, TimeOfDay forecast)
        {
            this.date = date;
            this.forecast = forecast;
        }
    }
}
