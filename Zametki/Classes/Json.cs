using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zametki.Classes
{
    public class Expense
    {
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public string Category { get; set; }
        public DateTime Date { get; set; }
        public bool IsRequired { get; set; }
    }

    public class BudgetData
    {
        public decimal MonthlyLimit { get; set; }
        public System.Collections.Generic.List<Expense> Expenses { get; set; } = new System.Collections.Generic.List<Expense>();
    }
}
