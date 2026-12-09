using System;
using System.Data;

namespace CarRentalManagementSystem
{
    public class InsuranceRepository : BaseRepository
    {
        public DataTable Search(string text)
        {
            return Query(
                "SELECT i.InsuranceID, i.CarID, ca.PlateNumber + ' - ' + ca.Make + ' ' + ca.Model AS [Car], i.Provider, i.PolicyNumber AS [Policy No], " +
                "CONVERT(VARCHAR(10), i.StartDate, 23) AS [Start], CONVERT(VARCHAR(10), i.ExpiryDate, 23) AS [Expiry], i.Premium, " +
                "DATEDIFF(DAY, CAST(GETDATE() AS DATE), i.ExpiryDate) AS [Days Left], " +
                "CASE WHEN i.ExpiryDate < CAST(GETDATE() AS DATE) THEN 'Expired' " +
                "WHEN i.ExpiryDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE)) THEN 'Expiring Soon' ELSE 'Active' END AS [Status] " +
                "FROM Insurance i INNER JOIN Cars ca ON ca.CarID = i.CarID " +
                "WHERE (@s = '' OR ca.PlateNumber LIKE '%' + @s + '%' OR ca.Make LIKE '%' + @s + '%' OR i.Provider LIKE '%' + @s + '%' " +
                "OR i.PolicyNumber LIKE '%' + @s + '%') ORDER BY i.ExpiryDate", P("@s", text ?? ""));
        }

        public InsurancePolicy GetById(int id)
        {
            DataTable t = Query("SELECT * FROM Insurance WHERE InsuranceID = @id", P("@id", id));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new InsurancePolicy
            {
                InsuranceId = Convert.ToInt32(r["InsuranceID"]),
                CarId = Convert.ToInt32(r["CarID"]),
                Provider = S(r["Provider"]),
                PolicyNumber = S(r["PolicyNumber"]),
                StartDate = Convert.ToDateTime(r["StartDate"]),
                ExpiryDate = Convert.ToDateTime(r["ExpiryDate"]),
                Premium = Convert.ToDecimal(r["Premium"])
            };
        }

        public int Insert(InsurancePolicy p)
        {
            return Guard(delegate
            {
                return DatabaseHelper.Insert(
                    "INSERT INTO Insurance (CarID, Provider, PolicyNumber, StartDate, ExpiryDate, Premium) " +
                    "VALUES (@car, @prov, @pol, @start, @exp, @prem)", Params(p));
            }, "A policy with this policy number already exists.", "This policy cannot be saved.");
        }

        public void Update(InsurancePolicy p)
        {
            Guard(delegate
            {
                Execute("UPDATE Insurance SET CarID=@car, Provider=@prov, PolicyNumber=@pol, StartDate=@start, ExpiryDate=@exp, Premium=@prem " +
                        "WHERE InsuranceID=@id", Params(p));
            }, "Another policy already uses this policy number.", "This policy cannot be saved.");
        }

        public void Delete(int id)
        {
            Execute("DELETE FROM Insurance WHERE InsuranceID = @id", P("@id", id));
        }

        private Microsoft.Data.SqlClient.SqlParameter[] Params(InsurancePolicy p)
        {
            return new Microsoft.Data.SqlClient.SqlParameter[]
            {
                P("@id", p.InsuranceId), P("@car", p.CarId), P("@prov", p.Provider.Trim()), P("@pol", p.PolicyNumber.Trim()),
                P("@start", p.StartDate.Date), P("@exp", p.ExpiryDate.Date), P("@prem", p.Premium)
            };
        }
    }
}
