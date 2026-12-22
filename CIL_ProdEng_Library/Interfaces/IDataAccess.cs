using System.Data;

namespace CIL_ProdEng_Library.Interfaces
{
    internal interface IDataAccess
    {

        string ConnectionString { get; set; }

        bool TestConnection();

        (bool, string) TestConnectionResult();

        List<T> Query<T, U>(string sql, U? parameters, CommandType commandType);

        int Execute<T>(string sql, T? parameters, CommandType commandType);
    }
}
