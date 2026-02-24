using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using userManagament_Domain.Enum;


namespace userManagament_Domain.Entity
{
    public class Tasks
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long? Id { get; set; }
        [Required]
        public string Title { get; set; }
        public Task_Status Status { get; set; }
        [Required]
        public long UserId { get; set; }
        public DateTime create_date { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }
    }
}
