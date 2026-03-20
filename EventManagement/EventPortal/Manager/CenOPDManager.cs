using Nancy.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Threading.Tasks;
using System;

namespace EventPortal.Manager
{
    public class CenOPDManager
    {
        public async Task<HttpResponseMessage> GetAllPendRecList(string ServiceApiURL, string token)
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
                    string aabb = ServiceApiURL + "receiptentry/" + "GetAllPendRecList";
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
