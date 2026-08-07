using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs
{
    /// <summary>
    /// MenuDialog'daki "Siparişlerim" butonuna basilinca calisir.
    /// Intent regex'i buton id'sidir: ^menu_siparis$
    /// </summary>
    public class SiparisDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            this.Messages.SendMessage("Şu an siparişler full.");
        }
    }
}
