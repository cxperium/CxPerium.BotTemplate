using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Dialogs.WhatsApp;
using QSoft.CxPerium.Models;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class BecomePartnerDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            // TODO: Yeni hesaptaki anket ID'si ile degistirilecek
            List<Button> buttons = new()
            {
                new Button() { Reply = new Reply() { Id = "SID: xD3zAzBB", Title = "İş Ortaklığı Formu" } }
            };

            this.Messages.SendButtonMessage("Cxperium'un yüksek teknoloji yazılım çözümleri ile ilgili avantajlı iş ortaklığı programından yararlanmak için bilgi formunu doldurabilirsiniz.",
                "İş Ortaklığı Formu", "", buttons);
        }
    }
}
