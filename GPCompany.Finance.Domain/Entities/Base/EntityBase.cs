using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GPCompany.Finance.Domain.Entities.Base
{
    public class EntityBase
    {
        [Key, Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
