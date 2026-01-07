using GPCompany.Finance.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GPCompany.Finance.Domain.Entities
{
    [Table("ambient")]
    public class Ambient : EntityBase
    {
        [Required, Column("name")]    
        public required string Name { get; set; }   
    }
}
