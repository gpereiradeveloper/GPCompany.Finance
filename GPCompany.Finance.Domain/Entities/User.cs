using GPCompany.Finance.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GPCompany.Finance.Domain.Entities
{
    [Table("user")]
    public class User : EntityBase
    {
        [Required]
        [Column("user_name")]
        public required string UserName { get; set; }

        [Required]
        [Column("email")]
        public required string Email { get; set; }

        [Column("last_login")]
        public DateTime? LastLogin { get; set; }   

    }
}
