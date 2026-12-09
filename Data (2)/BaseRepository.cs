using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace CarRentalManagementSystem
{
    /// <summary>
    /// DATA-ACCESS LAYER base class. Every repository inherits it, so no form needs to write SQL.
    /// </summary>
    public abstract class BaseRepository
    {
        protected DataTable Query(string sql, params SqlParameter[] parameters)
        {
            return DatabaseHelper.GetTable(sql, parameters);
        }

        protected int Execute(string sql, params SqlParameter[] parameters)
        {
            return DatabaseHelper.Execute(sql, parameters);
        }

        protected object Scalar(string sql, params SqlParameter[] parameters)
        {
            return DatabaseHelper.Scalar(sql, parameters);
        }

        protected static SqlParameter P(string name, object value)
        {
            return DatabaseHelper.P(name, value);
        }

        /// <summary>Runs the action and converts common SQL errors into friendly ValidationExceptions.</summary>
        protected static T Guard<T>(Func<T> action, string duplicateMessage, string inUseMessage)
        {
            try { return action(); }
            catch (SqlException ex)
            {
                throw new ValidationException(DatabaseHelper.FriendlySqlMessage(ex, duplicateMessage, inUseMessage));
            }
        }

        protected static void Guard(Action action, string duplicateMessage, string inUseMessage)
        {
            Guard<int>(delegate { action(); return 0; }, duplicateMessage, inUseMessage);
        }

        protected static string S(object o)
        {
            return o == null || o == DBNull.Value ? "" : Convert.ToString(o);
        }
    }
}
