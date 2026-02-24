using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using userManagament_Domain.Enum;

namespace userManagament_Domain.Dto
{
    public class TaskDto
    {
        public long? Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public Task_Status Status { get; set; }
        [Required]
        public Task_Status NewStatus { get; set; }
        [Required]
        public UserDto User { get; set; }
    }
}
