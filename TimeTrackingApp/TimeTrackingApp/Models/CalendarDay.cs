using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeTrackingApp.Models
{
    public class CalendarDay
    {
        public int Id { get; set; }
        public string CalendarDate { get; set; } 
        public bool IsWorkDay { get; set; }       
        public string Description { get; set; }

        public string DayStatus => IsWorkDay ? "Рабочий день" : "Выходной / Праздник";
    }
}
