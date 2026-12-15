using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Core.Configuration;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class ReferencesDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            List<Button> buttons = new()
            {
                MenuManager.UseCase
            };
            this.Messages.SendButtonMessage("Cxperium olarak *40* tan fazla kurumsal referans'a sahibiz." +
                "Paylaşım izni verilen referanslarımızı yukarıda 👆 bulabilirsiniz. ",
                new Uri($"{BotConfiguration.Instance.BotUrl}/cx-media/referanslar.png"), "", buttons);
        }
    }
}
