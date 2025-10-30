using ru.topacademy.forecast.enums.time_of_day;
using ru.topacademy.forecast.enums.weather_forecast;
using ru.topacademy.forecast.structures.day;
using ru.topacademy.forecast.structures.time;

namespace ru.topacademy.forecast.recomendation_days
{
    class RecomendationDays
    {
        public List<Day> days = new();

        public List<Time> times = new();

        public void AddDay(DateTime date, WeatherForecast forecast)
        {
            var day = new Day(date, forecast);

            days.Add(day);
        }

        public void AddTime(DateTime date, TimeOfDay forecast)
        {
            var time = new Time(date, forecast);

            times.Add(time);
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

        public string? Recomendation(TimeOfDay forecast)
        {
            switch(forecast)
            {
                case TimeOfDay.afternoon: return "Сейчас немного темновато";
                
                case TimeOfDay.morning: return "Сейчас будет светлеть";
                
                case TimeOfDay.evening: return "Сейчас будет становится темно";
                
                case TimeOfDay.night: return "Сейчас темно";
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

        public void GetRecomendationForTime()
        {
            foreach (Time time in times)
            {
                if(DateTime.Now.TimeOfDay >= new TimeSpan(9, 0, 0) &&
                    DateTime.Now.TimeOfDay <= new TimeSpan(13, 0, 0))
                {
                    Console.WriteLine(this.Recomendation(time.forecast));

                    return;
                }

                if (DateTime.Now.TimeOfDay >= new TimeSpan(14, 0, 0) &&
                    DateTime.Now.TimeOfDay <= new TimeSpan(17, 0, 0))
                {
                    Console.WriteLine(this.Recomendation(time.forecast));

                    return;
                }
                
                if (DateTime.Now.TimeOfDay >= new TimeSpan(18, 0, 0) &&
                    DateTime.Now.TimeOfDay <= new TimeSpan(21, 0, 0))
                {
                    Console.WriteLine(this.Recomendation(time.forecast));

                    return;
                }

                if (DateTime.Now.TimeOfDay >= new TimeSpan(22, 0, 0) &&
                    DateTime.Now.TimeOfDay <= new TimeSpan(8, 59, 59))
                {
                    Console.WriteLine(this.Recomendation(time.forecast));

                    return;
                }
            }
        } 
    }
}