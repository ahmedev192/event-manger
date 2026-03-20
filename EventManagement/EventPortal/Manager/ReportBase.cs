using System;
using Microsoft.Extensions.Configuration;

namespace EventPortal.Manager
{
    public class ReportBase
    {
        private readonly IConfiguration _configuration;

        public ReportBase(IConfiguration configuration)
        {
            _configuration = configuration;
        }


    }
}
