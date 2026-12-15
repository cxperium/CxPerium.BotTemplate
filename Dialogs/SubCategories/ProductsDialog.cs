using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class ProductsDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            List<Button> buttons = new()
            {
                MenuManager.Zozi360,
                MenuManager.CXPerium
            };

            this.Messages.SendButtonMessage("Zozi 360 ve CXPerium ürünlerimizden hangisi hakkında bilgi almak istersiniz?", "🌐 Ürünlerimiz", "", buttons);
        }
    }
}
