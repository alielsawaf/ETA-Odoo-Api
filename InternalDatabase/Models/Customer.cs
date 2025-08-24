using System.Collections.Generic;

namespace InternalDatabase.Models
{
    public class Customer : Base
    {
        public string InternalId { get; set; }

        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public string RegistrationNumber { get; set; }
        public CustomerType  CustomerType { get; set; }

        public string Country { get; set; } = "EG"; //"EG";
        public string Governate { get; set; } = "";  //Cairo";
        public string RegionCity { get; set; } = "";//Dokki";
        public string Street { get; set; } = "";
        public string BuildingNumber { get; set; } = ".";

        public List<Order> Orders { get; set; }

    }


}
