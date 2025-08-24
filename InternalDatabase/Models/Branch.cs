namespace InternalDatabase.Models
{
    public class  Branch : Base
    {

        public string Name { get; set; }
        public string TaxNumber { get; set; }
        public string RegistrationNumber { get; set; } // رقم السجل الضريبي

        public string Address { get; set; }
        //public string Country { get; set; } = "EG";
        public string BranchID { get; set; } = "0";
        public string Governate { get; set; } = "القاهرة";
        public string RegionCity { get; set; } = "";
        public string Street { get; set; } = "";
        public string BuildingNumber { get; set; } = "0";
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Phone3 { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string IBANNumber { get; set; }
        public string BankAddress { get; set; }
        public bool Active { get; set; }
        public byte[] Logo { get; set; }
    }
}
