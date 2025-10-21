namespace FinanceManager.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Budgets
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int? Month { get; set; }

        public int? Year { get; set; }

        public decimal? LimitAmount { get; set; }

        public virtual Users Users { get; set; }
    }
}
