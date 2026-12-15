using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class DemoRequestDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            this.Messages.SendMessage("*Demo* talebiniz için teşekkür ederiz.Demo talep formunu doldurduktan sonra satış temsilcimiz sizinle hızlıca iletişime geçecektir.");
            // TODO: Yeni hesaptaki anket ID'si ile degistirilecek
            this.Survey.SendSurvey("n3qcyLo1");
        }
    }
}
