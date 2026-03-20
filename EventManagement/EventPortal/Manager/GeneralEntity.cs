using System.Data;
using System;
using System.Data.SqlClient;
using System.Net.NetworkInformation;

namespace EventPortal.Manager
{
    public class GeneralEntity
    {
        public DataTable FillDataTable(string cmdstr, string tblnm1, string connectionString)
        {
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            string[] tblName = new string[1];
            try
            {
                tblName[0] = tblnm1;
                SqlConnection connection = new SqlConnection(connectionString);

                connection.Open();
                SqlCommand cmd = new SqlCommand(cmdstr, connection);
                cmd.Prepare();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
                dt = ds.Tables[0];
                connection.Close();
                connection.Dispose();
                return dt;
            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace ?? "";
                int lastBack = err.LastIndexOf("\\");
                string errForm = (lastBack >= 0 && lastBack < err.Length - 1) ? err.Substring(lastBack + 1).Trim() : err.Trim();
                int colonIdx = errForm.IndexOf(":");
                string frmname = (colonIdx > 0) ? errForm.Substring(0, colonIdx) : (string.IsNullOrEmpty(errForm) ? "Unknown" : errForm);
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()) + cmdstr, frmname, errForm, connectionString, IdVal);

                return dt;
            }
        }

        public bool ExecuteMsSqlCommand(string cmdStr, string connectionString)
        {
            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open(); 
                SqlCommand cmd = new SqlCommand(cmdStr, connection);
                cmd.Prepare();
                cmd.ExecuteNonQuery();
                connection.Close();
                connection.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace ?? "";
                int lastBack = err.LastIndexOf("\\");
                string errForm = (lastBack >= 0 && lastBack < err.Length - 1) ? err.Substring(lastBack + 1).Trim() : err.Trim();
                int colonIdx = errForm.IndexOf(":");
                string frmname = (colonIdx > 0) ? errForm.Substring(0, colonIdx) : (string.IsNullOrEmpty(errForm) ? "Unknown" : errForm);
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()) + cmdStr, frmname, errForm, connectionString, IdVal);

                return false;
            }
        }

        public object executemssqlcommandscalar(string cmdStr, string connectionString)
        {
            object obj = null;

            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                connection.Open();
                SqlCommand cmd = new SqlCommand(cmdStr, connection);
                cmd.Prepare();
                cmd.ExecuteScalar();
                connection.Close();
                connection.Dispose();

                if (DBNull.Value.Equals(obj) == true)
                {
                    obj = "";
                }

                return obj;
            }

            catch (Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace ?? "";
                int lastBack = err.LastIndexOf("\\");
                string errForm = (lastBack >= 0 && lastBack < err.Length - 1) ? err.Substring(lastBack + 1).Trim() : err.Trim();
                int colonIdx = errForm.IndexOf(":");
                string frmname = (colonIdx > 0) ? errForm.Substring(0, colonIdx) : (string.IsNullOrEmpty(errForm) ? "Unknown" : errForm);
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()) + cmdStr, frmname, errForm, connectionString, IdVal);

                return false;
            }
        }

        public decimal Null2Decimal(object Numbr1)
        {
            Decimal Amt1;
            try
            {

                if (DBNull.Value == Numbr1)
                {
                    Amt1 = 0;
                }

                else if ((string.IsNullOrEmpty(Convert.ToString(Numbr1)) || (Convert.ToString(Numbr1).Trim() == "")))
                {
                    Amt1 = 0;
                }
                else
                {
                    Amt1 = (decimal)Numbr1;
                }

                return (Decimal)Amt1;
            }
            catch (Exception ex)
            {

                return 0;
            }
        }

        public double Null2Dbl(object Numbr1)
        {
            Double Amt1;
            try
            {
                if (Numbr1 != null)
                {
                    bool res = double.TryParse(Convert.ToString(Numbr1), out Amt1);
                    if (res)
                    {
                        return Amt1;
                    }
                    else
                    {
                        return 0;
                    }
                }
                else
                {
                    return 0;
                }

            }
            catch (Exception ex)
            {

                return 0;
            }
        }

        public DateTime Null2Date(object Dt1)
        {
            DateTime tDt1;
            DateTime eDt1 = new DateTime();
            bool IsEmpDateYn;
            try
            {
                if (System.DBNull.Value == Dt1)
                {
                    IsEmpDateYn = true;
                }
                else if ((Convert.ToDateTime(Dt1)) == eDt1)
                {
                    IsEmpDateYn = true;
                }
                else if (((Convert.ToString(Dt1)) == "1/1/1753"))
                {
                    IsEmpDateYn = true;
                }
                else if (Convert.ToString(Dt1) == "")
                {
                    IsEmpDateYn = true;
                }
                else
                {
                    IsEmpDateYn = false;
                }

                if ((IsEmpDateYn == true))
                {
                    tDt1 = eDt1;
                }
                else
                {
                    tDt1 = (Convert.ToDateTime(Dt1));
                }
                return tDt1;
            }
            catch (Exception ex)
            {
                return (DateTime)Dt1;
            }
        }

        public long Null2lng(object Numbr1)
        {
            long Amt1;
            try
            {

                if (DBNull.Value == Numbr1)
                {
                    Amt1 = 0;
                }

                else if ((string.IsNullOrEmpty(Convert.ToString(Numbr1)) || (Convert.ToString(Numbr1).Trim() == "")))
                {
                    Amt1 = 0;
                }
                else
                {
                    Amt1 = Convert.ToInt64(Numbr1);
                }

                return Convert.ToInt64(Amt1);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public int Null2int(object Numbr1)
        {
            long Amt1;
            try
            {

                if (DBNull.Value == Numbr1)
                {
                    Amt1 = 0;
                }

                else if ((string.IsNullOrEmpty(Convert.ToString(Numbr1)) || (Convert.ToString(Numbr1).Trim() == "")))
                {
                    Amt1 = 0;
                }
                else
                {
                    Amt1 = Convert.ToInt32(Numbr1);
                }

                return Convert.ToInt32(Amt1);
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

        public string Null2Str(object Str1)
        {
            string tStr1;
            try
            {
                if (DBNull.Value == (Str1))
                {
                    tStr1 = "";
                }
                else if (string.IsNullOrEmpty(Convert.ToString(Str1)))
                {
                    tStr1 = "";
                }
                else if (Convert.ToString(Str1) == "null")
                {
                    tStr1 = "";
                }
                else
                {
                    tStr1 = Str1.ToString();
                }
                return tStr1;
            }
            catch (Exception ex)
            {

                return Str1.ToString();
            }
        }

        public long GetMaxValueId(string Tblnm1, string fldnm1, string constr)
        {
            long ret = 0, MaxId_1 = 0;
            DataTable dt1;
            string str1 = "";

            try
            {
                MaxId_1 = 0;

                str1 = "";
                str1 = "Select Max(" + fldnm1 + ") as " + fldnm1 + " From " + Tblnm1 + " ";
                dt1 = FillDataTable(str1, Tblnm1, constr);

                if (dt1.Rows.Count > 0)
                {
                    MaxId_1 = 1 + Null2lng(dt1.Rows[0]["" + fldnm1 + ""]);
                }

                ret = MaxId_1;

                return ret;

            }
            catch (Exception ex)
            {
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace ?? "";
                int lastBack = err.LastIndexOf("\\");
                string errForm = (lastBack >= 0 && lastBack < err.Length - 1) ? err.Substring(lastBack + 1).Trim() : err.Trim();
                int colonIdx = errForm.IndexOf(":");
                string frmname = (colonIdx > 0) ? errForm.Substring(0, colonIdx) : (string.IsNullOrEmpty(errForm) ? "Unknown" : errForm);
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, Guid.Empty);
                return ret;
            }
        }

        public string GetMaxValue(string maxvalue_1, string constr)
        {
            string MaxId_1 = "", ret = "";

            try
            {

                string str1 = "";
                str1 = " select custno from userinfo ";
                DataTable dt1 = FillDataTable(str1, "userinfo", constr);

                if (dt1.Rows.Count > 0)
                {
                    MaxId_1 = Null2Str(Null2lng(dt1.Rows[0]["custno"])) + "" + maxvalue_1;
                }

                ret = MaxId_1;

                return ret;

            }
            catch (Exception ex)
            {
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace ?? "";
                int lastBack = err.LastIndexOf("\\");
                string errForm = (lastBack >= 0 && lastBack < err.Length - 1) ? err.Substring(lastBack + 1).Trim() : err.Trim();
                int colonIdx = errForm.IndexOf(":");
                string frmname = (colonIdx > 0) ? errForm.Substring(0, colonIdx) : (string.IsNullOrEmpty(errForm) ? "Unknown" : errForm);
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, Guid.Empty);
                return ret;
            }
        }

        public string GetValue(string TblNm, string Fieldnm, string idFldNm, string id1, string constr)
        {
            string strRetValue = "", strsql = "";
            DataTable DtRetValue;
            try
            {
                strsql = "SELECT " + Convert.ToString(Fieldnm) + " FROM " + Convert.ToString(TblNm) + " " +
                                " WHERE " + Convert.ToString(idFldNm) + " = '" + Convert.ToString(id1) + "'";
                DtRetValue = FillDataTable(strsql, "Table", constr);
                if (DtRetValue.Rows.Count > 0)
                {
                    strRetValue = Convert.ToString(DtRetValue.Rows[0]["" + Fieldnm + ""]);
                }

                return strRetValue;
            }
            catch (Exception ex)
            {
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace ?? "";
                int lastBack = err.LastIndexOf("\\");
                string errForm = (lastBack >= 0 && lastBack < err.Length - 1) ? err.Substring(lastBack + 1).Trim() : err.Trim();
                int colonIdx = errForm.IndexOf(":");
                string frmname = (colonIdx > 0) ? errForm.Substring(0, colonIdx) : (string.IsNullOrEmpty(errForm) ? "Unknown" : errForm);
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, Guid.Empty);
                return strRetValue;
            }

        }

        public PhysicalAddress GetMacAddress()
        {
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                // Only consider Ethernet network interfaces
                if (nic.NetworkInterfaceType == NetworkInterfaceType.Ethernet &&
                    nic.OperationalStatus == OperationalStatus.Up)
                {
                    return nic.GetPhysicalAddress();
                }
            }

            return null;
        }

        public static bool CheckMacAddress(string MacAddress)
        {
            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                // Only consider Ethernet network interfaces
                if (MacAddress == Convert.ToString(nic.GetPhysicalAddress()))
                {
                    return true;
                }
            }
            return false;
        }

    }
}
