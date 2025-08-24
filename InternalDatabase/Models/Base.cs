using System.ComponentModel.DataAnnotations.Schema;

namespace InternalDatabase.Models
{
    public class Base
    {
        public int Id { get; set; }

        public RowStatus RowStatus { get; set; }
        public string RegistrationTaxFlag { get; set; } 
        public int? UserId { get; set; }

    }
    

}
