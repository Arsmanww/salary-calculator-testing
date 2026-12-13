using System;
using System.Collections.Generic;
using System.Text;

namespace Payment
{
    internal class SalaryCalculator
    {
        private double BaseRate = 500;
        private double OvertimeRate = 1000;
        private double NormalHours = 8;
        private double MaxHours = 24;

        public SalaryResult Calculate(double hours)
        {
            if (hours <= 0 || hours > MaxHours)
            {
                return new SalaryResult
                {
                    IsSuccess = false,
                    ErrorMsg = "Количество часов должно быть от 1 до 24!"
                };
            }

            double regularPay;
            double overtimePay = 0;

            if (hours <= NormalHours)
            {
                regularPay = hours * BaseRate;
            }
            else
            {
                regularPay = NormalHours * BaseRate;
                overtimePay = (hours - NormalHours) * OvertimeRate;
            }

            return new SalaryResult
            {
                IsSuccess = true,
                RegularPay = regularPay,
                OvertimePay = overtimePay,
                TotalPay = regularPay + overtimePay
            };
        }

    }
}
