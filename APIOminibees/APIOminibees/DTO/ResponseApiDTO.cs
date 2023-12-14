using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.DTO
{
    public class ResponseApiDTO
    {
        public Oportunity result { get; set; }
        public IList<Error> error { get; set; }
        public int id { get; set; }
        public string callCount { get; set; }
        public string queryLimit { get; set; }
    }
    public class ResponseApiLeadDTO
    {
        public Lead result { get; set; }
        public IList<Error> error { get; set; }
        public int id { get; set; }
        public string callCount { get; set; }
        public string queryLimit { get; set; }
    }
    public class Lead
    {
        public IList<LeadDTO> lead { get; set; }
        public IList<Creates> creates { get; set; }
        public IList<Deletes> deletes { get; set; }
        public IList<Updates> updates { get; set; }
    }

    public class Error
    {
        public string message { get; set; }
        public int code { get; set; }
    }

    public class Creates
    {
        public bool success { get; set; }
        //public List<Error> error { get; set; }
        public Int64 id { get; set; }
    }
    public class Deletes
    {
        public bool success { get; set; }
    }

    public class Updates
    {
        public bool success { get; set; }
    }

    public class Oportunity
    {
        public IList<OportunitiesDTO> Oportunities { get; set; }
        public IList<Creates> creates { get; set; }
        public IList<Deletes> deletes { get; set; }
        public IList<Updates> updates { get; set; }
    }
}
