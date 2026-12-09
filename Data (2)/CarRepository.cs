using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class CarRepository : BaseRepository
    {
        public DataTable Search(string text)
        {
            return Query(
                "SELECT c.CarID, c.ImagePath, c.PlateNumber AS [Plate Number], cat.CategoryName AS [Category], " +
                "c.Make, c.Model, c.[Year], c.DailyRate AS [Daily Rate], c.Mileage, c.Status " +
                "FROM Cars c INNER JOIN CarCategories cat ON cat.CategoryID = c.CategoryID " +
                "WHERE (@s = '' OR c.PlateNumber LIKE '%' + @s + '%' OR c.Make LIKE '%' + @s + '%' " +
                "OR c.Model LIKE '%' + @s + '%' OR cat.CategoryName LIKE '%' + @s + '%' OR c.Status LIKE '%' + @s + '%') " +
                "ORDER BY c.CarID", P("@s", text ?? ""));
        }

        public DataTable Categories()
        {
            return Query("SELECT CategoryID, CategoryName, DefaultDeposit FROM CarCategories ORDER BY CategoryName");
        }

        public DataTable ForCombo()
        {
            return Query(
                "SELECT CarID, PlateNumber + ' - ' + Make + ' ' + Model AS Display FROM Cars ORDER BY PlateNumber");
        }

        public Car GetById(int id)
        {
            DataTable t = Query("SELECT * FROM Cars WHERE CarID = @id", P("@id", id));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new Car
            {
                CarId = Convert.ToInt32(r["CarID"]),
                PlateNumber = S(r["PlateNumber"]),
                CategoryId = Convert.ToInt32(r["CategoryID"]),
                Make = S(r["Make"]),
                Model = S(r["Model"]),
                Year = Convert.ToInt32(r["Year"]),
                DailyRate = Convert.ToDecimal(r["DailyRate"]),
                Mileage = Convert.ToInt32(r["Mileage"]),
                ImagePath = S(r["ImagePath"]),
                Status = S(r["Status"])
            };
        }

        public int Insert(Car c)
        {
            return Guard(delegate
            {
                return DatabaseHelper.Insert(
                    "INSERT INTO Cars (PlateNumber, CategoryID, Make, Model, [Year], DailyRate, Mileage, ImagePath, Status) " +
                    "VALUES (@plate, @cat, @make, @model, @year, @rate, @mil, @img, @status)", Params(c));
            }, "A car with this plate number already exists.", "This car cannot be saved.");
        }

        public void Update(Car c)
        {
            Guard(delegate
            {
                Execute(
                    "UPDATE Cars SET PlateNumber=@plate, CategoryID=@cat, Make=@make, Model=@model, [Year]=@year, " +
                    "DailyRate=@rate, Mileage=@mil, ImagePath=@img, Status=@status WHERE CarID=@id", Params(c));
            }, "Another car already uses this plate number.", "This car cannot be saved.");
        }

        public void Delete(int id)
        {
            Guard(delegate { Execute("DELETE FROM Cars WHERE CarID = @id", P("@id", id)); },
                  "", "This car has bookings, maintenance or insurance records and cannot be deleted. " +
                      "Set its status to 'Maintenance' instead if you no longer want to rent it.");
        }

        public string GetStatus(int id)
        {
            return S(Scalar("SELECT Status FROM Cars WHERE CarID = @id", P("@id", id)));
        }

        private Microsoft.Data.SqlClient.SqlParameter[] Params(Car c)
        {
            return new Microsoft.Data.SqlClient.SqlParameter[]
            {
                P("@id", c.CarId), P("@plate", c.PlateNumber.Trim().ToUpper()), P("@cat", c.CategoryId),
                P("@make", c.Make.Trim()), P("@model", c.Model.Trim()), P("@year", c.Year), P("@rate", c.DailyRate),
                P("@mil", c.Mileage), P("@img", string.IsNullOrEmpty(c.ImagePath) ? null : c.ImagePath), P("@status", c.Status)
            };
        }
    }
}
