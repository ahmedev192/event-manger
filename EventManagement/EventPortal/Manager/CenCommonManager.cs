using DevExtreme.AspNet.Data;
using Event.Core.Entities.DTO;
using Nancy;
using Nancy.Json;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace EventPortal.Manager
{
    public class CenCommonManager<T> where T : class
    {
        public async Task<HttpResponseMessage> ListAll(string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetAllList";
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> AllFormsList(string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetAllFormsList";
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> GetCurrentAdmissionRegisterList(string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetCurrentAdmissionRegisterList";
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetWardChargeSetupList(string ServiceApiURL, string Id, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetWardChargeSetupList/" + Id;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> ListAllByCentreId(string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetAllList";
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ListAppAllByCentreDatewise(DateTime FromDate, DateTime ToDate, string staffid, string appstatus, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetAllListdatewise?fromdate=" + fromdate1 + "&todate=" + todate1 + "&staffid=" + staffid + "&appstatus=" + appstatus;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> GetCasualityAllListdatewise(DateTime FromDate, DateTime ToDate, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetCasualityAllListdatewise?fromdate=" + fromdate1 + "&todate=" + todate1;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> PendingResultApprovalList( string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "PendingResultApprovalList";
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> ListAllByCentreDatewise(DateTime FromDate, DateTime ToDate, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetAllListdatewise?fromdate=" + fromdate1 + "&todate=" + todate1;
                    response = await client.GetAsync(aabb);

                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetAllDeletedListdatewise(DateTime FromDate, DateTime ToDate, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetAllDeletedListdatewise?fromdate=" + fromdate1 + "&todate=" + todate1;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> ListAllByeDatewise(DateTime FromDate, DateTime ToDate, string apiname, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + apiname + "?fromdate=" + fromdate1 + "&todate=" + todate1;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> EmpListAllByDeptDatewise(DateTime attendate, double deptid, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1;

                fromdate1 = attendate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + "GetByid?attendate=" + fromdate1 + "&id=" + deptid;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> EpisodeListAllByDatewise(DateTime FromDate, DateTime ToDate, string ServiceApiURL, string apiname,  string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + apiname + "?fromdate=" + fromdate1 + "&todate=" + todate1;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ReportListCentreDatewise(DateTime FromDate, DateTime ToDate, string SearchStr, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?fromdate=" + fromdate1 + "&todate=" + todate1 + "&SearchStr=" + SearchStr;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> ReportListCentreDatewise1(DateTime FromDate, DateTime ToDate, string doctorname, string patcategory, string paidtype, string SearchStr, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?fromdate=" + fromdate1 + "&todate=" + todate1 + "&doctorname=" + doctorname + "&patcategory=" + patcategory + "&paidtype=" + paidtype + "&SearchStr=" + SearchStr;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> ReportListCentreDatewise2(DateTime FromDate, DateTime ToDate, string doctorname, string paidtype, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?fromdate=" + fromdate1 + "&todate=" + todate1 + "&doctorname=" + doctorname + "&paidtype=" + paidtype ;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ReportListCentreDatewiseCond(DateTime FromDate, DateTime ToDate, string casetype, string SearchStr, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?fromdate=" + fromdate1 + "&todate=" + todate1 + "&casetype=" + casetype + "&SearchStr=" + SearchStr;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> ReportListInvItemLedger(DateTime FromDate, DateTime ToDate, string deptid, string itemid, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?fromdate=" + fromdate1 + "&todate=" + todate1 + "&deptid=" + deptid + "&itemid=" + itemid;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> ReportListInvStockCond(string deptid, string itemgroupname, string itemname, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?deptid=" + deptid + "&itemgroupname=" + itemgroupname + "&itemname=" + itemname;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ReportListCentrewise(string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> GetInvPatientDetail(string Id, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetInvPatientDetail/" + Id;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetTieupPatientDetails(string admissionid, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetTieupPatientDetails?admissionid=" + admissionid;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetInsPatientDetails(string admissionid, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetInsPatientDetails?admissionid=" + admissionid;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetClaimPatientDtlList(string insid, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetClaimPatientDtlList?insid=" + insid;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetClaimRecPatientDtlList(string insid, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetClaimRecPatientDtlList?insid=" + insid;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> GetByAppId(string Id, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetByAppId/" + Id;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> GetStallByEvent(string Id, string bookingid, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetStallByEvent?id=" + Id + "&bookingid=" + bookingid;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetById(string Id, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetById/" + Id;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetByDetailId(string Id, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetByDetailId/" + Id;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetByIdName(string Id, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetByIdName?dosage=" + Id;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> GetByDtlId(string Id, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetByDtlId/" + Id;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> autoloadipdcharges(string admissionid, string pricelistid, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "autoloadipdcharges?admissionid=" + admissionid + "&pricelistid=" + pricelistid;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> GetPatNameByAdmid(string Id, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetPatNameByAdmid/" + Id;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> GetAllList(string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "GetAllList";
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> UpdateCancelInvoice(string Id, string cancelby, string cancelreason, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "updatecancelbill?invoiceid=" + Id + "&cancelledby=" + cancelby + "&cancelreason=" + cancelreason;
                    response = await client.GetAsync(aabb);
                    return response;
                }

            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ReportListCentreDeptDatewise(DateTime FromDate, DateTime ToDate, Double deptid, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?fromdate=" + fromdate1 + "&todate=" + todate1 + "&deptid=" + deptid;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ReportListCentreDeptMedDatewise(DateTime FromDate, DateTime ToDate, Double deptid, Double medid, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                string fromdate1, todate1;

                fromdate1 = FromDate.ToString("yyyy/MM/dd");
                todate1 = ToDate.ToString("yyyy/MM/dd");

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?fromdate=" + fromdate1 + "&todate=" + todate1 + "&deptid=" + deptid + "&medid=" + medid;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ReportListCentreDeptwise(Double deptid, string SearchStr, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?deptid=" + deptid + "&SearchStr=" + SearchStr;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ReportListCentreSearchwise(string SearchStr, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?SearchStr=" + SearchStr;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> ReportListCentreDaywise(long days, string ServiceApiURL, string ServiceApi, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                    client.DefaultRequestHeaders.Add("access-token", token);
                    var serializer = new JavaScriptSerializer();
                    string aabb = ServiceApiURL + ServiceApi + "?days=" + days;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<string> getErrors(string responseerrorstr)
        {
            string errorstr = "";
            try
            {
                ErrorResponseDTO e = new ErrorResponseDTO();
                e = JsonConvert.DeserializeObject<ErrorResponseDTO>(responseerrorstr);

                if (e.errors != null)
                {
                    foreach (ErrorDTO item in e.errors)
                    {
                        if (string.IsNullOrEmpty(errorstr))
                            errorstr = item.Message;
                        else
                            errorstr += "," + item.Message;
                    }
                }
                return errorstr;
            }
            catch (Exception ex)
            {
                throw;
            }
            return errorstr;
        }

        public string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }

        public async Task<HttpResponseMessage> DeleteById(string Id, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;

            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };
                HttpClient client = new HttpClient(clientHandler);

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Add("access-token", token);

                DeleteDTO delentity = new DeleteDTO
                {
                    id = Guid.Parse(Id),
                    del_ip = GetLocalIPAddress()
                };

                var serializer = new JavaScriptSerializer();
                var jsons = serializer.Serialize(delentity);
                var stringContent = new StringContent(jsons, Encoding.UTF8, "application/json");

                string aabb = ServiceApiURL + "Delete";
                response = await client.PostAsync(aabb, stringContent);
                return response;
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        public async Task<HttpResponseMessage> InsertUpdate(T model, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                var serializer = new JavaScriptSerializer();
                var jsons = serializer.Serialize(model);
                var stringContent = new StringContent(jsons, Encoding.UTF8, "application/json");

                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (var httpClient = new HttpClient(clientHandler))
                {
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Add("access-token", token);
                    Console.WriteLine(ServiceApiURL + "SaveData");
                    return await httpClient.PostAsync(ServiceApiURL + "SaveData", stringContent);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }
        
        public async Task<HttpResponseMessage> GetMultipleCombo(string combokey, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);

                    string aabb = ServiceApiURL + "Home/GetMultipleComboValue/?combokey=" + combokey;
                    response = await client.GetAsync(aabb);
                    return response;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

    }
}
