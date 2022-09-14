using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.DTO
{
    public class ResponseDTO
    {
        public bool IsOk { get; set; }
        public string Error { get; set; }
    }

    public class ResponseDtoWithData<T>
    {
        public bool IsOk { get; set; }
        public string Error { get; set; }
        public List<T> Data { get; set; }
    }
}
