using QSoft.CxPerium.Core.Configuration;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class OfferDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            this.Messages.SendMessage("Örnek Süreçler ile ilgili videolara aşağıdaki linklerden ulaşabilir siniz\n" +
                    "*ChatBot Örnekleri*\n" +
                    "Çok Yaşar Coozy : https://bit.ly/3ykDlIW\n" +
                    "Masraf Süreci: https://bit.ly/3A6Kn4J\n" +
                    "YK Holding: https://bit.ly/3YwAK9H\n" +
                    "*RPA + ChatBot Örnekleri*\n" +
                    "Kiğılı İç Müşteri : https://bit.ly/4dqOIhA\n" +
                    "Petrol Ofisi SAP Şifre Yenileneme: https://bit.ly/3LMmSjL\n" +
                    "*RPA Örnekleri*\n" +
                    "Flokser SAP: https://bit.ly/4d5KprW\n" +
                    "Volt Motor Fatura: https://bit.ly/3Sv2KX7");

            this.Messages.SendMessage("Lütfen bekleyiniz. Ürünler ile ilgili teklif dökümanlarını iletiyorum. ");
            this.Messages.SendDocumentMessageByUrl(new Uri(BotConfiguration.Instance.BotUrl + "/cx-media/zozi_rpa_offer.pdf"), "Zozi RPA", "Zozi RPA Offer.pdf");
            this.Messages.SendDocumentMessageByUrl(new Uri(BotConfiguration.Instance.BotUrl + "/cx-media/cxperium_offer.pdf"), "CXPerium", "CXPerium Offer.pdf");
        }
    }
}
