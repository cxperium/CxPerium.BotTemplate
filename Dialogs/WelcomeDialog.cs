using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Core;
using QSoft.CxPerium.Core.Configuration;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs
{
    public class MainDialog : WelcomeDialog
    {
        public override void RunDialog()
        {
            List<Row> rows = new()
            {
                MenuManager.AskAi.ToRow(),
                MenuManager.About.ToRow(),
                MenuManager.Products.ToRow(),
                MenuManager.References.ToRow(),
                MenuManager.BusinessPartner.ToRow(),
                MenuManager.DemoRequest.ToRow()
            };

            List<Row> others = new()
            {
                MenuManager.TransferToRepresentative.ToRow(),
                MenuManager.ContactUs.ToRow(),
                MenuManager.ForgetMe.ToRow(),
            };

            List<Section> sections = new()
            {
                new () { Rows = rows, Title = "Çalışmalarımız" },
                new () { Rows = others, Title = "Diğer" },
            };

            if (ChannelContext.Supports(c => c.Stickers))
            {
                this.Messages.SendSticker(BotConfiguration.Instance.BotUrl + "/cx-media/cxperium_logo.webp");
                Thread.Sleep(1);
            }
            this.Messages.SendListMessage("Merhaba 👋 Cxperium Dijital Asistanı'na Hoş Geldiniz. Size nasıl yardımcı olabilirim?", "🚀 Cxperium", "", "Menü", sections);
        }
    }
}
