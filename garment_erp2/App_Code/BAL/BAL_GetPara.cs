using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;

/// <summary>
/// Summary description for AdduniversityBAL
/// </summary>
public class BAL_GetPara
{
    public BAL_GetPara()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    # region SqlParameters

    
    public SqlParameter GetPara(string ParaName, string ParaValue)
    {

        SqlParameter para = new SqlParameter();

        para.SqlDbType = SqlDbType.VarChar;
        para.SqlValue = ParaValue;
        para.ParameterName = ParaName;

        return para;
    }
    public SqlParameter GetPara(string ParaName, DateTime? ParaValue)
    {

        SqlParameter para = new SqlParameter();

        para.SqlDbType = SqlDbType.DateTime;
        para.SqlValue = ParaValue;
        para.ParameterName = ParaName;

        return para;
    }
    public SqlParameter GetPara(string ParaName, Boolean ParaValue)
    {

        SqlParameter para = new SqlParameter();

        para.SqlDbType = SqlDbType.Bit;
        para.SqlValue = ParaValue;
        para.ParameterName = ParaName;

        return para;
    }

    public SqlParameter GetPara(string ParaName, int ParaValue)
    {
        SqlParameter para = new SqlParameter();

        para.ParameterName = ParaName;
        para.SqlValue = ParaValue;
        para.SqlDbType = SqlDbType.Int;

        return para;
    }

    public SqlParameter GetPara(string ParaName, decimal ParaValue)
    {
        SqlParameter para = new SqlParameter();

        para.ParameterName = ParaName;
        para.SqlValue = ParaValue;
        para.SqlDbType = SqlDbType.Decimal;

        return para;
    }

    public SqlParameter GetPara(string ParaName, byte ParaValue)
    {
        SqlParameter para = new SqlParameter();

        para.ParameterName = ParaName;
        para.SqlValue = ParaValue;
        para.SqlDbType = SqlDbType.Binary;

        return para;
    }
    public SqlParameter GetPara(string ParaName, byte[] ParaValue)
    {
        SqlParameter para = new SqlParameter();

        para.ParameterName = ParaName;
        para.SqlValue = ParaValue;
        para.SqlDbType = SqlDbType.Binary;

        return para;
    }

    # endregion SqlParameters
}
