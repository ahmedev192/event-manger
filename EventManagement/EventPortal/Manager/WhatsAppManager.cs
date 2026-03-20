using Microsoft.Extensions.Configuration;
using System.Data;
using System.Net;
using System.Threading.Tasks;
using System;
using AspDotNet.FTPHelper;

namespace EventPortal.Manager
{
    public class WhatsAppManager
    {
        private readonly IConfiguration _configuration;

        public WhatsAppManager(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void sendwhatsapptopatient(string smsfor, string smstype, string smssubtype, string patientid, string modulename, string moduleid, string comptype)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            try
            {

                string uhid_1 = "", patientname_1 = "", regdate_1 = "", refbyname_1 = "", admissiondate_1 = "", admissiontime_1 = "", wardname_1 = "", bedname_1 = "", discstatus_1 = "";
                string sqlstr = "", smstemplate = "", mobileno_1 = "", mobileno_2 = "", wstr = "", doctorname_1 = "", appdate_1 = "", apptime_1 = "", appfor_1 = "", recamount_1 = "";
                string compname_1 = "", compaddr_1 = "", compcity_1 = "", compstate_1 = "", compcountry_1 = "", compphone_1 = "", compmobile_1 = "", compcurname_1 = "";
                string smsdltid_1 = "", smstemplatestr_1 = "", paymenttype_1 = "", whatsappbaseurl_1 = "", whatsappacctoken_1 = "", whatsappinstid_1 = "", whatsappmsgsevenable_1 = "", transapikey_1 = "", transcountrycode_1 = "";
                bool sendsmsreq = false;
                bool modulerecfound = false;
                string histid = "", histid_1 = "";
                long whatsappcount = 0, smssentcount = 0;

                DataTable dt, dt1, dt2;

                #region get smsdetails

                sqlstr = "";
                sqlstr = " select * from scsettings where settingname in ('whatsappbaseurl','whatsappacctoken','whatsappinstid','whatsappcount','whatsappmsgsevenable') ";
                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);

                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappbaseurl")
                        {
                            whatsappbaseurl_1 = Convert.ToString(dt.Rows[cnt]["settingvalue"]);
                        }
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappacctoken")
                        {
                            whatsappacctoken_1 = Convert.ToString(dt.Rows[cnt]["settingvalue"]);
                        }
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappinstid")
                        {
                            whatsappinstid_1 = Convert.ToString(dt.Rows[cnt]["settingvalue"]);
                        }
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappmsgsevenable")
                        {
                            whatsappmsgsevenable_1 = Convert.ToString(dt.Rows[cnt]["settingvalue"]);
                        }
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappcount")
                        {
                            whatsappcount = clsgen.Null2lng(dt.Rows[cnt]["settingvalue"]);
                        }
                    }
                }

                #endregion

                #region get sms history count

                sqlstr = "select count(*) as tothis from whatsapphistory ";
                dt = clsgen.FillDataTable(sqlstr, "hist", constr);
                if (dt.Rows.Count > 0)
                {
                    smssentcount = clsgen.Null2lng(dt.Rows[0]["tothis"]);
                }

                #endregion

                #region get companydetails

                if (comptype != "")
                {
                    sqlstr = " select infoid,compname,compshname,compaddr1 + ' ' + compaddr2 + ' ' + compaddr3 as compaddr,compcity,compstate,compcontry, " +
                                " compphone,compmobile1,currencyname from userinfo Where modulename = '" + comptype + "' ";
                    dt2 = clsgen.FillDataTable(sqlstr, "userinfo", constr);
                    if (dt2.Rows.Count > 0)
                    {
                        modulerecfound = true;
                        compname_1 = Convert.ToString(dt2.Rows[0]["compshname"]);
                        compaddr_1 = Convert.ToString(dt2.Rows[0]["compaddr"]);
                        compcity_1 = Convert.ToString(dt2.Rows[0]["compcity"]);
                        compstate_1 = Convert.ToString(dt2.Rows[0]["compstate"]);
                        compcountry_1 = Convert.ToString(dt2.Rows[0]["compcontry"]);
                        compphone_1 = Convert.ToString(dt2.Rows[0]["compphone"]);
                        compmobile_1 = Convert.ToString(dt2.Rows[0]["compmobile1"]);
                        compcurname_1 = Convert.ToString(dt2.Rows[0]["currencyname"]);
                    }
                    else
                    {
                        modulerecfound = false;
                    }
                }

                if (modulerecfound == false)
                {
                    sqlstr = "";
                    sqlstr = " select infoid,compname,compshname,compaddr1 + ' ' + compaddr2 + ' ' + compaddr3 as compaddr,compcity,compstate,compcontry, " +
                                " compphone,compmobile1,currencyname from userinfo where infoid = 1 ";
                    dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);
                    if (dt2.Rows.Count > 0)
                    {
                        compname_1 = Convert.ToString(dt2.Rows[0]["compshname"]);
                        compaddr_1 = Convert.ToString(dt2.Rows[0]["compaddr"]);
                        compcity_1 = Convert.ToString(dt2.Rows[0]["compcity"]);
                        compstate_1 = Convert.ToString(dt2.Rows[0]["compstate"]);
                        compcountry_1 = Convert.ToString(dt2.Rows[0]["compcontry"]);
                        compphone_1 = Convert.ToString(dt2.Rows[0]["compphone"]);
                        compmobile_1 = Convert.ToString(dt2.Rows[0]["compmobile1"]);
                        compcurname_1 = Convert.ToString(dt2.Rows[0]["currencyname"]);
                    }
                }

                #endregion

                #region get smstemplate

                sqlstr = "";
                sqlstr = " select * from smstemplate where smssubtype='" + smssubtype + "' and smsfor='" + smsfor + "'  and smstype = '" + smstype + "' ";
                dt1 = clsgen.FillDataTable(sqlstr, "smssetting", constr);

                if (dt1.Rows.Count > 0)
                {
                    smstemplatestr_1 = Convert.ToString(dt1.Rows[0]["smseng"]);
                    smsdltid_1 = Convert.ToString(dt1.Rows[0]["smsdltid"]);

                    if (Convert.ToString(dt1.Rows[0]["senderid"]) != "")
                    {
                        whatsappmsgsevenable_1 = Convert.ToString(dt1.Rows[0]["senderid"]);
                    }
                }

                #endregion

                #region createsmstemplate

                if (smsfor.ToLower() == "patient")
                {
                    switch (smstype.ToLower().Trim())
                    {
                        case "patient":

                            sqlstr = "";
                            //sqlstr = "Select patid,uhid,patientname,convert(nvarchar,regdate,103) as regdate, mobileno From patientmasterlist where patid = '" + Convert.ToString(patientid) + "' ";
                            sqlstr = " Select patid,uhid, case when isnull(prefix,'') ='' then '' else prefix + ' ' end + ''+  firstname as patientname,convert(nvarchar,regdate,103) as regdate, mobileno From patientmaster " +
                                            " where patid = '" + Convert.ToString(patientid) + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);
                            if (dt2.Rows.Count > 0)
                            {
                                uhid_1 = Convert.ToString(dt2.Rows[0]["uhid"]).Trim();
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]).Trim();
                                regdate_1 = Convert.ToString(dt2.Rows[0]["regdate"]).Trim();
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]).Trim();
                            }

                            if (smssubtype.ToLower() == "patient registration")
                            {
                                sqlstr = "select * from smssetting where isnull(patientregistration,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientCode$", uhid_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                            }

                            break;

                        case "appointment":

                            sqlstr = "";
                            sqlstr = " select case when isnull(prefix,'') ='' then '' else prefix + ' ' end + ''+  firstname as patientname,staffname,convert(nvarchar,appdate,103) as appdate,apptime," +
                                " patientmaster.mobileno,appointmentfor from patappointment " +
                                " inner join patientmaster on (patappointment.patid=patientmaster.patid) " +
                                " inner join staffmasterlist on (patappointment.doctorid=staffmasterlist.staffid) " +
                                " where patappointment.appid =  '" + moduleid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "appointment", constr);

                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                doctorname_1 = Convert.ToString(dt2.Rows[0]["staffname"]);
                                appdate_1 = Convert.ToString(dt2.Rows[0]["appdate"]);
                                apptime_1 = Convert.ToString(dt2.Rows[0]["apptime"]);
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                                appfor_1 = Convert.ToString(dt2.Rows[0]["appointmentfor"]);
                            }

                            if (smssubtype.ToLower() == "schedule appointment")
                            {
                                sqlstr = "select * from smssetting where isnull(bookedappointment,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }
                            else if (smssubtype.ToLower() == "cancel appointment")
                            {
                                sqlstr = "select * from smssetting where isnull(cancelledappointment,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }
                            else if (smssubtype.ToLower() == "reschedule appointment")
                            {
                                sqlstr = "select * from smssetting where isnull(bookedappointment,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }
                            else if (smssubtype.ToLower() == "confirm appointmentt")
                            {
                                sqlstr = "select * from smssetting where isnull(bookedappointment,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DoctorName$", doctorname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AppointmentDate$", appdate_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AppointmentTime$", apptime_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AppointmentFor$", appfor_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                            }

                            break;

                        case "admission":

                            sqlstr = "";
                            sqlstr = " select  case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patientname, " +
                                        " patientmaster.mobileno as patmobileno, " +
                                        " admission.admissiondate,admission.admissiontime, " +
                                        " admissionlist.wardname,admissionlist.bedname,admissionlist.staffname,staffmaster.mobileno as staffmobileno,  " +
                                        " referencemaster.refname,referencemaster.mobileno as refmobileno " +
                                        " from admissionlist inner join admission on (admission.admissionid = admissionlist.admissionid) " +
                                        " inner join patientmaster on (admission.patid = patientmaster.patid) " +
                                        " inner join staffmaster on (admission.doctorid = staffmaster.staffid) " +
                                        " left join referencemaster on (admission.refbyid = referencemaster.refid)  " +
                                        " where admissionlist.admissionid = '" + moduleid + "' and admission.patid = '" + patientid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);
                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                admissiondate_1 = Convert.ToDateTime(dt2.Rows[0]["admissiondate"]).ToString("dd/MM/yyyy");
                                admissiontime_1 = Convert.ToDateTime(dt2.Rows[0]["admissiontime"]).ToString("HH:mm:ss");
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["patmobileno"]);
                                wardname_1 = Convert.ToString(dt2.Rows[0]["wardname"]);
                                bedname_1 = Convert.ToString(dt2.Rows[0]["bedname"]);
                                doctorname_1 = Convert.ToString(dt2.Rows[0]["staffname"]);
                                refbyname_1 = Convert.ToString(dt2.Rows[0]["refname"]);
                            }

                            if (smssubtype.ToLower() == "ipd registration")
                            {
                                sqlstr = "select * from smssetting where isnull(patientadmission,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Ward$", wardname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$RoomNo$", bedname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DoctorName$", doctorname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Referred By$", refbyname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AdmissionDate$", admissiondate_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AdmissionTime$", admissiontime_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                            }

                            break;

                        case "discharge":

                            //sqlstr = "";
                            //sqlstr = " select admissionlist.patientname,patientmaster.mobileno as patmobileno, dischargenotes.discdate,dischargenotes.disctime,  " +
                            //        " dischargenotes.discstatus,admissionlist.wardname,admissionlist.bedname,admissionlist.staffname,staffmaster.mobileno as staffmobileno,  " +
                            //        " referencemaster.refname,referencemaster.mobileno as refmobileno from dischargenotes " +
                            //        " inner join admissionlist on (dischargenotes.admissionid = admissionlist.admissionid) " +
                            //        " inner join admission on (admission.admissionid = admissionlist.admissionid) " +
                            //        " inner join patientmaster on (admission.patid = patientmaster.patid) " +
                            //        " inner join staffmaster on (admission.doctorid = staffmaster.staffid) " +
                            //        " left join referencemaster on (admission.refbyid = referencemaster.refid) " +
                            //        " where dischargenotes.discid = '" + moduleid + "' and dischargenotes.patid = '" + patientid + "' ";
                            //dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist");
                            //if (dt2.Rows.Count > 0)
                            //{
                            //    patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                            //    admissiondate_1 = Convert.ToDateTime(dt2.Rows[0]["discdate"]).ToString("dd/MM/yyyy");
                            //    admissiontime_1 = Convert.ToDateTime(dt2.Rows[0]["disctime"]).ToString("HH:mm:ss");
                            //    discstatus_1 = Convert.ToString(dt2.Rows[0]["discstatus"]);
                            //    mobileno_1 = Convert.ToString(dt2.Rows[0]["patmobileno"]);
                            //    wardname_1 = Convert.ToString(dt2.Rows[0]["wardname"]);
                            //    bedname_1 = Convert.ToString(dt2.Rows[0]["bedname"]);
                            //    doctorname_1 = Convert.ToString(dt2.Rows[0]["staffname"]);
                            //    refbyname_1 = Convert.ToString(dt2.Rows[0]["refname"]);
                            //}

                            //if (smssubtype.ToLower() == "discharge")
                            //{
                            //    sqlstr = "select * from smssetting where isnull(patientdischarge,0) = 1";
                            //    dt = clsgen.FillDataTable(sqlstr, "smssetting");
                            //    if (dt.Rows.Count > 0)
                            //    {
                            //        sendsmsreq = true;
                            //    }
                            //}

                            //if (Convert.ToString(smstemplatestr_1) != "")
                            //{
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$Ward$", wardname_1);
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$RoomNo$", bedname_1);
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$PatientConditionAtDischarge$", discstatus_1);
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$DoctorName$", doctorname_1);
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$Referred By$", refbyname_1);
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$DischargeDate$", admissiondate_1);
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$DischargeTime$", admissiontime_1);

                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                            //    smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                            //}

                            break;

                        case "bill":

                            sqlstr = "";
                            sqlstr = " select patientmaster.uhid,case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patname, " +
                                        " receiptamount,paymenttype, mobileno from receiptentry " +
                                        " left join patientmaster on (receiptentry.patid=patientmaster.patid) " +
                                        " where receiptentry.receiptid = '" + moduleid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);

                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patname"]);
                                uhid_1 = Convert.ToString(dt2.Rows[0]["uhid"]);
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                                paymenttype_1 = Convert.ToString(dt2.Rows[0]["paymenttype"]);
                                recamount_1 = clsgen.Null2Dbl(dt2.Rows[0]["receiptamount"]).ToString("0.00");
                            }

                            if (smssubtype.ToLower() == "patient receipt")
                            {
                                sqlstr = "select * from smssetting where isnull(receiptentry,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientCode$", uhid_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$ReceiptAmount$", recamount_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PaymentBy$", paymenttype_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CurrencySName$", compcurname_1);
                            }

                            break;

                        case "laboratory":

                            if (smssubtype.ToLower() == "pathology receipt")
                            {
                                sqlstr = "";
                                sqlstr = " select patientmaster.uhid,case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patname, " +
                                            " receiptamount,paymenttype, mobileno from receiptentry " +
                                            " left join patientmaster on (receiptentry.patid=patientmaster.patid) " +
                                            " where receiptentry.receiptid = '" + moduleid + "' ";
                                dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);

                                if (dt2.Rows.Count > 0)
                                {
                                    patientname_1 = Convert.ToString(dt2.Rows[0]["patname"]);
                                    uhid_1 = Convert.ToString(dt2.Rows[0]["uhid"]);
                                    mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                                    paymenttype_1 = Convert.ToString(dt2.Rows[0]["paymenttype"]);
                                    recamount_1 = clsgen.Null2Dbl(dt2.Rows[0]["receiptamount"]).ToString("0.00");
                                }
                            }
                            else if (smssubtype.ToLower() == "pathology result")
                            {
                                sqlstr = "";
                                sqlstr = " select case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patientname, patientmasterlist.mobileno from labresult " +
                                            " inner join patientmasterlist on (labresult.patid=patientmasterlist.patid) " +
                                            " left join patientmaster on (patientmasterlist.patid=patientmaster.patid) " +
                                            " where labresult.resultid = '" + moduleid + "' ";
                                dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);

                                if (dt2.Rows.Count > 0)
                                {
                                    patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                    mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                                }
                            }

                            if (smssubtype.ToLower() == "pathology receipt")
                            {
                                sqlstr = "select * from smssetting where isnull(pathologyreceipt,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }
                            else if (smssubtype.ToLower() == "pathology result")
                            {
                                sqlstr = "select * from smssetting where isnull(pathologyresult,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientCode$", uhid_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$ReceiptAmount$", recamount_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Amount$", recamount_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PaymentBy$", paymenttype_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CurrencySName$", compcurname_1);
                            }

                            break;

                        case "radiology":

                            if (smssubtype.ToLower() == "diagnostics receipt")
                            {
                                sqlstr = "";
                                //sqlstr = " select patientmaster.uhid,case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patname,receiptamount,paymenttype, mobileno from radioreceiptentry " +
                                //            " left join patientmaster on (radioreceiptentry.patid=patientmaster.patid) " +
                                //            " where radioreceiptentry.receiptid = '" + moduleid + "' ";

                                sqlstr = " select patientmaster.uhid,case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patname, " +
                                            " receiptamount,paymenttype, mobileno from receiptentry " +
                                            " left join patientmaster on (receiptentry.patid=patientmaster.patid) " +
                                            " where receiptentry.receiptid = '" + moduleid + "' ";
                                dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);

                                if (dt2.Rows.Count > 0)
                                {
                                    patientname_1 = Convert.ToString(dt2.Rows[0]["patname"]);
                                    uhid_1 = Convert.ToString(dt2.Rows[0]["uhid"]);
                                    mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                                    paymenttype_1 = Convert.ToString(dt2.Rows[0]["paymenttype"]);
                                    recamount_1 = clsgen.Null2Dbl(dt2.Rows[0]["receiptamount"]).ToString("0.00");
                                }

                                sqlstr = "";
                                sqlstr = "select * from smssetting where isnull(diagnoreceipt,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }
                            else if (smssubtype.ToLower() == "diagnostics result")
                            {
                                sqlstr = "";
                                sqlstr = " select case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patientname, patientmasterlist.mobileno from radioresult " +
                                            " inner join patientmasterlist on (radioresult.patid=patientmasterlist.patid) " +
                                            " inner join patientmaster on (patientmaster.patid=patientmasterlist.patid) " +
                                            " where radioresult.resultid = '" + moduleid + "' ";
                                dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);

                                if (dt2.Rows.Count > 0)
                                {
                                    patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                    mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                                }

                                sqlstr = "";
                                sqlstr = "select * from smssetting where isnull(diagnoresult,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientCode$", uhid_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$ReceiptAmount$", recamount_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Amount$", recamount_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PaymentBy$", paymenttype_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CurrencySName$", compcurname_1);
                            }

                            break;

                        case "pharmacy":

                            sqlstr = "";
                            sqlstr = " select patientmaster.uhid, case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patname,receiptamount,paymenttype, mobileno from salesreceiptentry " +
                                        " left join patientmaster on (salesreceiptentry.patid=patientmaster.patid) " +
                                        " where salesreceiptentry.receiptid = '" + moduleid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);

                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patname"]);
                                uhid_1 = Convert.ToString(dt2.Rows[0]["uhid"]);
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                                paymenttype_1 = Convert.ToString(dt2.Rows[0]["paymenttype"]);
                                recamount_1 = clsgen.Null2Dbl(dt2.Rows[0]["receiptamount"]).ToString("0.00");
                            }

                            sqlstr = "";
                            sqlstr = "select * from smssetting where isnull(pharmareceipt,0) = 1";
                            dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                            if (dt.Rows.Count > 0)
                            {
                                sendsmsreq = true;
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientCode$", uhid_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$ReceiptAmount$", recamount_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Amount$", recamount_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PaymentBy$", paymenttype_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CurrencySName$", compcurname_1);
                            }

                            break;

                        default:
                            break;
                    }
                }
                else if (smsfor.ToLower() == "doctor")
                {
                    switch (smstype.ToLower().Trim())
                    {
                        case "appointment":

                            sqlstr = "";
                            sqlstr = " select  case when isnull(prefix,'') ='' then '' else prefix + ' ' end + ''+  firstname as patientname,a.staffname, " +
                                " convert(nvarchar,appointmententrylist.appdate,103) as appdate,appointmententrylist.apptime,a.mobileno,a.mobileno1,appointmententrylist.appointmentfor " +
                                " from appointmententrylist " +
                                " inner join (select appid,doctorid,staffmaster.mobileno,staffmaster.mobileno1, case when isnull(staffmaster.prefix,'') ='' then '' else staffmaster.prefix + ' ' end + ''+  staffmaster.firstname as staffname " +
                                " from patappointment inner join staffmaster on  " +
                                " (patappointment.doctorid=staffmaster.staffid)) a on (appointmententrylist.appid=a.appid) " +
                                " inner join patappointment on  appointmententrylist.appid = patappointment.appid " +
                                " inner join patientmaster on patappointment.patid = patientmaster.patid " +
                                " where appointmententrylist.appid =  '" + moduleid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "appointment", constr);

                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                doctorname_1 = Convert.ToString(dt2.Rows[0]["staffname"]);
                                appdate_1 = Convert.ToString(dt2.Rows[0]["appdate"]);
                                apptime_1 = Convert.ToString(dt2.Rows[0]["apptime"]);
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                                mobileno_2 = Convert.ToString(dt2.Rows[0]["mobileno1"]);
                                appfor_1 = Convert.ToString(dt2.Rows[0]["appointmentfor"]);
                            }

                            if (smssubtype.ToLower() == "appointment for")
                            {
                                sqlstr = "select * from smssetting where isnull(bookedappointmentdoc,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DoctorName$", doctorname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AppointmentDate$", appdate_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AppointmentTime$", apptime_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AppointmentFor$", appfor_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                            }

                            break;

                        case "admission":

                            sqlstr = "";
                            sqlstr = " select  case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patientname,patientmaster.mobileno as patmobileno, admission.admissiondate,admission.admissiontime, " +
                                        " admissionlist.wardname,admissionlist.bedname, case when isnull(staffmaster.prefix,'') ='' then '' else staffmaster.prefix + ' ' end + ''+  staffmaster.firstname as staffname, " +
                                        " staffmaster.mobileno as staffmobileno,  staffmaster.mobileno1 as staffmobileno1,  " +
                                        " referencemaster.refname,referencemaster.mobileno as refmobileno " +
                                        " from admissionlist inner join admission on (admission.admissionid = admissionlist.admissionid) " +
                                        " inner join patientmaster on (admission.patid = patientmaster.patid) " +
                                        " inner join staffmaster on (admission.doctorid = staffmaster.staffid) " +
                                        " left join referencemaster on (admission.refbyid = referencemaster.refid)  " +
                                        " where admissionlist.admissionid = '" + moduleid + "' and admission.patid = '" + patientid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);
                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                admissiondate_1 = Convert.ToDateTime(dt2.Rows[0]["admissiondate"]).ToString("dd/MM/yyyy");
                                admissiontime_1 = Convert.ToDateTime(dt2.Rows[0]["admissiontime"]).ToString("HH:mm:ss");
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["staffmobileno"]);
                                mobileno_2 = Convert.ToString(dt2.Rows[0]["staffmobileno1"]);
                                wardname_1 = Convert.ToString(dt2.Rows[0]["wardname"]);
                                bedname_1 = Convert.ToString(dt2.Rows[0]["bedname"]);
                                doctorname_1 = Convert.ToString(dt2.Rows[0]["staffname"]);
                                refbyname_1 = Convert.ToString(dt2.Rows[0]["refname"]);
                            }

                            if (smssubtype.ToLower() == "ipd registration")
                            {
                                sqlstr = "select * from smssetting where isnull(patadmissiontodr,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Ward$", wardname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$RoomNo$", bedname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DoctorName$", doctorname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Referred By$", refbyname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AdmissionDate$", admissiondate_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AdmissionTime$", admissiontime_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                            }

                            break;

                        case "discharge":

                            sqlstr = "";
                            sqlstr = " select case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patientname,patientmaster.mobileno as patmobileno, dischargenotes.discdate,dischargenotes.disctime,  " +
                                    " dischargenotes.discstatus,admissionlist.wardname,admissionlist.bedname, case when isnull(staffmaster.prefix,'') ='' then '' else staffmaster.prefix + ' ' end + ''+  staffmaster.firstname as staffname, " +
                                    " staffmaster.mobileno as staffmobileno,  staffmaster.mobileno1 as staffmobileno1,  " +
                                    " referencemaster.refname,referencemaster.mobileno as refmobileno from dischargenotes " +
                                    " inner join admissionlist on (dischargenotes.admissionid = admissionlist.admissionid) " +
                                    " inner join admission on (admission.admissionid = admissionlist.admissionid) " +
                                    " inner join patientmaster on (admission.patid = patientmaster.patid) " +
                                    " inner join staffmaster on (admission.doctorid = staffmaster.staffid) " +
                                    " left join referencemaster on (admission.refbyid = referencemaster.refid) " +
                                    " where dischargenotes.discid = '" + moduleid + "' and dischargenotes.patid = '" + patientid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);
                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                admissiondate_1 = Convert.ToDateTime(dt2.Rows[0]["discdate"]).ToString("dd/MM/yyyy");
                                admissiontime_1 = Convert.ToDateTime(dt2.Rows[0]["disctime"]).ToString("HH:mm:ss");
                                discstatus_1 = Convert.ToString(dt2.Rows[0]["discstatus"]);
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["staffmobileno"]);
                                mobileno_2 = Convert.ToString(dt2.Rows[0]["staffmobileno1"]);
                                wardname_1 = Convert.ToString(dt2.Rows[0]["wardname"]);
                                bedname_1 = Convert.ToString(dt2.Rows[0]["bedname"]);
                                doctorname_1 = Convert.ToString(dt2.Rows[0]["staffname"]);
                                refbyname_1 = Convert.ToString(dt2.Rows[0]["refname"]);
                            }

                            if (smssubtype.ToLower() == "discharge")
                            {
                                sqlstr = "select * from smssetting where isnull(patdischargetodr,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Ward$", wardname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$RoomNo$", bedname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientConditionAtDischarge$", discstatus_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DoctorName$", doctorname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Referred By$", refbyname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DischargeDate$", admissiondate_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DischargeTime$", admissiontime_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                            }

                            break;

                        default:
                            break;
                    }
                }
                else if (smsfor.ToLower() == "referred by")
                {
                    switch (smstype.ToLower().Trim())
                    {
                        case "patient":

                            sqlstr = "";
                            sqlstr = " select patientmasterlist.patid,patientmasterlist.uhid,case when isnull(prefix,'') ='' then '' else prefix + ' ' end + ''+  firstname as patientname, " +
                                        " referencemaster.refname,referencemaster.mobileno " +
                                        " from patientmasterlist inner join(select patid, prefix, firstname, refbyid from patientmaster) a on(patientmasterlist.patid= a.patid) " +
                                        "  inner join referencemaster on(a.refbyid= referencemaster.refid) " +
                                        " where patientmasterlist.patid = '" + Convert.ToString(patientid) + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);
                            if (dt2.Rows.Count > 0)
                            {
                                uhid_1 = Convert.ToString(dt2.Rows[0]["uhid"]);
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                refbyname_1 = Convert.ToString(dt2.Rows[0]["refname"]);
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["mobileno"]);
                            }

                            if (smssubtype.ToLower() == "patient registration")
                            {
                                sqlstr = "select * from smssetting where isnull(patientregistrationtoref,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientCode$", uhid_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Referred By$", refbyname_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                            }

                            break;

                        case "admission":

                            sqlstr = "";
                            sqlstr = " select case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patientname, " +
                                        " patientmaster.mobileno as patmobileno, admission.admissiondate,admission.admissiontime, " +
                                        " admissionlist.wardname,admissionlist.bedname,admissionlist.staffname,staffmaster.mobileno as staffmobileno,  " +
                                        " referencemaster.refname,referencemaster.mobileno as refmobileno " +
                                        " from admissionlist inner join admission on (admission.admissionid = admissionlist.admissionid) " +
                                        " inner join patientmaster on (admission.patid = patientmaster.patid) " +
                                        " inner join staffmaster on (admission.doctorid = staffmaster.staffid) " +
                                        " left join referencemaster on (admission.refbyid = referencemaster.refid)  " +
                                        " where admissionlist.admissionid = '" + moduleid + "' and admission.patid = '" + patientid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);
                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                admissiondate_1 = Convert.ToDateTime(dt2.Rows[0]["admissiondate"]).ToString("dd/MM/yyyy");
                                admissiontime_1 = Convert.ToDateTime(dt2.Rows[0]["admissiontime"]).ToString("HH:mm:ss");
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["refmobileno"]);
                                wardname_1 = Convert.ToString(dt2.Rows[0]["wardname"]);
                                bedname_1 = Convert.ToString(dt2.Rows[0]["bedname"]);
                                doctorname_1 = Convert.ToString(dt2.Rows[0]["staffname"]);
                                refbyname_1 = Convert.ToString(dt2.Rows[0]["refname"]);
                            }

                            if (smssubtype.ToLower() == "ipd registration")
                            {
                                sqlstr = "select * from smssetting where isnull(patadmissiontoref,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Ward$", wardname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$RoomNo$", bedname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DoctorName$", doctorname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Referred By$", refbyname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AdmissionDate$", admissiondate_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$AdmissionTime$", admissiontime_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                            }

                            break;

                        case "discharge":

                            sqlstr = "";
                            sqlstr = " select case when isnull(patientmaster.prefix,'') ='' then '' else patientmaster.prefix + ' ' end + ''+  patientmaster.firstname as patientname, " +
                                            " patientmaster.mobileno as patmobileno, dischargenotes.discdate,dischargenotes.disctime,  " +
                                            " dischargenotes.discstatus,admissionlist.wardname,admissionlist.bedname,admissionlist.staffname,staffmaster.mobileno as staffmobileno,  " +
                                            " referencemaster.refname,referencemaster.mobileno as refmobileno from dischargenotes " +
                                            " inner join admissionlist on (dischargenotes.admissionid = admissionlist.admissionid) " +
                                            " inner join admission on (admission.admissionid = admissionlist.admissionid) " +
                                            " inner join patientmaster on (admission.patid = patientmaster.patid) " +
                                            " inner join staffmaster on (admission.doctorid = staffmaster.staffid) " +
                                            " left join referencemaster on (admission.refbyid = referencemaster.refid) " +
                                            " where dischargenotes.discid = '" + moduleid + "' and dischargenotes.patid = '" + patientid + "' ";
                            dt2 = clsgen.FillDataTable(sqlstr, "patientmasterlist", constr);
                            if (dt2.Rows.Count > 0)
                            {
                                patientname_1 = Convert.ToString(dt2.Rows[0]["patientname"]);
                                admissiondate_1 = Convert.ToDateTime(dt2.Rows[0]["discdate"]).ToString("dd/MM/yyyy");
                                admissiontime_1 = Convert.ToDateTime(dt2.Rows[0]["disctime"]).ToString("HH:mm:ss");
                                discstatus_1 = Convert.ToString(dt2.Rows[0]["discstatus"]);
                                mobileno_1 = Convert.ToString(dt2.Rows[0]["refmobileno"]);
                                wardname_1 = Convert.ToString(dt2.Rows[0]["wardname"]);
                                bedname_1 = Convert.ToString(dt2.Rows[0]["bedname"]);
                                doctorname_1 = Convert.ToString(dt2.Rows[0]["staffname"]);
                                refbyname_1 = Convert.ToString(dt2.Rows[0]["refname"]);
                            }

                            if (smssubtype.ToLower() == "discharge")
                            {
                                sqlstr = "select * from smssetting where isnull(patdischargetoref,0) = 1";
                                dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);
                                if (dt.Rows.Count > 0)
                                {
                                    sendsmsreq = true;
                                }
                            }

                            if (Convert.ToString(smstemplatestr_1) != "")
                            {
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientName$", patientname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Ward$", wardname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$RoomNo$", bedname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$PatientConditionAtDischarge$", discstatus_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DoctorName$", doctorname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$Referred By$", refbyname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DischargeDate$", admissiondate_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$DischargeTime$", admissiontime_1);

                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyName$", compname_1);
                                smstemplatestr_1 = smstemplatestr_1.Replace("$CompanyPhone$", compphone_1);
                            }

                            break;

                        default:
                            break;
                    }
                }

                #endregion

                if (Convert.ToString(mobileno_1) != "" && Convert.ToString(smstemplatestr_1) != "" && sendsmsreq == true)
                {
                    bool sendsms_1 = false, sendsms_2 = false;

                    if (clsgen.Null2lng(smssentcount) <= clsgen.Null2lng(whatsappcount))
                    {
                        sendsms_2 = true;
                    }

                    if (sendsms_2 == true)
                    {

                        #region checksmssendornot

                        sqlstr = "";
                        sqlstr = " select * from whatsapphistory where smstype='" + smstype + "' and smssubtype = '" + smssubtype + "' and " +
                                " smsfor = '" + smsfor + "' and smstext = '" + smstemplatestr_1 + "' and mobileno = '" + mobileno_1 + "' ";
                        dt = clsgen.FillDataTable(sqlstr, "history", constr);

                        if (dt.Rows.Count > 0)
                        {
                            sendsms_1 = false;
                        }
                        else
                        {
                            sendsms_1 = true;
                        }

                        #endregion

                        if (sendsms_1 == true)
                        {

                            bool sendmsg = false;
                            long sendflg = 0;
                            string responseid = "";

                            #region insertvalueinhistory

                            histid_1 = "";


                            histid_1 = clsgen.Null2Str(clsgen.GetMaxValueId("labresult", "labresult", constr));
                            histid = clsgen.Null2Str(clsgen.GetMaxValue(clsgen.Null2Str(histid_1), constr));

                            string smsstatusret = "";

                            smsstatusret = whatsappbaseurl_1 + "?number=91" + mobileno_1 + "&type=text&message=" + smstemplatestr_1 + "&instance_id=" + whatsappinstid_1 + "&access_token=" + whatsappacctoken_1;

                            sqlstr = "";
                            sqlstr = "insert into whatsapphistory (histid,histid1,mobileno,smstype,smssubtype,smsfor,smstext,sendflg,sendmsg,smsstatus,senddate,sendtime,smsweblink) values ( " +
                                    " '" + Convert.ToString(histid) + "', '" + Convert.ToString(histid_1) + "', '" + Convert.ToString(mobileno_1) + "', " +
                                    " '" + Convert.ToString(smstype) + "', '" + Convert.ToString(smssubtype) + "',   '" + Convert.ToString(smsfor) + "', " +
                                    " '" + Convert.ToString(smstemplatestr_1) + "', '', 0, '', '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', " +
                                    " '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "',  '" + smsstatusret + "' )  ";
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                            #endregion
                            ServicePointManager.Expect100Continue = true;
                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                            WebRequest request = WebRequest.Create(smsstatusret);
                            request.Method = "GET";
                            WebResponse response = request.GetResponse();

                            sendmsg = true;

                            #region update sms history status

                            sqlstr = " ";
                            sqlstr = " Update whatsapphistory Set sendmsg = '" + sendmsg + "', sendflg = '" + sendflg + "', smsstatus = '" + responseid + "' Where histid = " + histid;
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                            #endregion

                        }

                    }
                    else
                    {
                        //MessageBox.Show("All Purchase SMS are completed. Recharge SMS Package. Kindly contact your System Administrator.", clspublicvariables.Product_Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }



            }
            catch (System.Exception ex)
            {
                Guid IdVal = new Guid();
                clsErrorHendler clserr = new clsErrorHendler();
                string err = ex.StackTrace;
                string errForm = Convert.ToString(err.Substring(err.LastIndexOf("\\") + 1));
                string frmname = Convert.ToString(errForm.Substring(0, errForm.IndexOf(":")));
                clserr.ProcErrorHandler(Convert.ToString(ex.Message.ToString()), frmname, errForm, constr, IdVal);

                throw;
            }
        }

        public async Task<int> sendreporttowhatsapp(string reportpath, string pdffilename_1, string rpttext_1, string rptname_1, string whatsappno_1)
        {
            var constr = _configuration.GetConnectionString("DefaultConnection");
            GeneralEntity clsgen = new GeneralEntity();
            int output = 0;
            try
            {

                string sqlstr = "", whatsappbaseurl_1 = "", whatsappacctoken_1 = "", whatsappinstid_1 = "", whatsappmsgsevenable_1 = "";
                long whatsappcount = 0, smssentcount = 0;
                string custid = "", tenantid = "";
                long custno = 0, phcode=0;

                //upload report on file server

                string ftpUsername = "", ftpPassword = "", ftpServerName = "", onlineserverlink = "";

                #region getwhatsappcredentials

                sqlstr = "";
                sqlstr = " select * from scsettings where settingname in ('whatsappbaseurl','whatsappacctoken','whatsappinstid','whatsappcount','whatsappmsgsevenable') ";
                DataTable dt = clsgen.FillDataTable(sqlstr, "smssetting", constr);

                if (dt.Rows.Count > 0)
                {
                    for (int cnt = 0; cnt < dt.Rows.Count; cnt++)
                    {
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappbaseurl")
                        {
                            whatsappbaseurl_1 = Convert.ToString(dt.Rows[cnt]["settingvalue"]);
                        }
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappacctoken")
                        {
                            whatsappacctoken_1 = Convert.ToString(dt.Rows[cnt]["settingvalue"]);
                        }
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappinstid")
                        {
                            whatsappinstid_1 = Convert.ToString(dt.Rows[cnt]["settingvalue"]);
                        }
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappmsgsevenable")
                        {
                            whatsappmsgsevenable_1 = Convert.ToString(dt.Rows[cnt]["settingvalue"]);
                        }
                        if (Convert.ToString(dt.Rows[cnt]["settingname"]) == "whatsappcount")
                        {
                            whatsappcount = clsgen.Null2lng(dt.Rows[cnt]["settingvalue"]);
                        }
                    }
                }

                #endregion

                if (whatsappbaseurl_1 != "")
                {
                    //ftpUsername = "curegenxclient";
                    //ftpPassword = "VaSTness@2024%$#";
                    //ftpServerName = "ftp://ftp.srtechnologies.org/" + pdffilename_1;

                    //onlineserverlink = "http://srtechnologies.org/CureGenXClient/" + pdffilename_1;

                    //using (var client = new WebClient())
                    //{
                    //    client.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                    //    client.UploadFile(ftpServerName, WebRequestMethods.Ftp.UploadFile, reportpath);
                    //}

                    onlineserverlink = reportpath;

                    sqlstr = "";
                    sqlstr = " select * from userinfo where infoid= 1";
                    DataTable dt1 = clsgen.FillDataTable(sqlstr, "usr", constr);
                    if (dt1.Rows.Count > 0)
                    {
                        tenantid = clsgen.Null2Str(dt1.Rows[0]["tenantid"]);
                        custid = clsgen.Null2Str(dt1.Rows[0]["custid"]);
                        custno = clsgen.Null2lng(dt1.Rows[0]["custno"]);
                        phcode = clsgen.Null2lng(dt1.Rows[0]["countrycode"]);
                    }

                    string smsstatusret = "";

                    string smstemplatestr_1 = "", attachfilename = "";

                    attachfilename = rptname_1;
                    smstemplatestr_1 = rpttext_1;
                    smsstatusret = whatsappbaseurl_1 + "?number="+ phcode + whatsappno_1 + "&type=media&message=" + smstemplatestr_1 + "&media_url=" + onlineserverlink + "&filename=" + attachfilename + "&instance_id=" + whatsappinstid_1 + "&access_token=" + whatsappacctoken_1;

                    #region get whatsapp history count

                    sqlstr = "select count(*) as tothis from whatsapphistory ";
                    dt = clsgen.FillDataTable(sqlstr, "hist", constr);
                    if (dt.Rows.Count > 0)
                    {
                        smssentcount = clsgen.Null2lng(dt.Rows[0]["tothis"]);
                    }

                    #endregion

                    bool sendsms_1 = false, sendsms_2 = false;

                    if (clsgen.Null2lng(smssentcount) <= clsgen.Null2lng(whatsappcount))
                    {
                        sendsms_2 = true;
                    }

                    if (sendsms_2 == true)
                    {

                        sendsms_1 = true;

                        if (sendsms_1 == true)
                        {

                            bool sendmsg = false;
                            long sendflg = 0;
                            string responseid = "";

                            #region insertvalueinhistory

                            string histid_1 = "", histid = "";

                            histid_1 = Convert.ToString(clsgen.GetMaxValueId("whatsapphistory", "histid1", constr));
                            histid = Convert.ToString(clsgen.GetMaxValue(histid_1, constr));

                            sqlstr = "";
                            sqlstr = "insert into whatsapphistory (histid,histid1,mobileno,smstype,smssubtype,smsfor,smstext,sendflg,sendmsg,smsstatus,senddate,sendtime,tenantid,smsweblink) values ( " +
                                    " '" + Convert.ToString(histid) + "', '" + Convert.ToString(histid_1) + "', '" + Convert.ToString(whatsappno_1) + "', " +
                                    " 'Report Send', '" + Convert.ToString(rptname_1) + "',   'Patient', " +
                                    " '" + Convert.ToString(smstemplatestr_1) + "', '', 0, '', '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', " +
                                    " '" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "', '" + tenantid + "', '" + smsstatusret + "' )  ";
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                            #endregion

                            ServicePointManager.Expect100Continue = true;
                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                            WebRequest request = WebRequest.Create(smsstatusret);
                            request.Method = "GET";
                            WebResponse response = request.GetResponse();

                            sendmsg = true;

                            #region update sms history status

                            sqlstr = " ";
                            sqlstr = " Update whatsapphistory Set sendmsg = '" + sendmsg + "', sendflg = '" + sendflg + "', smsstatus = '" + responseid + "' " +
                                            " Where histid = " + histid;
                            clsgen.ExecuteMsSqlCommand(sqlstr, constr);

                            #endregion

                            output = 1;
                        }

                    }
                    else
                    {
                        output = 2;
                    }
                }
                else
                {
                    output = 3;
                }
                return output;
            }
            catch (Exception ex)
            {
                output = 0;
                return output;
            }
        }

    }
}
