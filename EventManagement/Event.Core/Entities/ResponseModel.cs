using System.Collections;

namespace Event.Core.Entities.DTO
{
    public class RateResponseModel
    {
        public bool status { get; set; }
        public string msg { get; set; }
        public double chargerate { get; set; }
    }

    public class RespModel
    {
        public object data { get; set; }
    }
    public class ResponseModel
    {
        public bool status { get; set; }
        public string msg { get; set; }
        public object details { get; set; }
    }
    public class ResponseDetailModel
    {
        public ArrayList detailArr { get; set; }

    }

    public class CenResponseModel
    {
        public bool status { get; set; }
        public string msg { get; set; }
        public object details { get; set; }
    }


    public class MISReportList
    {
        public int status { get; set; }
        public string statusmsg { get; set; }
        public string msg { get; set; }
        public object Data { get; set; }
    }

    public class errormsg
    {
        public string errmsg { get; set; }
    }
}
