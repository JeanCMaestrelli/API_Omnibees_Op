using System;
using System.Collections.Generic;
using System.Text;

namespace APIOminibees.DTO
{
    public class LeadDTO
    {
        public string id { get; set; }
        public long? accountID { get; set; }
        public long? ownerID { get; set; }
        public long? campaignID { get; set; }
        //public string leadStatus { get; set; }
        public int? leadScore { get; set; }
        public int? leadScoreWeighted { get; set; }
        public string persona { get; set; }
        public int? active { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string emailAddress { get; set; }
        public string companyName { get; set; }
        public string title { get; set; }
        public string street { get; set; }
        public string city { get; set; }
        public string country { get; set; }
        public string state { get; set; }
        //public string zipCode { get; set; }
        public string phoneNumber { get; set; }
        public string nacionalidade__lead__6335df86d9fe1 { get; set; }
        public string naturalidade__lead__6335e016d2c94 { get; set; }
        public string origem_da_reserva_lead_632cbdd551904 { get; set; }
        public string n_mero_da_reservalead_6320cd2d0459f { get; set; }
        public string data_de_nascimento_lead_63160637b0584 { get; set; }
        public string sexo_lead_631605f805eb1 { get; set; }  
        //public int idPessoa { get; set; }

    }
}
