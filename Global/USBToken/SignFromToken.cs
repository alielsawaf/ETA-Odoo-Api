using Net.Pkcs11Interop.Common;
using Net.Pkcs11Interop.HighLevelAPI;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Ess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Global.USBToken
{
    public class SignFromToken
    {



        private static string DllLibPath
        {
            get
            {
                if (Session.SendSetting.TokenSignatureType == TokenSignatureType.EPass2003)
                {
                    return "eps2003csp11.dll";
                }
                else if (Session.SendSetting.TokenSignatureType == TokenSignatureType.WatchData)
                {
                    return "SignatureP11.dll";
                }
                else
                {
                    return "eps2003csp11.dll";
                }
            }
        }

        //private static readonly string DllLibPath = "ep.dll";

        public static string Sign(byte[] data, string TokenPin)
        {
            Pkcs11InteropFactories factories = new Pkcs11InteropFactories();
            using (IPkcs11Library pkcs11Library = factories.Pkcs11LibraryFactory.LoadPkcs11Library(factories, DllLibPath, AppType.MultiThreaded))
            {
                ISlot slot = null;
                if (!string.IsNullOrWhiteSpace(Session.SendSetting.TokenSerialNumber))
                {
                    slot = pkcs11Library.GetSlotList(SlotsType.WithTokenPresent).FirstOrDefault(x => x.GetTokenInfo().SerialNumber == Session.SendSetting.TokenSerialNumber);

                }
                else
                {
                    slot = pkcs11Library.GetSlotList(SlotsType.WithTokenPresent).FirstOrDefault();

                }

                if (slot is null)
                {
                    return "No slots found";
                }

                //ITokenInfo tokenInfo = slot.GetTokenInfo();

                //ISlotInfo slotInfo = slot.GetSlotInfo();
                //var s = slot.GetTokenInfo().SerialNumber;
                //var ss = slot.GetTokenInfo().Label;
                //System.Windows.Forms.MessageBox.Show(s);
                //System.Windows.Forms.MessageBox.Show("my Save :" + Session.SendSetting.TokenSerialNumber);

                using (var session = slot.OpenSession(SessionType.ReadWrite))
                {

                    session.Login(CKU.CKU_USER, Encoding.UTF8.GetBytes(TokenPin));
                    //session.Login(CKU.CKU_USER, Encoding.UTF8.GetBytes("123456789"));
                    var certificateSearchAttributes = new List<IObjectAttribute>()
                    {
                        session.Factories.ObjectAttributeFactory.Create(CKA.CKA_CLASS, CKO.CKO_CERTIFICATE),
                        session.Factories.ObjectAttributeFactory.Create(CKA.CKA_TOKEN, true),
                        session.Factories.ObjectAttributeFactory.Create(CKA.CKA_CERTIFICATE_TYPE, CKC.CKC_X_509)
                    };

                    IObjectHandle certificate = session.FindAllObjects(certificateSearchAttributes).FirstOrDefault();

                    if (certificate is null)
                    {
                        return "Certificate not found";
                    }

                    X509Store store = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                    store.Open(OpenFlags.MaxAllowed);


                    X509Certificate2 cert = null;
                    var CertificatesList = store.Certificates.Cast<X509Certificate2>().Where(x => x.Issuer.ToUpper().Contains("MCDR") || x.Issuer.ToUpper().Contains("ElDELTA") || x.Issuer.ToUpper().Contains("TRUST") || x.Issuer.ToUpper().Contains("FIXED"));
                    foreach (var item in CertificatesList)
                    {
                        if (item.Subject.Contains(StaticData.Configuration.IssuerId) || item.Subject.Contains(StaticData.Configuration.IssuerName))
                        {
                            //System.Windows.Forms.MessageBox.Show(item.NotAfter +$"  {item.NotBefore}");
                            cert = item;
                            break;
                        }
                    }
                    if (cert is null)
                    {
                        foreach (var item in CertificatesList)
                        {

                            cert = item;
                            break;

                        }
                    }
                    if (cert is null)
                    {
                        return "Certificate not found";
                    }
                    store.Close();

                    ContentInfo content = new ContentInfo(new Oid("1.2.840.113549.1.7.5"), data);


                    SignedCms cms = new SignedCms(content, true);

                    SHA256 sha = SHA256.Create();
                    byte[] byteCert = sha.ComputeHash(cert.RawData);



                    EssCertIDv2 bouncyCertificate = new EssCertIDv2(new Org.BouncyCastle.Asn1.X509.AlgorithmIdentifier(new DerObjectIdentifier("1.2.840.113549.1.9.16.2.47")), byteCert); //اجرب  ؟؟

                    SigningCertificateV2 signerCertificateV2 = new SigningCertificateV2(new EssCertIDv2[] { bouncyCertificate });


                    CmsSigner signer = new CmsSigner(cert);

                    signer.DigestAlgorithm = new Oid("2.16.840.1.101.3.4.2.1");

                    signer.SignedAttributes.Add(new Pkcs9SigningTime(DateTime.UtcNow));
                    signer.SignedAttributes.Add(new AsnEncodedData(new Oid("1.2.840.113549.1.9.16.2.47"), signerCertificateV2.GetEncoded()));

                    //System.Windows.Forms.MessageBox.Show("b sign");
                    cms.ComputeSignature(signer);
                    // System.Windows.Forms.MessageBox.Show("Invoice Send !");

                    var output = cms.Encode();
                    return Convert.ToBase64String(output);

                } //ok go
            }
        }
    }
}
