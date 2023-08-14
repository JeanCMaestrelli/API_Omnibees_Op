using APIOminibees.Context;
using APIOminibees.DTO;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.Repository
{
    public class ProcIntOmniebeesRepository : IProcIntOmniebeesRepository
    {
        private readonly ILogger<ProcIntOmniebeesRepository> _logger;
        private readonly DapperContext _context;

        public ProcIntOmniebeesRepository(ILogger<ProcIntOmniebeesRepository> logger, DapperContext context)
        {
            _logger = logger;
            _context = context;
        }

        public ResponseDTO ExecProc(IntParamDTO intParamDTO)
        {
            _logger.LogInformation("Executando Procedure");
            var query = @"INT_OMINIEBEES";

            try
            {
                using (OracleConnection connection = _context.CreateConnection())
                using (OracleCommand command = new OracleCommand(query, connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add("DATAINICIAL", OracleDbType.Date).Value = "01/01/2022";
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    command.Connection.Close();
                }

                _logger.LogInformation("Fim execução procedure");

                return new ResponseDTO()
                {
                    IsOk = true
                };
            }
            catch (Exception e)
            {
                _logger.LogError(string.Concat("Erro execução procedure. Message:", e.Message, e.StackTrace));
                return new ResponseDTO()
                {
                    IsOk = false,
                    Error = string.Concat(e.Message, e.StackTrace)
                };
            }
        }
    }
}
