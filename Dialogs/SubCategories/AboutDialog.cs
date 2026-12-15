using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class AboutDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            List<Button> buttons = new()
            {
                MenuManager.Products,
                MenuManager.Home
            };

            this.Messages.SendButtonMessage("*Cxperium* 2022 yılında 20 senelik sektör tecrübesi " +
                "olan kişiler tarafından inovatif teknolojiler üretmek amacıyla kurulan bir yazılım firmasıdır." +
                "Uzmanlık alanımız;\n*Yapay Zeka Teknolojileri*\n*Robotik Süreç Otomasyonu(RPA)*\n*Dijital Asistan (ChatBot)*\nteknolojileridir. " +
                "Ürünlerimiz ile ilgili detaylı bilgi için aşağıdaki *Ürünlerimiz* 👇 butonuna basabilirsin.", "🔖 Hakkımızda", "", buttons);
        }
    }
}
