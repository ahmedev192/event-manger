using AutoMapper.Configuration;
using EventMasterService.Infrastructure.Helpers;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace EventMasterService.Infrastructure.Entity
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

                //if (connection.State == ConnectionState.Closed)
                //{
                connection.Open();
                //}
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
                //clsErrorHendler clserr = new clsErrorHendler();
                //clserr.err = ex.StackTrace;
                //clserr.errForm = Convert.ToString(clserr.err.Substring(clserr.err.LastIndexOf("\\") + 1));
                //clserr.frmname = Convert.ToString(clserr.errForm.Substring(0, clserr.errForm.IndexOf(":")));
                //clserr.LineNumber = Convert.ToString(clserr.errForm.Substring(clserr.errForm.IndexOf(":") + 1));
                //clserr.connectionString = connectionString;
                //clserr.ProcErrorHandler(ex.Message.ToString(), "GeneralEntity", "FillDataTable()", Convert.ToString(clserr.LineNumber));
                return dt;
            }
        }

        public bool ExecuteMsSqlCommand(string cmdStr, string connectionString)
        {
            try
            {
                SqlConnection connection = new SqlConnection(connectionString);
                //connection.Open();
                //if (connection.State == ConnectionState.Closed)
                //{
                connection.Open();
                //}
                SqlCommand cmd = new SqlCommand(cmdStr, connection);
                cmd.Prepare();
                cmd.ExecuteNonQuery();
                //connection.Close();
                connection.Close();
                connection.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                //clsErrorHendler clserr = new clsErrorHendler();
                //clserr.err = ex.StackTrace;
                //clserr.errForm = Convert.ToString(clserr.err.Substring(clserr.err.LastIndexOf("\\") + 1));
                //clserr.frmname = Convert.ToString(clserr.errForm.Substring(0, clserr.errForm.IndexOf(":")));
                //clserr.LineNumber = Convert.ToString(clserr.errForm.Substring(clserr.errForm.IndexOf(":") + 1));
                //clserr.connectionString = connectionString;
                //clserr.ProcErrorHandler(ex.Message.ToString(), "ClsGeneral", "ExecuteMsSqlCommand()", Convert.ToString(clserr.LineNumber));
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
        
        public float Null2Float(object Numbr1)
        {
            float Amt1;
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
                    Amt1 = (float)Numbr1;
                }

                return (float)Amt1;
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
                    Amt1 = (double)Numbr1;
                }

                return (double)Amt1;
            }
            catch (Exception ex)
            {

                return 0;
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
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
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
                    MaxId_1 = Null2Str( Null2lng(dt1.Rows[0]["custno"])) + "" + maxvalue_1;
                }

                ret = MaxId_1;

                return ret;

            }
            catch (Exception ex)
            {
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, Guid.Empty);
                return ret;
            }
        }

        private bool checkrecordexist(string DbTblNm, string dbFiledNm, string Id, string constr)
        {
            try
            {
                string sqlstr = "";
                DataTable dt, dt1;

                sqlstr = "";
                sqlstr = "select * from checkrecordexist where parenttblname = '" + DbTblNm + "' and parenttableid = '" + dbFiledNm + "' ";
                dt = FillDataTable(sqlstr, DbTblNm, constr);

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i <= dt.Rows.Count - 1; i++)
                    {
                        sqlstr = "";
                        sqlstr = "Select * from " + Convert.ToString(dt.Rows[i]["childtblname"]) + " " +
                                    " Where  " + Convert.ToString(dt.Rows[i]["childtableid"]) + " = '" + Id + "'  and isnull(delflg,0) = 0 ";
                        dt1 = FillDataTable(sqlstr, DbTblNm, constr);
                        if (dt1.Rows.Count > 0)
                        {
                            return false;
                        }
                        else
                        {
                            return true;
                        }
                    }
                }
                else
                {
                    return true;
                }

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool DeleteData(string DbTblNm, string dbFiledNm, string Id, string curloginid_1, string constr)
        {
            bool InsertRet = false;

            try
            {
                if (checkrecordexist(DbTblNm, dbFiledNm, Id, constr) == true)
                {
                    string StrSql = " Update " + DbTblNm + " set DelFlg=1, delby='" + curloginid_1 + "', deldatetime=getDate() where " + dbFiledNm + "='" + Id + "' ";
                    int ret1 = SqlHelper.ExecuteNonQuery(constr, CommandType.Text, StrSql);
                    InsertRet = true;
                }
                else
                {
                    InsertRet = false;
                }

                return InsertRet;
            }
            catch (Exception ex)
            {
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, Guid.Empty);
                return false;
            }
        }

    }

}