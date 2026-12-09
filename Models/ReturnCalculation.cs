using System;

namespace CarRentalManagementSystem
{
    /// <summary>The result of the return calculation (late charge, damage, fuel, deposit...).</summary>
    public class ReturnCalculation
    {
        public int RentalId { get; set; }
        public int BookingId { get; set; }
        public decimal DailyRate { get; set; }
        public DateTime PlannedReturn { get; set; }
        public DateTime ActualReturn { get; set; }
        public int LateDays { get; set; }
        public decimal LateCharge { get; set; }
        public decimal DamageCharge { get; set; }
        public decimal FuelCharge { get; set; }
        public decimal RentalTotal { get; set; }
        public decimal RentalPaid { get; set; }
        public decimal RentalBalance { get; set; }
        public decimal Deposit { get; set; }
        public decimal TotalDue { get; set; }
        public decimal DepositApplied { get; set; }
        public decimal DepositRefund { get; set; }
        public decimal AmountToCollect { get; set; }
    }
}
