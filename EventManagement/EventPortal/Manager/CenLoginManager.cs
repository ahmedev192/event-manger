using Microsoft.AspNetCore.Mvc;
using Nancy.Json;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Event.Core.Entities.DTO;
using Event.Core.model;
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
using DevExtreme.AspNet.Mvc;

namespace EventPortal.Manager
{
    public class CenLoginManager
    {

        public async Task<HttpResponseMessage> ChangePassword(string userid, string newpass, string ServiceApiURL, string token)
        {
            HttpResponseMessage response = null;
            try
            {
                HttpClientHandler clientHandler = new HttpClientHandler();
                clientHandler.ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => { return true; };

                ChangePasswordModel model = new ChangePasswordModel();
                model.userid = Guid.Parse(userid);
                model.newpass = newpass;
                model.confirmpass = newpass;

                var serializer = new JavaScriptSerializer();
                var jsons = serializer.Serialize(model);
                var stringContent = new StringContent(jsons, Encoding.UTF8, "application/json");


                using (HttpClient client = new HttpClient(clientHandler))
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    client.DefaultRequestHeaders.Add("access-token", token);

                    string aabb = ServiceApiURL + "ChangePassword/?userid=" + userid + "&newpass=" + newpass;
                    response = await client.PostAsync(aabb, stringContent);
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
