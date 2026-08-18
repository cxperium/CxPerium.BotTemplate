using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs
{
    /// <summary>
    /// Iki adimli bilgi toplama ornegi (wait action). MenuDialog'daki
    /// "Ad Soyad Kaydi" butonuna basilinca calisir; intent regex'i buton
    /// id'sidir: ^menu_kayit$
    ///
    /// Akis:
    ///   1. giris     -> "Adiniz?"  sorulur, WAIT_AD beklemesi kurulur
    ///   2. ad gelir  -> saklanir, "Soyadiniz?" sorulur, WAIT_SOYAD kurulur
    ///   3. soyad gelir -> ad + soyad birlikte geri yazilir, oturum sifirlanir
    ///
    /// Bekleme aktifken WpIntentManager mesaji intent'lere hic sokmadan
    /// dogrudan bu dialoga getirir; yani 2. ve 3. adimlar icin panelde ek bir
    /// intent tanimlamak GEREKMEZ, sadece giris butonu icin gerekir.
    ///
    /// Not: AddWaitAction cagrisi onceki beklemeyi temizler, bu yuzden
    /// adimlar arasinda RemoveWaitAction cagirmaya gerek yok.
    /// </summary>
    public class KayitDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        private const string WAIT_AD = "wait_ad";
        private const string WAIT_SOYAD = "wait_soyad";
        private const string DATA_AD = "kayit_ad";

        public void RunDialog()
        {
            // 3. adim — soyad bekleniyordu.
            if (Conversation.IsWaitAction(typeof(KayitDialog), WAIT_SOYAD))
            {
                var ad = Conversation.GetData<string>(DATA_AD);
                var soyad = Activity.ToString();

                this.Messages.SendMessage($"Ad: {ad}\nSoyad: {soyad}");

                // Beklemeyi ve toplanan veriyi birakmazsak sonraki mesajlar da
                // bu dialoga dusmeye devam eder.
                Conversation.Reset();
                return;
            }

            // 2. adim — ad bekleniyordu.
            if (Conversation.IsWaitAction(typeof(KayitDialog), WAIT_AD))
            {
                Conversation.PutData(DATA_AD, Activity.ToString());

                this.Messages.SendMessage("Soyadınızı yazar mısınız?");
                Conversation.AddWaitAction(typeof(KayitDialog), WAIT_SOYAD);
                return;
            }

            // 1. adim — giris.
            this.Messages.SendMessage("Adınızı yazar mısınız?");
            Conversation.AddWaitAction(typeof(KayitDialog), WAIT_AD);
        }
    }
}
