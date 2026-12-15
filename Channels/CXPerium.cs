using CxPerium.BotTemplate.Dialogs.SubCategories;
using Microsoft.AspNetCore.Mvc;
using QSoft.CxPerium.Models;
using QSoft.CxPerium.Services;
using QSoft.CxPerium.Webhook;

namespace CxPerium.BotTemplate.Channels
{
    [Route("api/cxlive/webhook")]
    [Route("api/cxperium/webhook")]
    public class CXPerium : CxPeriumHook
    {
        // TODO: Yeni hesaptaki anket ID'leriyle güncellenecek
        private const string OFFER_DOCUMENTATION_SURVEY_ID = "66a760746f4aae1fd9bd7daf";

        protected override void OnSurveyQuestionAnswered(Contact contact, ConversationState conversation, SurveyCx survey, SurveyQuestionReplyCx answer)
        {
            base.OnSurveyQuestionAnswered(contact, conversation, survey, answer);
            if (answer.QuestionId.Equals("66a762126f4aae1fd9bd7f7e"))
                contact.UpdateEmail(answer.Answer);
            if (answer.QuestionId.Equals("66aa25f05391a2394c185215"))
                contact.InsertOrUpdateCustomField("Company", answer.Answer);
        }

        protected override void OnSurveyComplated(Contact contact, ConversationState conversation, SurveyCx survey)
        {
            switch (survey.Id)
            {
                case OFFER_DOCUMENTATION_SURVEY_ID:
                    {
                        var OfferDialog = new OfferDialog();
                        OfferDialog.Contact = contact;
                        OfferDialog.Conversation = conversation;
                        OfferDialog.Activity = null;
                        OfferDialog.RunDialog();
                        break;
                    }
                default:
                    {
                        break;
                    }
            }
        }
    }
}
