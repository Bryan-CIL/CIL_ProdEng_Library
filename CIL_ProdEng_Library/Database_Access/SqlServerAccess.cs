using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CIL_ProdEng_Library.Database_Access.SqlMappers;
using CIL_ProdEng_Library.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;

namespace CIL_ProdEng_Library.Database_Access
{
    internal class SqlServerAccess : IDataAccess
    {
        private string _ConnectionString = @"Initial Catalog=Production Engineering;Data Source=CILAPP04\CILSQL02;Integrated Security=SSPI;TrustServerCertificate=True;";
        public string ConnectionString
        {
            get { return _ConnectionString; }
            set
            {
                if (value.Contains("TrustServerCertificate") == false)
                {
                    _ConnectionString = value + "TrustServerCertificate=True;";
                }
                else
                {
                    _ConnectionString = value;
                }
            }
        }

        public SqlServerAccess(string? CNNstring = null)
        {
            if (string.IsNullOrEmpty(CNNstring) == false)
            {
                ConnectionString = CNNstring;
            }
            else
            {
                Debug.WriteLine("No connection string provided, using default.");
            }

            // Register the type handlers at startup. This is necessary for Dapper to handle DateOnly types correctly.
            SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
        }

        /// <summary>
        /// Load data from MySql database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="U"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandType">System.Data.CommandType.Text or System.Data.CommandType.StoredProcedure</param>
        /// <returns></returns>
        public List<T> Query<T, U>(string sql, U? parameters, CommandType commandType)
        {
            using (IDbConnection connection = new SqlConnection(_ConnectionString))
            {
                List<T> rows = connection.Query<T>(sql, parameters, commandType: commandType).ToList();

                return rows;
            }
        }


        /// <summary>
        /// Save data to MySql database. Returns the number of rows affected
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <param name="commandType">System.Data.CommandType.Text or System.Data.CommandType.StoredProcedure</param>
        public int Execute<T>(string sql, T? parameters, System.Data.CommandType commandType)
        {
            using (IDbConnection connection = new SqlConnection(_ConnectionString))
            {
                return connection.Execute(sql, parameters, commandType: commandType);
            }
        }

        public bool TestConnection()
        {
            (bool, string) result = TestConnectionResult();
            return result.Item1;
        }
        /// <summary>
        /// Test the database connection
        /// </summary>
        /// <returns></returns>
        public (bool, string) TestConnectionResult()
        {
            try
            {
                //Debug.WriteLine("SQL Query execution started....");
                using (IDbConnection connection = new SqlConnection(_ConnectionString))
                {
                    connection.ExecuteScalar("select 1");
                    //Debug.WriteLine("SQL Query execution successful.");
                    return (true, "Success");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failure: {ex.Message}");
                return (false, ex.Message);
            }
        }
    }
}
