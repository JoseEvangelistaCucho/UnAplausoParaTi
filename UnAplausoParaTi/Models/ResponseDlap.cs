namespace UnAplausoParaTi.Models
{
    public class ResponseDlap
    {
        public bool ladp_success { get; set; }
        public bool homologador_success { get; set; }
        public string perfil { get; set; }
        public string nombre { get; set; }
    }
    public class UserInfo
    {
        public string usr { get; set; }
        public string pwd { get; set; }
        public string emp { get; set; }
        public string app { get; set; }
    }
}
