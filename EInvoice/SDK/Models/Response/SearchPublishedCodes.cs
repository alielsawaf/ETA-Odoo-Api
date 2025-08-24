using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EInvoice.SDK.Model.Response
{
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    //public class Attribute
    //{
    //    public int codeAttributeID { get; set; }
    //    public int codeID { get; set; }
    //    public string codeAttributeKey { get; set; }
    //    public string codeAttributeValue { get; set; }
    //}

    public class CodeCategorization
    {
        public Level1 level1 { get; set; }
        public Level2 level2 { get; set; }
        public Level3 level3 { get; set; }
        public Level4 level4 { get; set; }
    }

    public class Level1
    {
        public int id { get; set; }
        public string lookupValue { get; set; }
        public string name { get; set; }
        public string nameAr { get; set; }
    }

    public class Level2
    {
        public int id { get; set; }
        public string lookupValue { get; set; }
        public string name { get; set; }
        public string nameAr { get; set; }
    }

    public class Level3
    {
        public int id { get; set; }
        public string lookupValue { get; set; }
        public string name { get; set; }
        public string nameAr { get; set; }
    }

    public class Level4
    {
        public int id { get; set; }
        public string lookupValue { get; set; }
        public string name { get; set; }
        public string nameAr { get; set; }
    }

    public class Metadata
    {
        public int totalPages { get; set; }
        public int totalCount { get; set; }
        public string continuationToken { get; set; }

    }

    public class Result
    {


        public string codeID { get; set; }
        public string itemCode { get; set; }
        public string codeTypeName { get; set; }
        public string parentCodeLookupValue { get; set; }

        public string codeLookupValue { get; set; }
        public string codeNameSecondaryLang { get; set; }
        public string codeNamePrimaryLang { get; set; }
        public string codeDescriptionPrimaryLang { get; set; }
        public string codeDescriptionSecondaryLang { get; set; }

        public DateTime activeFrom { get; set; }
        public object activeTo { get; set; }
        //public int parentCodeID { get; set; }
        //public int codeTypeID { get; set; }
        //public int codeTypeLevelID { get; set; }
        //public string codeTypeLevelNamePrimaryLang { get; set; }
        //public string codeTypeLevelNameSecondaryLang { get; set; }
        //public string parentCodeNamePrimaryLang { get; set; }
        //public string parentCodeNameSecondaryLang { get; set; }
        public string parentLevelName { get; set; }
        public string codeTypeNamePrimaryLang { get; set; }
        //public string codeTypeNameSecondaryLang { get; set; }
        public bool active { get; set; }
        public string status { get; set; }
        //public object linkedCode { get; set; }
        //public CodeCategorization codeCategorization { get; set; }
        //public List<Attribute> attributes { get; set; }
        //public object ownerTaxpayer { get; set; }
        //public object requesterTaxpayer { get; set; }

        public FreezeStatus freezeStatus { get; set; }
        public string documentStatusReason { get; set; }
    }
    public class FreezeStatus
    {
        public bool frozen { get; set; }
        public object type { get; set; }
        public object actionDate { get; set; }
        public object auCode { get; set; }
        public object auName { get; set; }
    }

    public class SearchPublishedCodes
    {
        public List<Result> result { get; set; }
        public Metadata metadata { get; set; }
    }


}
