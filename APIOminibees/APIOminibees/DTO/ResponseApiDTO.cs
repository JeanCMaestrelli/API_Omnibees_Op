using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.DTO
{
    public class ResponseApiDTO
    {
        public Lead result { get; set; }
        public IList<Error> error { get; set; }
        public int id { get; set; }
        public string callCount { get; set; }
        public string queryLimit { get; set; }
    }

    public class Error
    {
        public string message { get; set; }
        public int code { get; set; }
    }

    public class Lead
    {
        public IList<LeadDTO> lead { get; set; }
    }
}
