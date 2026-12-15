using QSoft.CxPerium.Core.Configuration;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class Zozi360PresentationDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            this.Messages.SendMessage("Lütfen bekleyiniz. ⏰ Sunum dosyasını iletiyorum. ");
            this.Messages.SendDocumentMessageByUrl(new Uri(BotConfiguration.Instance.BotUrl + "/cx-media/zozi360_presentation.pdf"), "Zozi 360 Presentation", "Zozi 360 Presentation.pdf");
        }
    }
}
