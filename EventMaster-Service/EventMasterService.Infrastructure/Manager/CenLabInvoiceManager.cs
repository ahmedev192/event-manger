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
    public class CenLabInvoiceManager
    {
        public async Task<HttpResponseMessage> GetLabTestById(string labtestid, string ServiceApiURL, string token)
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

                    string aabb = ServiceApiURL + "LabTestProfile/GetLabTestById?labtestid=" + labtestid;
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
