using GPCompany.Finance.Domain.Entities.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GPCompany.Finance.Domain.Entities
{
    [Table("account")]
    public class Account : EntityBase
    {
        [Column("name")]
        public required string Name { get; set; }

        [Column("is_automatized")]
        public required bool IsAutomatized { get; set; }


        #region FK's

        public virtual ICollection<FinanceTransaction>? Transactions { get; set; }

        #endregion
    }
}
