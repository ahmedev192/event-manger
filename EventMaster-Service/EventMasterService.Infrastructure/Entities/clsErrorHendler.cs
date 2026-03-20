using System;
using System.Globalization;

namespace EventMasterService.Infrastructure.Entity
{
    public class clsErrorHendler
    {
        public bool ProcErrorHandler(string ErrMessage, string ErrFormName, string ErrProcName,string connectionString,Guid userid)
        {
            Guid errId = Guid.NewGuid();
            GeneralEntity objGen = new GeneralEntity();
            try
            {
                string SqlStr = "insert into " + '"' + "m_errorlog" + '"' +
                    "(" + '"' + "errorlogid" + '"' + "," + '"' + "errordatetime" + '"' + "," + '"' + "errordesc" + '"' + "," + '"' + "errorsource" + '"' + "," + '"' + "errorformname" + '"' + "," + '"' + "userid" + '"' + "," + '"' + "loginmodule" + '"' + ") values " +
                    "('" + errId + "','" + DateTime.Parse(DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss"), new CultureInfo("en-IN")) + "','" + ErrMessage + "','" + ErrProcName + "', '" + ErrFormName + "','" + userid  + "', '1')";
                objGen.ExecuteMsSqlCommand(SqlStr, connectionString);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }  
    }
}
