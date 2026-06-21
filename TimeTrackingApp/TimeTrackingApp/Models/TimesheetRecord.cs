using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimeTrackingApp.Models
{
    public class TimesheetRecord
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } 
        public string LogDate { get; set; }      
        public double HoursWorked { get; set; }  
    }
}
