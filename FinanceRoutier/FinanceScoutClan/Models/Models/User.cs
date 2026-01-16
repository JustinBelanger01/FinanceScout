using FinanceScoutClan.Models.Enum;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace FinanceScoutClan.Models.Models
{
    public class User : BaseModel
    {
        public string prenom { get; set; }
        public string nom { get; set; }
        public  string email { get; set; }
        public string motDePasse { get; set; }
        public ICollection<RolesUser> role { get; set; }
        public bool isActive { get; set; }
        public bool softDelete { get; set; }
        public Clan clan { get; set; }
        public float solde { get; set; }

    }
}
