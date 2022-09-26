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

        public ResponseDtoWithData<PessoaDTO> GetAll(DateTime ultimaExecucao)
        {
            _logger.LogInformation("Pesquisando informações de pessoa");

            var query = @"SELECT * FROM INT_PESSOA t
                        WHERE EMAIL IS NOT NULL
                        AND (DATACRIACAO > :DATAULTIMAEXECUCAO OR DATAATUALIZACAO > :DATAULTIMAEXECUCAO)
                        AND (PROCESSADO != 'S' OR (PROCESSADO == 'S' AND ACAO IN ('D', 'U')))";

            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    cmd.Parameters.Add("DATAULTIMAEXECUCAO", ultimaExecucao);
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

        public ResponseDTO UpdateLead(int idPessoa)
        {
            _logger.LogInformation("Update lead idPessoa {idPessoa}", idPessoa);

            var query = @"UPDATE INT_PESSOA SET PROCESSADO = 'S', DATAPROCESSAMENTO = SYSDATE
                        WHERE IDPESSOA = " + idPessoa;
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    return new ResponseDTO
                    {
                        IsOk = true
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro update lead int_pessoa. Message:", ex.Message, ex.StackTrace));
                return new ResponseDTO
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDTO UpdateParam()
        {
            _logger.LogInformation("Update INT_PARAM {0}", DateTime.Now);

            var query = @"insert into INT_PARAM(DATAEXECUCAO) values (SYSDATE)";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    return new ResponseDTO
                    {
                        IsOk = true
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro update lead INT_PARAM. Message:", ex.Message, ex.StackTrace));
                return new ResponseDTO
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDtoWithData<DateTime> GetMaxParam()
        {
            var query = @"SELECT MAX(DATAEXECUCAO) AS ULTIMA_EXECUCAO FROM INT_PARAM";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    var result = connection.Query<DateTime>(query);
                    connection.Close();

                    return new ResponseDtoWithData<DateTime>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro ultima execucao INT_PARAM. Message:", ex.Message, ex.StackTrace));
                return new ResponseDtoWithData<DateTime>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDTO UpdateIdApiLead(int idPessoa, long idLead)
        {
            _logger.LogInformation("Update lead idPessoa {idPessoa} com o IdApi {idLead}", idPessoa, idLead);

            var query = @"UPDATE INT_PESSOA SET IDAPI = " + idLead + " WHERE IDPESSOA = " + idPessoa;

            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    return new ResponseDTO
                    {
                        IsOk = true
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro update IDAPI int_pessoa. Message:", ex.Message, ex.StackTrace));
                return new ResponseDTO
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
