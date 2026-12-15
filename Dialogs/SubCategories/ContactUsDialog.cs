using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Core;
using QSoft.CxPerium.Dialogs.WhatsApp;
using QSoft.CxPerium.Models;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class ContactUsDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            string location = Activity.Value != null ? Activity.Value.ToLower() : string.Empty;
            switch (location)
            {
                case var _ when location.Contains("merkez"):
                    {
                        SendLocation(41.0628411, 28.9711206, "Cxperium Merkez Ofis", "Kaptanpaşa Mahallesi, Halit Ziya Türkkan Sk. Famas Plaza A Blok,Kat 1,Ofis No:3, 34520 Şişli/İstanbul");
                        break;
                    }
                case var _ when location.Contains("arge"):
                    {
                        SendLocation(40.7927048, 29.5102723, "Bilişim Vadisi", "Bilişim Vadisi No: 143/8 1.1.C1 Blok Zemin Kat Kapı No: Z01 Gebze/Kocaeli");
                        break;
                    }
                default:
                    {
                        List<Button> buttons = new()
                        {
                            new Button() { Reply = new() { Id = "ContactUs_Merkez", Title = "📍Merkez Adres" } },
                            new Button() { Reply = new() { Id = "ContactUs_Arge", Title = "📍 Arge Ofis Adres" } },
                            MenuManager.MeetingRequest
                        };

                        this.Messages.SendButtonMessage("Bize aşağıdaki iletişim noktarından ulaşabilirsiniz.\n\n*☎️ " +
                            "Tel*: 90 212 982 0256" +
                            "\n\n*📧 E-Mail*: info@cxperium.com\n\n*🌐 Web sitesi*:https://www.cxperium.com/\n\n*" +
                            "LinkedIn*:https://www.linkedin.com/company/cxperium/\n",
                            "İletişim Bilgilerimiz", "Adres konumu için aşağıdan bir seçim yapabilirsiniz", buttons);
                        break;
                    }
            }
        }

        private void SendLocation(double latitude, double longitude, string name, string address)
        {
            if (ChannelContext.Supports(c => c.Location))
            {
                this.Messages.SendLocationMessage(latitude, longitude, name, address);
                return;
            }

            string mapUrl = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"https://maps.google.com/?q={latitude},{longitude}");
            this.Messages.SendMessage($"📍 *{name}*\n{address}\n\n{mapUrl}");
        }
    }
}
