using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Module4
{
    internal struct Birthday
    {
        public int day, month, year;

        public Birthday()
        {
            day = DateTime.Today.Day;
            month = DateTime.Today.Month;
            year = DateTime.Today.Year;
        }
        public Birthday(int day, int month, int year)
        {
            this.day = day;
            this.month = month;
            this.year = year;
        }
        public string GetDayOfWeek()
        {
            DateTime date = new DateTime(year, month, day);
            return date.DayOfWeek.ToString();
        }
        public string GetDayOfWeekInYear(int newYear)
        {
            DateTime date = new DateTime(newYear, month, day);
            return date.DayOfWeek.ToString();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            Birthday birthday = new Birthday(30, 4, 2008);
            Console.WriteLine($"birthday date: {birthday.day}.{birthday.month}.{birthday.year}");

            Console.WriteLine($"day of week: {birthday.GetDayOfWeek()}");
            Console.WriteLine($"day of week in 2025: {birthday.GetDayOfWeekInYear(2025)}");
        }
    }
}
