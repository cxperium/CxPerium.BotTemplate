using CxPerium.BotTemplate.Business;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Core.Extensions;
using QSoft.CxPerium.Dialogs.WhatsApp;
using QSoft.CxPerium.Services;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class UseCaseDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        const string WAIT_EMAIL = "WaitEmail";

        public void RunDialog()
        {
            if (Conversation.IsWaitAction(typeof(UseCaseDialog), WAIT_EMAIL))
            {
                WaitEmail();
                return;
            }
            if (string.IsNullOrEmpty(Contact.Email))
            {
                this.Messages.SendMessage("*👔 Kiğılı* firması için tasarladığımız , *IDC* ve *CIO* Turkey tarafından 2022 yılında iki faklı 🏆 ödül kazanan Dijital Çalışan projemizi size iletebilmem için 📧 *E-Mail* adresinizi yazarmısınız.");
                Conversation.AddWaitAction(typeof(UseCaseDialog), WAIT_EMAIL);
            }
            else
            {
                this.Messages.SendMessage($"İlginiz için teşekkür ederiz.Örnek süreç videosu *{Contact.Email}* email adresinize gönderildi.");
            }
        }

        public void WaitEmail()
        {
            switch (Activity.Value)
            {
                case "yes_button":
                    {
                        this.Messages.SendMessage("Lütfen email adresinizi geçerli bir formatta giriniz");
                        break;
                    }
                case "no_button":
                    {
                        List<Button> buttons = new()
                        {
                            MenuManager.Home
                        };

                        this.Messages.SendButtonMessage("Anlıyorum.Arzu ederseniz farklı bir işlem yapmak için aşağıdaki 👇 butondan *Ana Menü* ye dönebilirsiniz.", "", "", buttons);
                        Conversation.Reset();
                        break;
                    }
                default:
                    {
                        if (Activity.ToString().IsValidEmail())
                        {
                            this.Messages.SendMessage($"İlginiz için teşekkür ederiz.Örnek süreç videosu *{Activity}* email adresinize gönderildi.");
                            Contact.Email = Activity.ToString();
                            CxContact.UpdateContactEmail(Contact.Id, Contact.Email);
                            Conversation.Reset();
                        }
                        else
                        {
                            this.Messages.SendErrorInput("Opps ! Sanırım *E-Mail* adresini yanlış girdiniz.Tekrar denemek ister misiniz?");
                        }

                        break;
                    }
            }
        }
    }
}
