using ru.topacademy.forecast.enums.weather_forecast;
using ru.topacademy.forecast.structures.day;

namespace ru.topacademy.forecast.recomendation_days
{
    class RecomendationDays
    {
        public List<Day> days = new();

        public void AddDay(DateTime date, WeatherForecast forecast)
        {
            var day = new Day(date, forecast);

            days.Add(day);
        }

        public string? Recomendation(WeatherForecast forecast)
        {
            switch (forecast) 
            {
                case WeatherForecast.sunny: return "Сегодня солнечная погода!";
                
                case WeatherForecast.rainy: return "Не забудьте взять зонт!";
                
                case WeatherForecast.snowy: return "Оденьтесь по теплее!";
                
                case WeatherForecast.cloudy: return "Хорошее время для прогулки!";
            }

            return null;
        }

        public void GetRecomendation()
        {
            foreach (Day day in days)
            {
                if(DateTime.Now.DayOfYear == day.date.DayOfYear)
                {
                    Console.WriteLine(this.Recomendation(day.forecast));

                    return;
                }
            }
        }
    }
}