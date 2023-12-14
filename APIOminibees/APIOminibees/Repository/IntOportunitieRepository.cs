using APIOminibees.Context;
using APIOminibees.DTO;
using Dapper;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Intrinsics.X86;

namespace APIOminibees.Repository
{
    public class IntOportunitiesRepository : IIntOportunitiesRepository
    {
        private readonly ILogger<IntOportunitiesRepository> _logger;
        private readonly DapperContext _context;

        public IntOportunitiesRepository(ILogger<IntOportunitiesRepository> logger, DapperContext context)
        {
            _logger = logger;
            _context = context;
        }

        public ResponseDtoWithData<CMOportinidadesDTO> GetCmOportunidades()
        {
            _logger.LogInformation("Pesquisando Oportunidades a serem integradas");

            var query = @"select int_oportunidades.*,
                        tipouh.descricao as descricao_quarto, 
                        substr(hotel.NOMEEMPRESA,instr(hotel.NOMEEMPRESA,'.')+1) as DESTINO, 
                        origemreserva.idorigem||'-'|| origemreserva.descricao as origem 
                        from int_oportunidades
                        left join tipouh on tipouh.idhotel = int_oportunidades.idhotel and tipouh.idtipouh = int_oportunidades.quartointeresse
                        left join (
                        SELECT EMP.IDPESSOA AS IDHOTEL,
                        EMP.TIPOEMPRESA,
                        EMP.NOMEEMPRESA,
                        PESSOA.NUMDOCUMENTO,
                        AC.VALORCHAR        AS CODIGO,
                        AR.VALORCHAR        AS REGIAO,
                        AG.VALORCHAR        AS GESTAO,
                        AE.VALORCHAR        AS EMPRESA,
                        AF.VALORCHAR        AS DATA
                        FROM EMPRESAPROP EMP
                        LEFT JOIN PESSOA ON PESSOA.IDPESSOA = EMP.IDPESSOA
                        LEFT JOIN PESSOAXATRIBUTO AC ON AC.IDPESSOA = EMP.IDPESSOA
                        AND AC.IDATRIBUTOPESSOA = 12 -- CODIGO
                        LEFT JOIN PESSOAXATRIBUTO AR
                        ON AR.IDPESSOA = EMP.IDPESSOA
                        AND AR.IDATRIBUTOPESSOA = 13 -- REGIAO
                        LEFT JOIN PESSOAXATRIBUTO AG
                        ON AG.IDPESSOA = EMP.IDPESSOA
                        AND AG.IDATRIBUTOPESSOA = 14 -- GESTAO
                        LEFT JOIN PESSOAXATRIBUTO AB
                        ON AB.IDPESSOA = EMP.IDPESSOA
                        AND AB.IDATRIBUTOPESSOA = 15 -- BANDEIRA
                        LEFT JOIN PESSOAXATRIBUTO AE
                        ON AE.IDPESSOA = EMP.IDPESSOA
                        AND AE.IDATRIBUTOPESSOA = 17 -- EMPRESA
                        LEFT JOIN PESSOAXATRIBUTO AF
                        ON AF.IDPESSOA = EMP.IDPESSOA
                        AND AF.IDATRIBUTOPESSOA = 25 -- FECHAMENTO
                        --LEFT JOIN ATRIBUTOPESSOA AP ON AP.IDATRIBUTOPESSOA = A.IDATRIBUTOPESSOA
                        ) HOTEL on HOTEL.IDHOTEL = int_oportunidades.idhotel 
                        left join origemreserva on origemreserva.idorigem = int_oportunidades.origemreserva
                        WHERE (operacao = 'D') or ((statusenvio != '1' or statusenvio is null or statusenvio != '') 
                        and (dataintegracao >= '"+DateTime.Now.ToString("dd-MM-yyyy")+"') and not datareserva is null)";

            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    var result = connection.Query<CMOportinidadesDTO>(query);
                    connection.Close();

                    _logger.LogInformation(String.Concat("Oportunidades para inserir/atualizar/remover: ", result.Count()));

                    return new ResponseDtoWithData<CMOportinidadesDTO>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro pesquisa oportunidades. Message:", ex.Message, ex.StackTrace));
                return new ResponseDtoWithData<CMOportinidadesDTO>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public ResponseDTO UpdateIdApiLeadToNull(string IDAPI)
        {
            _logger.LogInformation("IDAPI {IDAPI} alterado para null para ser reprocessado", IDAPI);

            var query = @"UPDATE INT_PESSOA SET IDAPI = NULL WHERE IDAPI = " + IDAPI;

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

        public string getEmailReserva(string idreserva) 
        {
            _logger.LogInformation("Buscando email do Lead pelo numero da reserva {idreserva}", idreserva);

            var query = " select movimentohospedes.idreservasfront, int_pessoa.email,int_pessoa.idapi from movimentohospedes " +
                "inner join int_pessoa on int_pessoa.idpessoa = movimentohospedes.idhospede " +
                "where movimentohospedes.principal = 'S' " +
                "and movimentohospedes.idreservasfront = "+ idreserva;

            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    foreach (DataRow row in dt.Rows)
                    {
                        var aux = row["email"].ToString();
                        _logger.LogInformation("Email do Lead {aux}", aux);
                        return row["email"].ToString() + " - RES" + idreserva;
                    }
                    connection.Close();
                }
              
            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro em getEmailReserva. Message:", ex.Message, ex.StackTrace));
            }
            _logger.LogInformation("Email não encontrado");
            return "RES" + idreserva;
        }

        public string getIdPessoa(string idreserva)
        {
            _logger.LogInformation("Buscando idApi do Lead no CM pelo numero da reserva: {idreserva}", idreserva);

            var query = " select movimentohospedes.idreservasfront, int_pessoa.email,int_pessoa.idapi from movimentohospedes " +
                "inner join int_pessoa on int_pessoa.idpessoa = movimentohospedes.idhospede " +
                "where movimentohospedes.principal = 'S' and  int_pessoa.idapi is not null  " +
                " and movimentohospedes.idreservasfront = " + idreserva;

            try
            {
                using (var connection = _context.CreateConnection())
                {
                    OracleCommand cmd = new OracleCommand(query, connection);
                    connection.Open();
                    cmd.CommandText = query;
                    OracleDataReader dr = cmd.ExecuteReader();
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    foreach (DataRow row in dt.Rows)
                    {
                        var aux = row["idapi"].ToString();
                        _logger.LogInformation("Encontrado ID API do Lead {aux}", aux);
                        return row["idapi"].ToString();
                    }
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(string.Concat("Erro em getIdPessoa. Message:", ex.Message, ex.StackTrace));
            }
            _logger.LogInformation("Não encontrado idApi do Lead no CM", idreserva);
            return "0";
        }

        public ResponseDTO UpdateOportunitie(string id, string idOPT,string operacao)
        {
            _logger.LogInformation("Atualizando CM Oportunidade id {id} com o Id_Api {idOPT}", id, idOPT);

            var query = "UPDATE int_oportunidades SET " +
                        "datatualizadao = SYSDATE, " +
                        "dataenvio = SYSDATE, " +
                        "statusenvio = '0', " +
                        "OPERACAO = '"+ operacao + "', " +
                        "ID_API = " + idOPT +
                        " WHERE ID = " + id;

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
                _logger.LogError(string.Concat("Erro update ID_API int_oportunidades. Message:", ex.Message, ex.StackTrace));
                return new ResponseDTO
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
        }

        public HoteisDTO deparaHotelId(string nomehotel)
        {
            string PathLog = "C:/Logs_CM-API/";
            string ArquivoLog = "hoteis_ids.json";
            string caminho = PathLog + ArquivoLog;
            string data = "";
            HoteisDTO _HoteisDTO = new HoteisDTO();

            try
            {
                if (File.Exists(caminho))
                {
                    data = File.ReadAllText(caminho);
                    var dtoidshoteis = JsonConvert.DeserializeObject<List<HoteisDTO>>(data);

                    var hotel = dtoidshoteis.Where(x => x.hotel.ToString().ToLower()
                    .Replace("á", "a")
                    .Replace("ã", "a")
                    .Replace("é", "e")
                    .Replace("í", "i")
                    .Replace("ó", "o")
                    .Replace("ô", "o")
                    .Replace("ú", "u")
                    .Replace("ç", "c")
                    .Equals(nomehotel.ToLower()
                    .Replace("á", "a")
                    .Replace("ã", "a")
                    .Replace("é", "e")
                    .Replace("í", "i")
                    .Replace("ó", "o")
                    .Replace("ô", "o")
                    .Replace("ú", "u")
                    .Replace("ç", "c")));

                    if (hotel != null && hotel.Count() > 0)
                    {
                        _HoteisDTO = hotel.FirstOrDefault();
                        return _HoteisDTO;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Erro ao aefetuar a leitura do json de ids dos hoteis. ErrorMesage: {0}", ex.Message);
            }

            return _HoteisDTO;
        }
    }
}
