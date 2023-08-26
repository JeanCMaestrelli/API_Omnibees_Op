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

        public ResponseDtoWithData<PessoaDTO> GetAll(int idHotel)
        {
            _logger.LogInformation("Pesquisando informações de pessoa do idHotel {0}", idHotel);

            var query = @"SELECT * FROM INT_PESSOA t " +
                        "WHERE (EMAIL IS NOT NULL) " +
                        "AND (DATACRIACAO > (SELECT MAX(DATAEXECUCAO) AS ULTIMA_EXECUCAO FROM INT_PARAM WHERE IDHOTEL = " + idHotel + " ) OR DATAATUALIZACAO > (SELECT MAX(DATAEXECUCAO) AS ULTIMA_EXECUCAO FROM INT_PARAM WHERE IDHOTEL = " + idHotel + ")) " +
                        "AND (PROCESSADO != 'S' OR (PROCESSADO = 'S' AND ACAO IN ('D', 'U'))) " +
                        "AND EMAILVALIDO = 'S' " +
                        "AND IDHOTEL = " + idHotel;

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

        public ResponseDTO UpdateParam(int idHotel)
        {
            var query = @"insert into INT_PARAM(DATAEXECUCAO, IDHOTEL) values (SYSDATE, " + idHotel + ")";
            _logger.LogInformation(query);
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

        public ResponseDtoWithData<IntParamDTO> GetMaxParam()
        {
            var query = @"SELECT MAX(DATAEXECUCAO) AS ULTIMA_EXECUCAO, IDHOTEL FROM INT_PARAM GROUP BY IDHOTEL";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    var result = connection.Query<IntParamDTO>(query);
                    connection.Close();

                    return new ResponseDtoWithData<IntParamDTO>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro ultima execucao INT_PARAM. Message:", ex.Message, ex.StackTrace));
                return new ResponseDtoWithData<IntParamDTO>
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

        public ResponseDTO UpdateIdApiLeadToNull(int idPessoa)
        {
            _logger.LogInformation("Update lead idPessoa {idPessoa} alterou IdApi para null para ser reprocessado", idPessoa);

            var query = @"UPDATE INT_PESSOA SET IDAPI = NULL WHERE IDPESSOA = " + idPessoa;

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
                _logger.LogError(string.Concat("Erro update IDAPI int_pessoa para null. Message:", ex.Message, ex.StackTrace));
                return new ResponseDTO
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }
    }
}
