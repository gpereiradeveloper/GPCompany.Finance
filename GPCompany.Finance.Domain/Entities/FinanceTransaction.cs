using GPCompany.Finance.Domain.Entities.Base;
using GPCompany.Finance.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GPCompany.Finance.Domain.Entities
{
    [Table("finance_transaction")]
    public class FinanceTransaction : EntityBase
    {
        [Column("description")]
        public string? Description { get; set; }

        [Column("account_id")]
        public Guid? AccountId { get; set; }

        [Required, Column("value")] 
        public required decimal Value { get; set; }

        [Required, Column("transaction_type")]
        public required eTransactionType TransactionType { get; set; }

        [Required, Column("created_at")]
        public DateTime CreateAt { get; set; } = DateTime.Now;

        [Required, Column("transaction_date")]
        public required DateTime TransactionDate { get; set; }

        [Required, Column("is_recurring")]
        public required bool IsRecurring { get; set; }

        [Required, Column("is_confirmed")]
        public required bool IsConfirmed { get; set; }

        #region FK's
        [ForeignKey("AccountId")]
        public virtual Account? Account { get; set; }

        #endregion
    }
}
