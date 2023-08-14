using APIOminibees.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.Repository
{
    public interface IProcIntOmniebeesRepository
    {
        public ResponseDTO ExecProc(IntParamDTO intParamDTO);
    }
}
