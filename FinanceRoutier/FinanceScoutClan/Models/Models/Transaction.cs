using FinanceScoutClan.Models.Enum;

namespace FinanceScoutClan.Models.Models
{
    public class Transaction : BaseModel
    {

        public Type_Transaction type;
        public double montant;
        public CategorieFinance categorie;
        public DateOnly dateTransaction;
        public Clan clan;


    }
}
