using Microsoft.Extensions.Configuration;
using Nancy.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MasterService.Infrastructure.Manager
{
    public class CommonManager<T> where T : class
    {
        /// <summary>Generic method For List Data</summary>        
        /// <param name="ServiceApiURL">App Setting Service URL</param>
        /// <remarks>List Data </remarks>		
        /// <RevisionHistory>Created By vrundali On 24-Mar-2022</RevisionHistory>   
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

        public async Task<HttpResponseMessage> GetAllItemList(string ServiceApiURL, string token)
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
                    string aabb = ServiceApiURL + "GetAllItemList";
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

        public async Task<HttpResponseMessage> ListAllbyCenter(string ServiceApiURL, string token, string type, Guid centreid)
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
                    string aabb = ServiceApiURL + "GetAllList?type=" + type + "&centreid=" + centreid;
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



        /// <summary>Generic method For Insert/Update Data</summary>
        /// <param name="model">Generic type T model</param>
        /// <param name="ServiceApiURL">App Setting Service URL</param>
        /// <remarks>Insert/Update Data </remarks>		
        /// <RevisionHistory>Created By Mansi On 22-Dec-2021</RevisionHistory>   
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
                    return await httpClient.PostAsync(ServiceApiURL + "SaveData", stringContent);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return response;
        }

        /// <summary>Generic method For Get Data By Id</summary>
        /// <param name="id">id field of Type T</param>
        /// <param name="ServiceApiURL">App Setting Service URL</param>
        /// <remarks>Get Data By Id</remarks>		
        /// <RevisionHistory>Created By Mansi On 22-Dec-2021</RevisionHistory>   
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

        
        public async Task<HttpResponseMessage> GetSlabByAmount(double testamt, string ServiceApiURL, string token)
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
                    string aabb = ServiceApiURL + "GetBySlabId?labtestamt=" + testamt;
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






        /// <summary>Generic method For List Data</summary>
        /// <param name="Jqdb">JqDbRequest</param>
        /// <param name="ServiceApiURL">App Setting Service URL</param>
        /// <remarks>List Data </remarks>		
        /// <RevisionHistory>Created By Mansi On 22-Dec-2021</RevisionHistory>   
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

        public async Task<HttpResponseMessage> GetCentreTestComboValue(Guid centreid, string combokey, string ServiceApiURL, string token)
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

                    string aabb = ServiceApiURL + "Home/GetCentreTestComboValue/?centreid=" + centreid + "&combokey=" + combokey + "";

                    //string aabb = ServiceApiURL + "CentrePathoLink/GetByCentreIdNextReportOrder/?centreid=" + centreid + "&pathologistid=" + pathologistid + "";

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

        public async Task<HttpResponseMessage> BindLabTestData(Guid centreid, string ServiceApiURL, string token)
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
                    string aabb = ServiceApiURL + "LabTestProfile/BindLabTestCentreData?centreid=" + centreid;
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
        
        public async Task<HttpResponseMessage> BindAllLabTestData(string ServiceApiURL, string token)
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
                    string aabb = ServiceApiURL + "LabTestProfile/BindLabTestData";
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

        public async Task<HttpResponseMessage> BindLabTestList( string ServiceApiURL, string token)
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
                    string aabb = ServiceApiURL + "LabTestProfile/BindLabTestCentreData";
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

        /// <summary>Generic method For Get Dashboard Data</summary>
        /// <param name="id"></param>
        /// <param name="ServiceApiURL">App Setting Service URL</param>
        /// <remarks>Get Data By Id</remarks>		
        /// <RevisionHistory>Created By Suraj On 08-March-2022</RevisionHistory>   
        public async Task<HttpResponseMessage> BindDashboardCnt(string ServiceApiURL, string token, Guid Centreid)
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
                    string aabb = ServiceApiURL + "Home/GetCnt?Centreid=" + Centreid;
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
