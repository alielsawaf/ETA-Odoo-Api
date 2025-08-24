using License.Core.Helper;

public class StaticData
{

    public static CustomerConfiguration Configuration { get; set; }
    public static string TokenUrl { get; set; }

    public static string Token { get; set; }
    public static string TokenPos { get; set; }
    private static string PreProduct { get; set; } = "https://api.preprod.invoicing.eta.gov.eg";//https://id.preprod.eta.gov.eg
    private static string Production { get; set; } = "https://api.invoicing.eta.gov.eg";

    public static string Host { get; set; }
    public static EnvironmentPortal EnvironmentPortal
    {
        get => EnvironmentPortal.PerProduction;
        set
        {
            switch (value)
            {
                case EnvironmentPortal.PerProduction:
                    Host = PreProduct;
                    TokenUrl = "https://id.preprod.eta.gov.eg/connect/token";
                    break;
                case EnvironmentPortal.Production:
                    Host = Production;
                    TokenUrl = "https://id.eta.gov.eg/connect/token"; 
                    //Configuration.DocumentTypeVersion = "1.0";
                    break;
                default:
                    break;
            }
        }
    }
}

