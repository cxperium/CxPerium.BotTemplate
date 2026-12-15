using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Dialogs.WhatsApp;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class PollBotDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        public void RunDialog()
        {
            List<Button> buttons = new()
            {
                MenuManager.MeetingRequest
            };

            this.Messages.SendButtonMessage("*CXPerium*: WhatsApp üzerinden mükemmel bir *müşteri deneyimi* tasarlamak için geliştirilmiş bir platformdur." +
                "CXPerium ile aşağıdaki işlemleri yapabilirsiniz\n\n" +
                "*✅ Geri Bildirim Formları ve Anketler*\n_Müşterilerinizi yada çalışanlarınızı dinleyin en iyi geri bildirimleri toplayın_\n\n" +
                "*ℹ️ Müşteri Bilgilendirme Mesajları*\n_Kargo durumu,sipariş özeti gibi müşterinizin her anında yanında olun_\n\n" +
                "*🔥 Kampanya Duyuruları*\n_Şirketiniz yada ürünlerimiz ile ilgili tüm kampanyaları anında paylaşın_\n\n" +
                "*🎫 Talep Yönetimi*\n_Whatsapp üzerinden iletilen talepleri yönetin.İlk cevap süresi , talebin durumunu analiz edp süreçlerinizi iyileştirin_\n\n" +
                "*💬 Canlı Sohbet*\n_Çalışanlarınız  kurumsal numarınız üzerinden müşterileriniz ile iletişime geçsin.Kurumsal hafızanızı koruyun_\n" +
                "\nDaha detaylı bilgi için https://www.cxperium.com web sitesini inceleyebilir yada aşağıdaki 👇 butondan online bir sunum talep edebilirsiniz", "", "", buttons);
            Conversation.PutData("Meeting", "PollBot");
        }
    }
}
