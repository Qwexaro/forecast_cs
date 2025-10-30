using ru.topacademy.forecast.enums.weather_forecast;

namespace ru.topacademy.forecast.structures.day
{
    struct Day
    {
        public DateTime date;
        public WeatherForecast forecast;
        
        public Day(DateTime date, WeatherForecast forecast)
        {
            this.date = date;
            this.forecast = forecast;
        }
    }
}
