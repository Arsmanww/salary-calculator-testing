using System;
using System.Collections.Generic;
using System.Text;

namespace Payment
{
    internal class SalaryResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMsg { get; set; }
        public double RegularPay { get; set; }
        public double OvertimePay { get; set; }
        public double TotalPay { get; set; }
    }
}
