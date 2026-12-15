using Microsoft.AspNetCore.Mvc;
using QSoft.CxPerium;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Core.NLP;
using QSoft.CxPerium.Dialogs.WhatsApp;
using QSoft.CxPerium.Models;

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
        public Task<ActionResult> Post([FromBody] WhatsappMessage message)
        {
            if (message.Messages != null)
            {
                _ = Task.Run(() => ProcessMessage(message)).ConfigureAwait(false);
            }

            return Task.FromResult<ActionResult>(Ok());
        }

        public override void OnContactCreated(Contact contact)
        {
            base.OnContactCreated(contact);
            _ = CxPerium.BotTemplate.Business.QMindLead.SendAsync(contact);
        }

        public override void OnDialogFlowMessage(Contact contact, Activity activity, ConversationState conversationState, string fullFilment)
        {
            base.OnDialogFlowMessage(contact, activity, conversationState, fullFilment);
        }

        public override void OnError(Exception exception)
        {
            base.OnError(exception);
        }

        public override void OnWelcomeReceived(Contact contact, Activity activity)
        {
            base.OnWelcomeReceived(contact, activity);
        }

        public override void OnChatGPTMessage(Contact contact, Activity activity, ConversationState conversationState, string response, List<AnnotationFile> annotations)
        {
            base.OnChatGPTMessage(contact, activity, conversationState, response, annotations);
        }

        public override Contact GetContactByPhone(string phone, string profileName, Dictionary<string, string> attributes)
        {
            var contact = base.GetContactByPhone(phone, profileName, attributes);
            return contact;
        }

        public override void OnFileReceived(Contact contact, Activity activiy, ConversationState conversationState)
        {
            base.OnFileReceived(contact, activiy, conversationState);
        }

        public override void OnOrderReceived(Contact contact, Activity activiy, ConversationState conversationState)
        {
            base.OnOrderReceived(contact, activiy, conversationState);
        }
    }
}
