using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using CIL_ProdEng_Library.Database_Access;
using CIL_ProdEng_Library.Interfaces;

namespace CIL_ProdEng_Library.Database_Functions;

public static class Connection
{
    internal static IDataAccess SQL_Connection = new SqlServerAccess();

    public static bool isDatabaseConnected()
    {
        return SQL_Connection.TestConnection();
    }
    internal static string Get_Active_Database_ConnectionString()
    {
        return SQL_Connection.ConnectionString.ToString();
    }

    public static void ChangeConnectionStringTo(string connectionString)
    {
        if (connectionString.Contains("Initial Catalog=")
            && connectionString.Contains("Data Source=")
            && connectionString.Contains("Integrated Security=")
            )
        {
            SQL_Connection.ConnectionString = connectionString;
            Regex rg = new Regex(@"Initial Catalog=([^;]+);");
            Match dbMatch = rg.Match(connectionString);
            if (dbMatch.Success)
            {
                Database = dbMatch.Groups[1].Value;
            }
        }
    }

    private static string _database = "Production Engineering";
    public static string Database
    {
        get { return _database; }
        set { _database = value; }
    }

}
