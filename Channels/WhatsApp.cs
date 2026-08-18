using CxPerium.BotTemplate.Dialogs;
using Microsoft.AspNetCore.Mvc;
using QSoft.CxPerium;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Core.NLP;
using QSoft.CxPerium.Dialogs.WhatsApp;
using QSoft.CxPerium.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CxPerium.BotTemplate.Channels
{
    [Route("api/whatsapp")]
    public class WhatsappController : WpBaseController
    {
        public ActionResult Index()
        {
            return Ok();
        }

        [HttpPost]
        public ActionResult Post([FromBody] WhatsappMessage message)
        {
            ProcessMessage(message);
            return Ok();
        }

        /// <summary>
        /// If this feature is active, the method is triggered. 
        /// For detailed information, visit https://developers.facebook.com/docs/whatsapp/cloud-api/phone-numbers/conversational-components/#using-the-api
        /// </summary>
        /// <param name="contact">Data of the user who sent the message in the Contacts list in CXPerium</param>
        /// <param name="activity">It contains information about the message, such as a form, file or text message.</param>
        public override void OnWelcomeReceived(Contact contact, Activity activity)
        {
            base.OnWelcomeReceived(contact, activity);
        }

        /// <summary>
        /// It translates the data in the Contacts records of the user who sent the message. You can add different data by overriding this method. 
        /// For example, you can add information you get from the database to Attributes.
        /// </summary>
        /// <param name="phone">Phone number of the message sender</param>
        /// <param name="profileName">Whatsapp profile name of message sender</param>
        /// <param name="attributes">Custom fields defined on the user</param>
        /// <returns>Translates contact information in CXPerium</returns>
        public override Contact GetContactByPhone(
            string phone,
            string profileName,
            Dictionary<string, string> attributes
        )
        {
            return base.GetContactByPhone(phone, profileName, attributes);
        }

        /// <summary>
        /// This method is triggered when the message written by the user is captured by DialogFlow.
        /// </summary>
        /// <param name="contact">Data of the user who sent the message in the Contacts list in CXPerium</param>
        /// <param name="activity">It contains information about the message, such as a form, file or text message.</param>
        /// <param name="conversationState">Class that contains information about the conversation</param>
        /// <param name="fullFilment">Response returned from DialogFlow</param>
        public override void OnDialogFlowMessage(Contact contact, Activity activity, ConversationState conversationState, string fullFilment)
        {
            base.OnDialogFlowMessage(contact, activity, conversationState, fullFilment);
        }

        /// <summary>
        /// This method is triggered when the message written by the user is captured by DialogFlow.
        /// </summary>
        /// <param name="contact">Data of the user who sent the message in the Contacts list in CXPerium</param>
        /// <param name="activity">It contains information about the message, such as a form, file or text message.</param>
        /// <param name="conversationState">Class that contains information about the conversation</param>
        /// <param name="fullFilment">Response returned from DialogFlow</param>
        public override void OnChatGPTMessage(Contact contact, Activity activity, ConversationState conversationState, string response, List<AnnotationFile> annotations)
        {
            base.OnChatGPTMessage(contact, activity, conversationState, response, annotations);
        }

        /// <summary>
        /// This method is triggered when the message cannot find any response in NLP engines.
        /// </summary>
        /// <param name="contact">Data of the user who sent the message in the Contacts list in CXPerium</param>
        /// <param name="activity">It contains information about the message, such as a form, file or text message.</param>
        /// <param name="conversationState">Class that contains information about the conversation</param>
        // Bot -> kanal yonunde medya gonderimini elle denemek icin anahtar kelimeler.
        // Sim ekranindan "gorsel" ya da "dokuman" yazmak yeterli; NLP'ye takilmadan
        // buradan cevaplaniyor.
        private static readonly Uri TestGorselUrl =
            new("https://www.w3.org/Graphics/PNG/alphatest.png");

        private static readonly Uri TestDokumanUrl =
            new("https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf");

        public override void OnUnderstandMessage(
            Contact contact,
            Activity activity,
            ConversationState conversationState
        )
        {
            // Buton basisinda cerceve metni Text'e DEGIL Value'ya yaziyor;
            // ToString() ikisini de kapsiyor (once Text, yoksa Value).
            var metin = (activity.ToString() ?? string.Empty).ToLowerInvariant();

            var dialog = new BaseWhatsAppDialog
            {
                Contact = contact,
                Activity = activity,
                Conversation = conversationState
            };

            if (metin.Contains("gorsel") || metin.Contains("görsel") || metin.Contains("resim"))
            {
                dialog.Messages.SendImageMessageByUrl(TestGorselUrl, "Bottan gonderilen test gorseli");
                return;
            }

            if (metin.Contains("dokuman") || metin.Contains("doküman") || metin.Contains("pdf"))
            {
                dialog.Messages.SendDocumentMessageByUrl(
                    TestDokumanUrl,
                    "Bottan gonderilen test dokumani",
                    "dummy.pdf"
                );
                return;
            }

            // GECICI — panelde intent tanimlanana kadar menuyu ve butonlarini
            // buradan yonlendiriyoruz. Normalde bu esleme panelde yapilir:
            //   ^menu$        -> CxPerium.BotTemplate.Dialogs.MenuDialog
            //   ^menu_kayit$  -> CxPerium.BotTemplate.Dialogs.KayitDialog
            //   ^menu_destek$ -> CxPerium.BotTemplate.Dialogs.DestekDialog
            // Intent'ler tanimlandiginda bu blok silinebilir; NLP zaten dogru
            // dialoga goturur ve buraya hic dusulmez.
            if (metin == "menu" || metin == "menü")
            {
                new MenuDialog
                {
                    Contact = contact,
                    Activity = activity,
                    Conversation = conversationState
                }.RunDialog();
                return;
            }

            if (metin == "menu_kayit")
            {
                new KayitDialog
                {
                    Contact = contact,
                    Activity = activity,
                    Conversation = conversationState
                }.RunDialog();
                return;
            }

            if (metin == "menu_destek")
            {
                new DestekDialog
                {
                    Contact = contact,
                    Activity = activity,
                    Conversation = conversationState
                }.RunDialog();
                return;
            }

            base.OnUnderstandMessage(contact, activity, conversationState);
        }

        /// <summary>
        /// The method is triggered when the user sends any file, image, etc.
        /// </summary>
        /// <param name="contact">Data of the user who sent the message in the Contacts list in CXPerium</param>
        /// <param name="activiy">It contains information about the message, such as a form, file or text message.</param>
        /// <param name="conversationState">Class that contains information about the conversation. For example, conversation language, conversation session information, etc.</param>
        public override void OnFileReceived(
            Contact contact,
            Activity activity,
            ConversationState conversationState
        )
        {
            // Taban sinif yalnizca Debug.WriteLine yaziyor, yani dosya gonderen
            // kullaniciya HICBIR sey donmuyordu. Gelen medyayi aynen geri
            // yolluyoruz (yanki), boylece gonderim yolu da test edilmis oluyor.
            //
            // Medya iki farkli sekilde gelebiliyor:
            //   CUSTOM kanal  -> Link (musterinin/depolamanin URL'i)
            //   WhatsApp      -> Id   (Meta'daki medya kimligi)
            // ByteContent'e GUVENMIYORUZ: custom kanalda cerceve medyayi
            // Meta'dan indirmeye calistigi icin bos kaliyor.
            var dialog = new BaseWhatsAppDialog
            {
                Contact = contact,
                Activity = activity,
                Conversation = conversationState
            };

            if (activity.Image != null)
            {
                // Baytlar burada: kaydetmek/islemek isteyen kod bunu kullanir.
                // 0 goruyorsan medya indirilememis demektir (bkz. Activity.FetchMediaBytes).
                QSoft.CxPerium.Core.Logging.LogController.Info(
                    $"Gorsel baytlari: *{activity.Image.ByteContent?.Length ?? 0}* bayt, "
                        + $"mime:*{activity.Image.MimeType}*",
                    contact,
                    conversationState
                );

                var aciklama = string.IsNullOrEmpty(activity.Image.Caption)
                    ? "Gönderdiğiniz görsel"
                    : activity.Image.Caption;

                if (!string.IsNullOrEmpty(activity.Image.Link))
                    dialog.Messages.SendImageMessageByUrl(new Uri(activity.Image.Link), aciklama);
                else if (!string.IsNullOrEmpty(activity.Image.Id))
                    dialog.Messages.SendImageMessageById(activity.Image.Id, aciklama);
                else
                    dialog.Messages.SendMessage(
                        "Görsel alındı ama geri gönderilecek adres ya da kimlik yok."
                    );

                return;
            }

            if (activity.Document != null)
            {
                var aciklama = string.IsNullOrEmpty(activity.Document.Caption)
                    ? "Gönderdiğiniz doküman"
                    : activity.Document.Caption;
                var dosyaAdi = string.IsNullOrEmpty(activity.Document.FileName)
                    ? "dosya"
                    : activity.Document.FileName;

                if (!string.IsNullOrEmpty(activity.Document.Link))
                    dialog.Messages.SendDocumentMessageByUrl(
                        new Uri(activity.Document.Link),
                        aciklama,
                        dosyaAdi
                    );
                else if (!string.IsNullOrEmpty(activity.Document.Id))
                    dialog.Messages.SendDocumentMessageById(
                        activity.Document.Id,
                        aciklama,
                        dosyaAdi
                    );
                else
                    dialog.Messages.SendMessage(
                        "Doküman alındı ama geri gönderilecek adres ya da kimlik yok."
                    );

                return;
            }

            dialog.Messages.SendMessage("Dosya alındı ama türü çözülemedi.");
        }

        /// <summary>
        /// This method is triggered when the user sends an audio message.
        /// </summary>
        /// <param name="contact">Information about the user who sent the audio message, as found in the Contacts list in CXPerium.</param>
        /// <param name="activiy">The activity object that includes the content and metadata of the received audio message.</param>
        /// <param name="conversationState">Represents the current state of the conversation, including session details, selected language, etc.</param>
        public override void OnAudioReceived(Contact contact, Activity activiy, ConversationState conversationState)
        {
            base.OnAudioReceived(contact, activiy, conversationState);
        }



        /// <summary>
        /// This method is triggered when the user sends their cart to the business
        /// </summary>
        /// <param name="contact">Data of the user who sent the message in the Contacts list in CXPerium</param>
        /// <param name="activiy">It contains information about the message, such as a form, file or text message.</param>
        /// <param name="conversationState">Class that contains information about the conversation. For example, conversation language, conversation session information, etc.</param>
        public override void OnOrderReceived(
            Contact contact,
            Activity activity,
            ConversationState conversationState
        )
        {
            base.OnOrderReceived(contact, activity, conversationState);
        }

        /// <summary>
        /// This method is triggered when the user shares their location with the business.
        /// </summary>     
        /// <param name="contact">Data of the user who sent the message in the Contacts list in CXPerium.</param>
        /// <param name="activiy">Contains information about the shared location data.</param>
        /// <param name="conversationState">Provides information about the conversation, such as language and session details.</param>
        public override void OnLocationReceived(Contact contact, Activity activiy, ConversationState conversationState)
        {
            base.OnLocationReceived(contact, activiy, conversationState);
        }
    }
}