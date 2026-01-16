namespace FinanceScoutClan.Models.Models
{
    public class Projet: BaseModel
    {
        public string Nom { get; set; }
        public string Etat { get; set; }
        public float MontantPersonne { get; set; }
    }
}
