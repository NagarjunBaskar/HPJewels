using System;
using System.Collections.Generic;
using System.Text;

namespace HPJewels.Models
{
    public class Bill
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public DateTime BillDate { get; set; }

        public decimal Weight { get; set; }

        public decimal Purity { get; set; }

        public decimal PureWeight { get; set; }

        public decimal Amount { get; set; }
    }
}
