using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs
{
    /// <summary>
    /// MenuDialog'daki "Destek" butonuna basilinca calisir; sohbeti canli
    /// destege devreder. Intent regex'i buton id'sidir: ^menu_destek$
    ///
    /// TransferToLiveChat sirasiyla: mesai saati kontrolu → CXPerium'da sohbet
    /// olustur → kisinin ChatId'sini yaz → "temsilciye baglaniyorum" mesaji →
    /// contact'i IsCxLiveTransfer=true olarak isaretle. Bu andan sonra gelen
    /// mesajlar bota degil canli destege duser (CxLiveHelper.IsLiveTransfer).
    ///
    /// Panelden sohbet kapatildiginda CHAT_STATUS_CHANGE webhook'u
    /// {BotUrl}/api/cxperium/webhook adresine gelir ve Channels/CXPerium.cs
    /// icindeki OnClosingLiveChat tetiklenir.
    /// </summary>
    public class DestekDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            this.LiveChat.TransferToLiveChat();
        }
    }
}
