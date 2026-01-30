using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BasicAttendanceSystem.Models
{
    public class Attendance
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime Date { get; set; } = DateTime.Today;

        [DataType(DataType.Time)]
        [Display(Name = "Clock In Time")]
        public DateTime? ClockIn { get; set; }

        [DataType(DataType.Time)]
        [Display(Name = "Clock Out Time")]
        public DateTime? ClockOut { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Absent";

        [StringLength(500)]
        public string Remarks { get; set; }

        [ForeignKey("EmployeeId")]
        public virtual Employee Employee { get; set; }
    }
}