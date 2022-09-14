using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.Repository
{
    public class ProcIntOmniebeesRepository : IProcIntOmniebeesRepository
    {
        private readonly ILogger<ProcIntOmniebeesRepository> _logger;

        public ProcIntOmniebeesRepository(ILogger<ProcIntOmniebeesRepository> logger)
        {
            _logger = logger;
        }

        public void ExecProc()
        {
            _logger.LogInformation("Executando Procedure novo");
        }
    }
}
