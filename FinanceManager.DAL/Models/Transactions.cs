namespace FinanceManager.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Transactions
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [StringLength(50)]
        public string Category { get; set; }

        public decimal? Amount { get; set; }

        [StringLength(10)]
        public string Type { get; set; }

        [StringLength(255)]
        public string Note { get; set; }

        public DateTime? DateCreated { get; set; }

        public virtual Users Users { get; set; }
    }
}
