using System.ComponentModel.DataAnnotations;

namespace timesheet.business.Dtos
{
    public class EmployeeDto
    {
        [Required]
        public string Code { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int Id { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
