
using Microsoft.Extensions.Configuration;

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
    public class MasterServiceManager
    {

        /// <summary>Generic method For Insert/Update Data</summary>
        /// <param name="model">Generic type T model</param>
        /// <param name="ServiceApiURL">App Setting Service URL</param>
        /// <remarks>Insert/Update Data </remarks>		
        /// <RevisionHistory>Created By vrundali On 02-03-2022</RevisionHistory>   
        public async Task<HttpResponseMessage> GetByCentreIdReportOrder(Guid centreid, int reportoder, string ServiceApiURL)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    //client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "CentrePathoLink/GetByCentreIdReportOrder/?centreid=" + centreid + "&reportoder=" + reportoder + "";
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

        public async Task<HttpResponseMessage> GetByCentreIdNextReportOrder(Guid centreid,Guid pathologistid, string ServiceApiURL)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    //client.DefaultRequestHeaders.Add("access-token", token);
                    string aabb = ServiceApiURL + "CentrePathoLink/GetByCentreIdNextReportOrder/?centreid=" + centreid + "&pathologistid=" + pathologistid + "";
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

        public async Task<HttpResponseMessage> SendOTPSMS(string ServiceApiURL, string token, string smsfor, long mobileno, long otpno, string smstype, Guid centreid)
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
                    string aabb = ServiceApiURL + "SMSSend/sendotpsms?smsfor=" + smsfor + "&mobileno=" + mobileno + "&otpno=" + otpno + "&smstype=" + smstype + "&centreid=" + centreid;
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
