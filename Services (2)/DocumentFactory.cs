using System;
using System.Data;

namespace CarRentalManagementSystem
{
    /// <summary>Builds the printed documents: rental contract, final invoice, payment receipt.</summary>
    public static class DocumentFactory
    {
        private static string D(object v) { return PrintHelper.Format(v); }
        private static string M(object v) { return "$" + Convert.ToDecimal(v).ToString("N2"); }

        public static DocumentBuilder Contract(int rentalId)
        {
            DataRow r = new RentalRepository().Details(rentalId);
            if (r == null) throw new ValidationException("Rental not found.");
            DocumentBuilder d = new DocumentBuilder("RENTAL AGREEMENT", "Contract No: " + r["ContractNo"]);

            d.Section("Customer");
            d.Row("Full name", D(r["FullName"]));
            d.Row("Phone", D(r["Phone"]));
            d.Row("Address", D(r["Address"]));
            d.Row("ID number", D(r["IDNumber"]));
            d.Row("Driving licence", D(r["LicenceNumber"]) + "   (expires " + D(r["LicenceExpiry"]) + ")");
            d.Spacer();
            d.Section("Vehicle");
            d.Row("Plate number", D(r["PlateNumber"]));
            d.Row("Car", D(r["CarName"]) + "  -  " + D(r["CategoryName"]));
            d.Row("Fuel level at pick-up", D(r["FuelOut"]));
            d.Row("Mileage at pick-up", D(r["MileageOut"]) + " km");
            d.Spacer();
            d.Section("Rental period and charges");
            d.Row("Issued on", D(r["IssueDate"]));
            d.Row("Pick-up date", D(r["PickupDate"]));
            d.Row("Return date", D(r["ReturnDate"]));
            d.Row("Number of days", D(r["TotalDays"]));
            d.Row("Daily rate", M(r["DailyRate"]));
            d.Row("Rental total", M(r["TotalAmount"]));
            d.Row("Paid so far", M(r["Paid"]));
            d.Row("Security deposit", M(r["DepositAmount"]));
            d.Spacer();
            d.Section("Terms and conditions");
            decimal mult = new SettingsRepository().GetNumber("LateFeeMultiplier", 1.5m);
            decimal fuel = new SettingsRepository().GetNumber("FuelChargePerQuarter", 5m);
            d.Paragraph("1. The customer must return the car on the return date shown above, with the same fuel level. " +
                        "2. A late return is charged at " + mult.ToString("0.##") + " x the daily rate for every extra day. " +
                        "3. Missing fuel is charged at $" + fuel.ToString("0.##") + " per quarter tank. " +
                        "4. The customer pays for any damage to the car. The charge is taken from the deposit first. " +
                        "5. The car may only be driven by the person named above, who must carry the driving licence at all times. " +
                        "6. The deposit is refunded after the car is returned and all charges are settled.");
            d.Signatures("Customer signature", "Issued by: " + D(r["IssuedByName"]));
            return d;
        }

        public static DocumentBuilder Invoice(int returnId)
        {
            DataRow r = new ReturnRepository().InvoiceDetails(returnId);
            if (r == null) throw new ValidationException("Return not found.");
            DocumentBuilder d = new DocumentBuilder("FINAL INVOICE", "Invoice No: " + r["InvoiceNo"]);

            d.Section("Customer and car");
            d.Row("Customer", D(r["FullName"]) + "   " + D(r["Phone"]));
            d.Row("Car", D(r["PlateNumber"]) + "  " + D(r["CarName"]));
            d.Row("Contract", D(r["ContractNo"]));
            d.Row("Rental period", D(r["PickupDate"]) + "  to  " + D(r["PlannedReturn"]) + "  (" + D(r["TotalDays"]) + " days)");
            d.Row("Returned on", D(r["ReturnDate"]));
            d.Row("Fuel out / in", D(r["FuelOut"]) + "  /  " + D(r["FuelIn"]));
            d.Row("Mileage out / in", D(r["MileageOut"]) + "  /  " + D(r["MileageIn"]) + " km");
            d.Spacer();
            d.Section("Charges");
            d.Row("Rental total", M(r["TotalAmount"]));
            d.Row("Rental already paid", M(r["RentalPaid"]));
            d.Row("Unpaid rental balance", M(r["RentalBalance"]));
            d.Row("Late charge (" + D(r["LateDays"]) + " day(s))", M(r["LateCharge"]));
            d.Row("Damage charge", M(r["DamageCharge"]) + (string.IsNullOrEmpty(D(r["DamageNotes"])) ? "" : "   (" + D(r["DamageNotes"]) + ")"));
            d.Row("Fuel charge", M(r["FuelCharge"]));
            d.Total("TOTAL DUE NOW", M(r["TotalDue"]));
            d.Spacer();
            d.Section("Deposit");
            d.Row("Deposit paid", M(r["DepositAmount"]));
            d.Row("Deposit used for charges", M(r["DepositApplied"]));
            d.Row("Deposit to refund", M(r["DepositRefund"]));
            d.Row("Amount collected from customer", M(r["AmountCollected"]));
            d.Signatures("Customer signature", "Received by: " + D(r["ReceivedByName"]));
            return d;
        }

        public static DocumentBuilder Receipt(int paymentId)
        {
            DataRow r = new PaymentRepository().ReceiptDetails(paymentId);
            if (r == null) throw new ValidationException("Payment not found.");
            bool refund = Convert.ToString(r["PaymentType"]) == "Deposit Refund";
            DocumentBuilder d = new DocumentBuilder(refund ? "REFUND RECEIPT" : "PAYMENT RECEIPT", "Receipt No: " + r["ReceiptNo"]);

            d.Section("Details");
            d.Row("Date", D(r["PaymentDate"]));
            d.Row(refund ? "Paid to" : "Received from", D(r["FullName"]) + "   " + D(r["Phone"]));
            d.Row("Car", D(r["PlateNumber"]) + "  " + D(r["CarName"]));
            d.Row("Payment type", D(r["PaymentType"]));
            d.Row("Method", D(r["Method"]));
            if (!string.IsNullOrEmpty(D(r["Notes"]))) d.Row("Notes", D(r["Notes"]));
            d.Spacer();
            d.Total(refund ? "AMOUNT REFUNDED" : "AMOUNT RECEIVED", M(r["Amount"]));
            d.Spacer();
            d.Row("Booking rental total", M(r["TotalAmount"]));
            d.Row("Rental paid so far", M(r["RentalPaid"]));
            d.Row("Remaining balance", M(Convert.ToDecimal(r["TotalAmount"]) - Convert.ToDecimal(r["RentalPaid"])));
            d.Signatures("Customer", "Received by: " + D(r["ReceivedByName"]));
            return d;
        }
    }
}
