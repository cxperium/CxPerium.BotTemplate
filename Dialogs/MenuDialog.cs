using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Dialogs.WhatsApp;
using System.Collections.Generic;

namespace CxPerium.BotTemplate.Dialogs
{
    /// <summary>
    /// Butonlu mesaj ornegi. Panelde bu tipin tam adiyla bir intent tanimlanir:
    ///   CxPerium.BotTemplate.Dialogs.MenuDialog
    ///
    /// Kullanicinin butona basmasiyla gelen cevap interactive/button_reply olarak
    /// doner; Reply.Id degeri (menu_kayit / menu_destek) ile ayirt edilir.
    /// CUSTOM kanalda da calisir — o kanalin capabilities.interactive degeri true.
    ///
    /// Butonlarin karsiliklari (panelde intent olarak tanimli olmali):
    ///   ^menu_kayit$  -> CxPerium.BotTemplate.Dialogs.KayitDialog  (iki adimli
    ///                    ad/soyad sorusu, wait action ornegi)
    ///   ^menu_destek$ -> CxPerium.BotTemplate.Dialogs.DestekDialog (canli destege
    ///                    aktarir)
    /// </summary>
    public class MenuDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            List<Button> buttons = new()
            {
                new Button { Reply = new Reply { Id = "menu_kayit",  Title = "Ad Soyad Kaydı" } },
                new Button { Reply = new Reply { Id = "menu_destek", Title = "Canlı Destek" } },
            };

            this.Messages.SendButtonMessage(
                "Size nasıl yardımcı olabilirim?",
                "Menü",
                "",
                buttons
            );
        }
    }
}
