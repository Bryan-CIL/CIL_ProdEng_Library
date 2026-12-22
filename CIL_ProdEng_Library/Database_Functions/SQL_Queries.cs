using System.Data;
using CIL_ProdEng_Library.DTOs;
using Dapper;

namespace CIL_ProdEng_Library.Database_Functions;

/// <summary>
/// Plain SQL queries against the [Production Engineering] database (CILAPP04\CILSQL02).
/// </summary>
public static class SQL_Queries
{
    #region Stencils
    //********************************************************************************************************************************
    //      Stencil queries (ported from CIL_ClassLibrary Functions_ProdEng_database).

    /// <summary>
    /// Names of all stencils that are neither obsolete nor scrapped.
    /// </summary>
    public static List<string> Get_Active_Stencil_Names()
    {
        string Sql = "SELECT StencilName FROM [Production Engineering].[dbo].[Stencils] " +
            "WHERE isObsolete = 0 AND isScrapped = 0 ORDER BY ID ASC";
        return Connection.SQL_Connection.Query<string, dynamic>(Sql, null, commandType: CommandType.Text);
    }

    /// <summary>
    /// All stencils with their supplier, side, type, thickness, orderer, current and previous location.
    /// </summary>
    public static List<Stencil> Get_All_Stencils()
    {
        string Sql = "SELECT " +
            "S.ID " +
            ",StencilName " +
            ",StencilNumber " +
            ",SupplierID " +
            ",Supplier " +
            ",SideID " +
            ",Side " +
            ",isNanoCoat " +
            ",isStepped " +
            ",PO_Number " +
            ",OrderDate " +
            ",ReceivedDate " +
            ",isObsolete " +
            ",isScrapped " +
            ",StencilTypeID " +
            ",StencilType " +
            ",StencilThicknessID " +
            ",StencilThickness " +
            ",OrderedByID " +
            ",Notes " +
            ",Concat(FirstName, ' ', LastName) As OrderedBy " +
            ",Loc.ID As LocationID " +
            ",Loc.LocationDescription As Location " +
            ",PreviousKnownLocationID " +
            ",PrevLoc.LocationDescription AS PreviousKnownLocation " +
            "FROM [Production Engineering].[dbo].[Stencils] S " +
            "INNER JOIN [Production Engineering].[dbo].[StencilThickness] ST on S.StencilThicknessID = ST.ID " +
            "INNER JOIN [Production Engineering].[dbo].[StencilTypes] STy on S.StencilTypeID = STy.ID " +
            "INNER JOIN [Production Engineering].[dbo].[Suppliers] Sup on S.SupplierID = Sup.ID " +
            "INNER JOIN [Production Engineering].[dbo].[Side_Labels] SL on S.SideID = SL.ID " +
            "INNER JOIN [Production Engineering].[dbo].[Staff] Staff on S.OrderedByID = Staff.ID " +
            "LEFT JOIN [Production Engineering].[dbo].[StencilLocations] Loc on S.ID = Loc.StencilID " +
            "LEFT JOIN [Production Engineering].[dbo].[StencilLocations] PrevLoc on S.PreviousKnownLocationID = PrevLoc.ID " +
            "ORDER BY S.ID ASC ";
        return Connection.SQL_Connection.Query<Stencil, dynamic>(Sql, null, commandType: CommandType.Text);
    }

    #endregion


    #region Stencil Locations
    //********************************************************************************************************************************
    //      Stencil location queries.

    /// <summary>
    /// All stencil storage locations, with the stencil (if any) currently in each one.
    /// </summary>
    public static List<StencilLocation> Get_StencilLocations()
    {
        string Sql = "SELECT SL.ID,LocationCode,LocationDescription,StencilID,S.StencilNumber,S.isObsolete " +
            "FROM [Production Engineering].[dbo].[StencilLocations] SL " +
            "LEFT JOIN [Production Engineering].[dbo].[Stencils] S ON SL.StencilID = S.ID " +
            "ORDER BY SL.ID";
        return Connection.SQL_Connection.Query<StencilLocation, dynamic>(Sql, null, commandType: CommandType.Text);
    }

    /// <summary>
    /// Site name for a stencil cabinet, or "" if the cabinet is not found.
    /// </summary>
    public static string Get_Site_For_Cabinet(string CabinetName)
    {
        string Sql = "SELECT SiteName FROM [Production Engineering].[dbo].[StencilCabinets] SC " +
            "INNER JOIN [Production Engineering].[dbo].[Sites] S ON SC.SiteID = S.ID " +
            "WHERE CabinetName = @CabinetName";
        DynamicParameters p = new DynamicParameters();
        p.Add("@CabinetName", CabinetName);
        return Connection.SQL_Connection.Query<string, dynamic>(Sql, p, commandType: CommandType.Text).FirstOrDefault() ?? "";
    }

    #endregion
}
