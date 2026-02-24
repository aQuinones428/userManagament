using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace userManagament_Domain.Entity
{
    public class User
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }      
        public  string Name { get; set; }   
        public  string Email { get; set; }
        [JsonIgnore]
        public virtual  ICollection<Tasks> Task { get; set; }
    }
}

