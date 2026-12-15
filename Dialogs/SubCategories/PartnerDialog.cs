using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class PartnerDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            List<Button> buttons = new()
            {
                MenuManager.BecomePartner
            };

            string message = "*Innova*\n_İnnova Bilişim Çözümleri A.Ş, farklı teknolojilerde bilgi birikimine sahip 1400+ kişinin üzerindeki profesyonel " +
                "kadrosu ile Türkiye'nin önde gelen bilişim çözümleri firmasıdır._ https://www.innova.com.tr/\n\n*Novacon Bilişim Danışmanlık*\n_2010 yılında " +
                "kurulan NOVACON, kuruluşundan itibaren etik değerler içerisinde hizmette kalite, hız ve müşteri memnuniyetindeki süreklilik ilkeleriyle İş Uygulamaları, " +
                "Bilgi Teknolojileri danışmanlığı ve kurumsal yazılımlar alanında hizmet veren etkin ve yetkin danışmanlık firmaları arasında yerini almıştır." +
                "_ https://novaconbilisim.com.tr/ \n\n*LTS Bilişim Teknolojileri*\n_LTS, teknolojik yenilikleri yakından takip eden, dinamik kadrosuyla teknolojinin dönüştüren " +
                "gücünü profesyonel olarak kullanabilen, deneyimli ve yenilikçi bir yapıya sahiptir_ https://ltsbilisim.com/ \n\n*FixCloud*\n_FixCloud kurumlar için veri " +
                "merkezi, enerji, donanım, bakım ve yazılım maliyetlerini düşürerek bu servisleri kendi altyapısı ile her yerden kesintisiz ve hızlı ulaşılabilecek katma değerli " +
                "servisler sunmaktadır._ https://www.fixcloud.com.tr/";

            this.Messages.SendMessage(message);
            Thread.Sleep(1);

            this.Messages.SendButtonMessage("İş ortağımız olup birlikte kazanmak ister misiniz ?", "İş ortağımız olun", "", buttons);
        }
    }
}
