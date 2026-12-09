using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CarRentalManagementSystem
{
    public class CustomerRepository : BaseRepository
    {
        public DataTable Search(string text)
        {
            return Query(
                "SELECT CustomerID, FullName AS [Full Name], Phone, ISNULL(Email, '') AS Email, IDNumber AS [ID Number], " +
                "LicenceNumber AS [Licence No], CONVERT(VARCHAR(10), LicenceExpiry, 23) AS [Licence Expiry], " +
                "CASE WHEN IsBlacklisted = 1 THEN 'Blacklisted' ELSE 'OK' END AS [Standing] " +
                "FROM Customers WHERE (@s = '' OR FullName LIKE '%' + @s + '%' OR Phone LIKE '%' + @s + '%' " +
                "OR IDNumber LIKE '%' + @s + '%' OR LicenceNumber LIKE '%' + @s + '%' OR Email LIKE '%' + @s + '%') " +
                "ORDER BY CustomerID", P("@s", text ?? ""));
        }

        public DataTable ForCombo()
        {
            return Query(
                "SELECT CustomerID, CASE WHEN IsBlacklisted = 1 THEN N'⛔ ' ELSE N'' END + FullName + ' (' + Phone + ')' AS Display " +
                "FROM Customers ORDER BY FullName");
        }

        public Customer GetById(int id)
        {
            DataTable t = Query("SELECT * FROM Customers WHERE CustomerID = @id", P("@id", id));
            if (t.Rows.Count == 0) return null;
            DataRow r = t.Rows[0];
            return new Customer
            {
                CustomerId = Convert.ToInt32(r["CustomerID"]),
                FullName = S(r["FullName"]),
                Phone = S(r["Phone"]),
                Email = S(r["Email"]),
                Address = S(r["Address"]),
                IdNumber = S(r["IDNumber"]),
                LicenceNumber = S(r["LicenceNumber"]),
                LicenceExpiry = Convert.ToDateTime(r["LicenceExpiry"]),
                IsBlacklisted = Convert.ToBoolean(r["IsBlacklisted"]),
                BlacklistReason = S(r["BlacklistReason"])
            };
        }

        public int Insert(Customer c)
        {
            return Guard(delegate
            {
                return DatabaseHelper.Insert(
                    "INSERT INTO Customers (FullName, Phone, Email, [Address], IDNumber, LicenceNumber, LicenceExpiry, IsBlacklisted, BlacklistReason) " +
                    "VALUES (@name, @phone, @email, @addr, @idn, @lic, @exp, @black, @reason)", Params(c));
            }, "A customer with this ID number or driving licence number already exists.", "This customer cannot be saved.");
        }

        public void Update(Customer c)
        {
            Guard(delegate
            {
                Execute(
                    "UPDATE Customers SET FullName=@name, Phone=@phone, Email=@email, [Address]=@addr, IDNumber=@idn, " +
                    "LicenceNumber=@lic, LicenceExpiry=@exp, IsBlacklisted=@black, BlacklistReason=@reason WHERE CustomerID=@id", Params(c));
            }, "Another customer already has this ID number or driving licence number.", "This customer cannot be saved.");
        }

        public void Delete(int id)
        {
            Guard(delegate { Execute("DELETE FROM Customers WHERE CustomerID = @id", P("@id", id)); },
                  "", "This customer has bookings and cannot be deleted. Use the Blacklist option instead if you do not want to rent to this person.");
        }

        private SqlParameter[] Params(Customer c)
        {
            return new SqlParameter[]
            {
                P("@id", c.CustomerId), P("@name", c.FullName), P("@phone", c.Phone),
                P("@email", string.IsNullOrWhiteSpace(c.Email) ? null : c.Email.Trim()),
                P("@addr", string.IsNullOrWhiteSpace(c.Address) ? null : c.Address.Trim()),
                P("@idn", c.IdNumber.Trim()), P("@lic", c.LicenceNumber.Trim()), P("@exp", c.LicenceExpiry.Date),
                P("@black", c.IsBlacklisted),
                P("@reason", c.IsBlacklisted ? c.BlacklistReason.Trim() : null)
            };
        }
    }
}
