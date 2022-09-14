using APIOminibees.Context;
using APIOminibees.DTO;
using Dapper;
using Microsoft.Extensions.Logging;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Linq;

namespace APIOminibees.Repository
{
    public class IntPessoaRepository : IIntPessoaRepository
    {
        private readonly ILogger<ProcIntOmniebeesRepository> _logger;
        private readonly DapperContext _context;

        public IntPessoaRepository(ILogger<ProcIntOmniebeesRepository> logger, DapperContext context)
        {
            _logger = logger;
            _context = context;
        }

        public ResponseDtoWithData<PessoaDTO> GetAll()
        {
            _logger.LogInformation("Pesquisando informações de pessoa");

            var query = @"SELECT * FROM INT_PESSOA t
                        WHERE EMAIL IS NOT NULL";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();

                    var result = connection.Query<PessoaDTO>(query);

                    connection.Close();

                    _logger.LogInformation(String.Concat("Pessoas para inserir/atualizar/remover: ", result.Count()));

                    return new ResponseDtoWithData<PessoaDTO>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro pesquisa pessoas. Message:", ex.Message, ex.StackTrace));
                return new ResponseDtoWithData<PessoaDTO>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
