using System.Data;
using System.Diagnostics;
using Dapper;

namespace CIL_ProdEng_Library.Database_Functions;

/// <summary>
/// Stored procedure calls against the [Production Engineering] database (CILAPP04\CILSQL02).
/// </summary>
public static class StoredProcedures
{
    #region Stencil Locations
    //********************************************************************************************************************************
    //      Stencil location stored procedures.

    /// <summary>
    /// Puts a stencil into a location via dbo.UpdateStencilLocation. Pass a null StencilID to clear the location.
    /// </summary>
    public static void Update_StencilLocation(int LocationID, int? StencilID)
    {
        string StoredProcedure = "dbo.UpdateStencilLocation";
        DynamicParameters p = new DynamicParameters();
        p.Add("@Id", LocationID);
        p.Add("@NewStencilID", StencilID); // can be null to clear the location
        int Result = Connection.SQL_Connection.Execute<dynamic>(StoredProcedure, p, commandType: CommandType.StoredProcedure);
        Debug.WriteLine($"Update_StencilLocation Result: {Result}.");
    }

    #endregion
}
