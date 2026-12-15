using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Core.Configuration;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class Zozi360Dialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            SendMenu();
        }

        private void SendMenu()
        {
            List<Button> buttons = new()
            {
                MenuManager.Zozi360Presentation,
                MenuManager.MeetingRequest
            };

            Conversation.PutData("Meeting", "Zozi360");

            this.Messages.SendButtonMessage("Zozi 360 Dijital Çalışan tasarlamak için uçtan uca yönetilebilir teknolojiler sağlayan *4* Modülden oluşmaktadır. Bunlar ;\n\n" +
                "*Zozi RPA*: _Yapısal olmayan süreçleriniz için LowCode RPA süreci tasarlama platformu._\n https://cxperium.com/zozi-rpa\n" +
                "*Zozi Automate*: _Robotlarınızı orkestra edin,Uygulamarınızı bağlayın ve iş akışlarınızı otomatikleştirin._\n https://cxperium.com/zozi-automate\n" +
                "*Zozi Assistant*: _Whatsapp , MS Teams , Web Chatbot kanallarından yapay zeka destekli sohbet robotlarımızla tanışın._\n https://cxperium.com/zozi-assistant\n" +
                "*Zozi Live*: _Dijital çalışanların yeterli kalmadığı yerde insan'ı devreye sokarak mükemmel bir müşteri deneyimi sağlayın._ \n https://cxperium.com/zozi-live",
                new Uri($"{BotConfiguration.Instance.BotUrl}/cx-media/zozi360.png"), "", buttons);
        }
    }
}
