using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using TimeTrackingApp.Models;

namespace TimeTrackingApp.Services
{
    public class DatabaseService
    {
        private readonly string connectionString = "Data Source=TimeTracking.db";

        public List<Employee> GetEmployeesWithDetails()
        {
            var employees = new List<Employee>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT e.Id, e.FirstName, e.LastName, e.MiddleName, 
                           IFNULL(d.Name, 'Нет отдела') AS DepartmentName, 
                           IFNULL(p.Name, 'Нет должности') AS PositionName
                    FROM Employees e
                    LEFT JOIN Departments d ON e.DepartmentId = d.Id
                    LEFT JOIN Positions p ON e.PositionId = p.Id";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(new Employee
                        {
                            Id = reader.GetInt32(0),
                            FirstName = reader.GetString(1),
                            LastName = reader.GetString(2),
                            MiddleName = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                            DepartmentName = reader.GetString(4),
                            PositionName = reader.GetString(5)
                        });
                    }
                }
            }
            return employees;
        }

        public List<CalendarDay> GetCalendarDays()
        {
            var days = new List<CalendarDay>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, CalendarDate, IsWorkDay, Description FROM ProductionCalendar ORDER BY CalendarDate";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        days.Add(new CalendarDay
                        {
                            Id = reader.GetInt32(0),
                            CalendarDate = reader.GetString(1),
                            IsWorkDay = reader.GetInt32(2) == 1,
                            Description = reader.IsDBNull(3) ? string.Empty : reader.GetString(3)
                        });
                    }
                }
            }
            return days;
        }

        public List<TimesheetRecord> GetTimesheetsWithDetails()
        {
            var records = new List<TimesheetRecord>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    SELECT t.Id, (e.LastName || ' ' ||  e.FirstName) AS EmpName, t.LogDate, t.HoursWorked 
                    FROM Timesheets t
                    JOIN Employees e ON t.EmployeeId = e.Id
                    ORDER BY t.LogDate DESC";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new TimesheetRecord
                        {
                            Id = reader.GetInt32(0),
                            EmployeeName = reader.GetString(1),
                            LogDate = reader.GetString(2),
                            HoursWorked = reader.GetDouble(3)
                        });
                    }
                }
            }
            return records;
        }
        public List<LookupItem> GetDepartments()
        {
            var list = new List<LookupItem>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name FROM Departments";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                }
            }
            return list;
        }

        public List<LookupItem> GetPositions()
        {
            var list = new List<LookupItem>();
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT Id, Name FROM Positions";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        list.Add(new LookupItem { Id = reader.GetInt32(0), Name = reader.GetString(1) });
                }
            }
            return list;
        }

        public void AddEmployee(string lastName, string firstName, string middleName, int departmentId, int positionId)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Employees (FirstName, LastName, MiddleName, DepartmentId, PositionId) 
                    VALUES ($first, $last, $middle, $dept, $pos)";

                command.Parameters.AddWithValue("$first", firstName);
                command.Parameters.AddWithValue("$last", lastName);
                command.Parameters.AddWithValue("$middle", string.IsNullOrEmpty(middleName) ? DBNull.Value : middleName);
                command.Parameters.AddWithValue("$dept", departmentId);
                command.Parameters.AddWithValue("$pos", positionId);

                command.ExecuteNonQuery();
            }
        }

        public void AddTimesheetRecord(int employeeId, string logDate, double hours)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                    INSERT INTO Timesheets (EmployeeId, LogDate, HoursWorked) 
                    VALUES ($empId, $date, $hours)";

                command.Parameters.AddWithValue("$empId", employeeId);
                command.Parameters.AddWithValue("$date", logDate);
                command.Parameters.AddWithValue("$hours", hours);

                command.ExecuteNonQuery();
            }
        }
    }
}