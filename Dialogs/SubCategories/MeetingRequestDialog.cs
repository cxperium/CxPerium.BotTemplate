using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Dialogs.WhatsApp;
using QSoft.CxPerium.Models;
using QSoft.CxPerium.Services;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class MeetingRequest : BaseWhatsAppDialog, IWhatsAppDialog
    {
        const string WAIT_TIME = "wait_time";
        const string WAIT_APPROVE = "WAIT_APPROVE";

        public void RunDialog()
        {
            if (Conversation.IsWaitAction(typeof(MeetingRequest), WAIT_TIME))
            {
                WaitTime();
                return;
            }

            if (Conversation.IsWaitAction(typeof(MeetingRequest), WAIT_APPROVE))
            {
                WaitApprove();
                return;
            }

            this.Messages.SendMessage("Toplantıyı ne zaman yapmak istersiniz? 📅 Bir tarih girebilirsiniz.\n _Örneğin: Yarın, haftaya perşembe 14:00 15:00 gibi_");
            Conversation.AddWaitAction(typeof(MeetingRequest), WAIT_TIME);
            return;
        }

        public void WaitTime()
        {
            Conversation.PutData(WAIT_TIME, Activity.Text);

            List<Button> buttons = new()
            {
                new Button { Reply = new Reply { Id = "Yes", Title = "Evet" } },
                new Button { Reply = new Reply { Id = "No", Title = "Hayır" } }
            };

            string message = $"Toplantı talebinizi onaylayınız.\n*Tarih*:{Activity.Text}\nTalebinizi onayladıktan sonra müşteri temsilcimiz en kısa " +
                $"sürede sizinle iletişime geçecektir.\nToplantı talebini *onaylıyor musunuz*?";

            this.Messages.SendButtonMessage(message, "❓ Onay Veriniz", "", buttons);

            Conversation.RemoveWaitAction(typeof(MeetingRequest), WAIT_TIME);
            Conversation.AddWaitAction(typeof(MeetingRequest), WAIT_APPROVE);
            return;
        }

        public void WaitApprove()
        {
            switch (Activity.ToString().ToLower())
            {
                case "yes":
                case "evet":
                    {
                        this.Messages.SendMessage("Lütfen bekleyiniz toplantı talebinizi oluşturuyorum.");
                        var meetingType = Conversation.GetData<string>("Meeting");
                        meetingType = string.IsNullOrEmpty(meetingType) ? "Genel" : meetingType;
                        string ticketId = CxTicket.CreateTicket($"{meetingType}  toplantı Talebi", Contact.Phone, Conversation.GetData<string>(WAIT_TIME) + " için toplantı talebi");
                        if (!string.IsNullOrEmpty(ticketId))
                        {
                            this.Messages.SendMessage($"🙏 Teşekkürler. Toplantı talebiniz *{ticketId}* talep numarası ile başarılı bir şekilde oluşturuldu. Müşteri temsilcimiz en kısa sürede sizinle iletişime geçecektir.");
                        }
                        else
                        {
                            this.Messages.SendMessage("Üzgünüm toplantı talebi oluşturulurken bir hata oluştu.Daha sonra tekrar deneyiniz.");
                        }

                        Conversation.Reset();
                        break;
                    }
                case "no":
                case "hayır":
                    {
                        List<Button> buttons = new()
                        {
                            MenuManager.Home
                        };

                        this.Messages.SendButtonMessage("❌ Toplantı talebiniz iptal edilmiştir. " +
                            "Arzu ederseniz farklı bir işlem yapmak için aşağıdaki 👇 butondan *Ana Menü*'ye dönebilirsiniz.", "", "", buttons);
                        Conversation.Reset();
                        break;
                    }
                default:
                    {
                        this.Messages.SendMessage("⚠️ Opss !! Yanlış bir seçi yaptınız.Lütfen *Evet* yada *Hayır* seçeneklerinden birini seçiniz");
                        List<Button> buttons = new()
                        {
                            new Button { Reply = new Reply { Id = "Yes", Title = "Evet" } },
                            new Button { Reply = new Reply { Id = "No", Title = "Hayır" } }
                        };

                        string message = $"Toplantı talebinizi onaylayınız.\n*Tarih*:{Activity.Text}\nTalebinizi onayladıktan sonra müşteri temsilcimiz en kısa " +
                            $"sürede sizinle iletişime geçecektir.\nToplantı talebini *onaylıyor musunuz*?";

                        this.Messages.SendButtonMessage(message, "❓ Onay Veriniz", "", buttons);
                        break;
                    }
            }
        }
    }
}
