using QSoft.CxPerium.Dialogs.WhatsApp;
namespace CxPerium.BotTemplate.Dialogs
{
    public class MainDialog : WelcomeDialog
    {

        public override void RunDialog()
        {
            // ? Sabit metin DEGIL: panelde tanimli "hello_notknow_user" key'inden
            // ? kisinin diline gore okunur (TR "aleykum selam", EN "hellöö").
            // ? Bu sinif WelcomeDialog'u eziyor; framework ReflectionHelper ile
            // ? buraya devrediyor, dolayisiyla selamlama metni BURADAN cikiyor.
            // ? Key bulunamazsa framework "{hello_notknow_user}" dondurur —
            // ? boylece "yanlis dil" ile "key eksik" ayirt edilebilir.
            this.Messages.SendMessage(
                this.Localization.GetLocalizationText("hello_notknow_user")
            );
        }
    }
}
