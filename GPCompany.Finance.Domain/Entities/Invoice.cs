using GPCompany.Finance.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GPCompany.Finance.Domain.Entities
{
    [Table("invoice")]
    public class Invoice : EntityBase
    {
        [Required, Column("card_id")]
        public required Guid CardId { get; set; }

        [Required, Column("month")]
        public required short Month { get; set; }

        [Required, Column("year")]
        public required short Year { get; set; }

        [Required, Column("due_date")]
        public required DateTime DueDate { get; set; }
    }
}
