using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BasicAttendanceSystem.Models;

namespace BasicAttendanceSystem.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly AppDbContext _context;

        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Show attendance page
        public IActionResult Index()
        {
            return RedirectToAction("TakeAttendance");
        }

        // GET: Take today's attendance
        public IActionResult TakeAttendance()
        {
            var today = DateTime.Today;
            var employees = _context.Employees
                .Where(e => e.IsActive)
                .ToList();

            var attendanceRecords = _context.Attendances
                .Where(a => a.Date == today)
                .ToList();

            var model = new List<AttendanceViewModel>();

            foreach (var emp in employees)
            {
                var record = attendanceRecords.FirstOrDefault(a => a.EmployeeId == emp.Id);
                model.Add(new AttendanceViewModel
                {
                    EmployeeId = emp.Id,
                    EmployeeName = emp.Name,
                    Department = emp.Department,
                    Status = record?.Status ?? "Absent",
                    ClockInTime = record?.ClockIn?.ToString("hh:mm tt"),
                    ClockOutTime = record?.ClockOut?.ToString("hh:mm tt")
                });
            }

            ViewBag.TodayDate = today.ToString("dddd, MMMM dd, yyyy");
            return View(model);
        }

        // POST: Mark attendance
        [HttpPost]
        public IActionResult MarkAttendance(int employeeId, string status, string remarks = "")
        {
            try
            {
                var today = DateTime.Today;
                var existing = _context.Attendances
                    .FirstOrDefault(a => a.EmployeeId == employeeId && a.Date == today);

                if (existing == null)
                {
                    var attendance = new Attendance
                    {
                        EmployeeId = employeeId,
                        Date = today,
                        Status = status,
                        Remarks = remarks
                    };

                    if (status == "Present")
                    {
                        attendance.ClockIn = DateTime.Now;
                    }

                    _context.Attendances.Add(attendance);
                }
                else
                {
                    existing.Status = status;
                    existing.Remarks = remarks;

                    if (status == "Present" && !existing.ClockIn.HasValue)
                    {
                        existing.ClockIn = DateTime.Now;
                    }
                    else if (status == "Left" && existing.ClockIn.HasValue && !existing.ClockOut.HasValue)
                    {
                        existing.ClockOut = DateTime.Now;
                    }
                }

                _context.SaveChanges();
                return Json(new { success = true, message = "Attendance marked successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        // GET: View attendance report
        public IActionResult Report()
        {
            var today = DateTime.Today;
            var attendance = _context.Attendances
                .Include(a => a.Employee)
                .Where(a => a.Date == today)
                .ToList();

            return View(attendance);
        }

        // GET: View all attendance
        public IActionResult ViewAll()
        {
            var attendance = _context.Attendances
                .Include(a => a.Employee)
                .OrderByDescending(a => a.Date)
                .ToList();

            return View(attendance);
        }
    }

    public class AttendanceViewModel
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }
        public string Status { get; set; }
        public string ClockInTime { get; set; }
        public string ClockOutTime { get; set; }
    }
}