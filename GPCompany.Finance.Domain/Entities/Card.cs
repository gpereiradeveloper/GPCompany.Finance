using GPCompany.Finance.Domain.Entities.Base;
using GPCompany.Finance.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GPCompany.Finance.Domain.Entities
{
    [Table("card")]
    public class Card : EntityBase
    {
        [Column("name")]
        public required string Name { get; set; }

        [Required, Column("card_flag")]
        public required eCardFlag CardFlag{ get; set; }

        [Required, Column("limit_value")]
        public decimal LimitValue { get; set; }

        [Required, Column("closing_day")]
        public int ClosingDay { get; set; }

        [Required, Column("due_day")]
        public int DueDay { get; set; }

        [Column("is_automatized")]
        public required bool IsAutomatized { get; set; }
         
    }
}
