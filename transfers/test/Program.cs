using ru.topacademy.forecast.enums.weather_forecast;
using ru.topacademy.forecast.recomendation_days;

namespace test
{
    class Program
    {
        static void Main()
        {
            var rec = new RecomendationDays();

            rec.AddDay(DateTime.Now, WeatherForecast.sunny);

            rec.AddDay(new DateTime(2025, 10, 31, 9, 0, 0), WeatherForecast.rainy);
            
            rec.AddDay(new DateTime(2025, 11, 1, 9, 0, 0), WeatherForecast.cloudy);
            
            rec.AddDay(new DateTime(2025, 11, 2, 9, 0, 0), WeatherForecast.snowy);

            rec.GetRecomendation();
        }
    }
}