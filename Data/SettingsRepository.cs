using System;
using System.Globalization;

namespace CarRentalManagementSystem
{
    /// <summary>Reads the Settings table (company name, late-fee multiplier, reminder days...).</summary>
    public class SettingsRepository : BaseRepository
    {
        public string GetText(string key, string defaultValue)
        {
            try
            {
                object v = Scalar("SELECT SettingValue FROM Settings WHERE SettingKey = @k", P("@k", key));
                return v == null || v == DBNull.Value ? defaultValue : Convert.ToString(v);
            }
            catch { return defaultValue; }
        }

        public decimal GetNumber(string key, decimal defaultValue)
        {
            decimal result;
            string text = GetText(key, null);
            if (text != null && decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                return result;
            return defaultValue;
        }

        public void Set(string key, string value)
        {
            Execute("UPDATE Settings SET SettingValue = @v WHERE SettingKey = @k", P("@k", key), P("@v", value));
        }
    }
}
