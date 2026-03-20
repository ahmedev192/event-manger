using System;

namespace EventPortal.Manager
{
    public class clsErrorHendler
    {
        public bool ProcErrorHandler(string ErrMessage, string ErrFormName, string ErrProcName, string connectionString, Guid userid)
        {
            Guid errId = Guid.NewGuid();
            GeneralEntity objGen = new GeneralEntity();
            try
            {
                string SqlStr = " ";

                SqlStr = " insert into m_errorlog (errorlogid, errordatetime, errordesc, errorsource, errorformname, userid, loginmodule) values " +
                    "('" + errId + "','" + Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd hh:mm:ss") + "','" + ErrMessage.Replace("'", "`") + "','" + ErrProcName.Replace("'", "`") + "', '" + ErrFormName.Replace("'", "`") + "','" + userid + "', '1')";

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
