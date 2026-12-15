using CxPerium.BotTemplate.Business;
using Newtonsoft.Json.Linq;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Core.Logging;
using QSoft.CxPerium.Core.Services;
using QSoft.CxPerium.Services.AI;
using QSoft.CxPerium.Dialogs.WhatsApp;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class AskAiDialog : BaseWhatsAppDialog, IWhatsAppDialog
    {
        const string WAIT_QUESTION = "WAIT_QUESTION";
        const string HISTORY_KEY = "gpt_history";

        const string STAGE_ID = "6b2113d05f79ee4d4fc4c4fe";

        const ulong SEARCH_LIMIT = 500;
        const int MAX_HISTORY = 12;

        const string ACTION_LIVE_CHAT = "canli_destek";

        const string FEEDBACK_YES = "#yeterli_evet";
        const string FEEDBACK_NO = "#yeterli_hayir";

        const string BRAND = "CXPerium AI";
        const string OPTION_LIVE_CHAT = "Temsilciye Bağlan";
        const string OPTION_MEETING = "Toplantı Talep Et";
        const string NOT_FOUND_TEXT = "Bu konuda dokümanlarımızda bilgi bulunmuyor. 😔\n\nDilerseniz müşteri temsilcimize bağlanabilir ya da *info@cxperium.com* adresine yazabilirsiniz.";

        const string RESPONSE_FORMAT_PROMPT = @"
## Yanıt biçimi (zorunlu)
Her zaman YALNIZCA aşağıdaki JSON nesnesini döndür; öncesinde/sonrasında başka hiçbir şey yazma:
{""text"": ""müşteriye gönderilecek mesaj"", ""options"": [], ""action"": null, ""found"": true}

- text: WhatsApp'ta gösterilecek cevap (kısa paragraflar, *kalın* için TEK yıldız, • madde; markdown başlığı, ** ve tablo yok).
- options: Seçenekler müşteriye BUTON olarak gösterilir. Dokümanda ilgili soru ya da dal için ""Seçenekler: A / B"" yazıyorsa options'a tam olarak o adları yaz (en fazla 20 karakter, en fazla 10 adet). Seçenekleri text içinde tekrar yazma. Dokümanda seçenek yoksa [] ver.
- Müşteri bir seçeneğin adını yazdığında ya da tıkladığında, sohbet geçmişine bakarak o seçeneğin dokümandaki devamını uygula.
- found: Cevap dokümanda varsa true. Doküman müşterinin sorusunu KAPSAMIYORSA found: false ver, genel bilginle cevap UYDURMA; text olarak kısa bir ""bu konuda bilgim yok"" cümlesi yaz ve options: [""Temsilciye Bağlan""] ver. Selamlaşma/teşekkür gibi doküman gerektirmeyen mesajlarda found: true kalır.
- smalltalk: Mesaj bir soru ya da talep değil de sohbet mesajıysa (selamlaşma, teşekkür, vedalaşma, ""sen kimsin?"" gibi) smalltalk: true ver; diğer durumlarda bu alanı yazma.
- Müşteri demo, toplantı, teklif ya da fiyat isterse options'a ""Toplantı Talep Et"" ekle (bu buton toplantı talebi akışını başlatır).
- Müşteri ""Temsilciye Bağlan"" seçerse ya da temsilciyle görüşmek istediğini yazarsa action: {""name"": ""canli_destek""} ver, text boş kalsın.

Örnekler:
Düz cevap → {""text"": ""İade süresi teslimattan itibaren *17 gündür*."", ""options"": [], ""action"": null}
Temsilci isteği → {""text"": """", ""options"": [], ""action"": {""name"": ""canli_destek""}}
Selamlaşma (""merhaba"") → {""text"": ""Merhaba! Size nasıl yardımcı olabilirim?"", ""options"": [], ""action"": null, ""smalltalk"": true}
Dokümanda yok → {""text"": ""Bu konuda dokümanlarımızda bilgi bulunmuyor."", ""options"": [""Temsilciye Bağlan""], ""action"": null, ""found"": false}";

        public void RunDialog()
        {
            if (this.Conversation.IsWaitAction(GetType(), WAIT_QUESTION))
            {
                HandleTurn();
                return;
            }

            ClearHistory();
            this.Messages.SendMessage(
                "Size nasıl yardımcı olabilirim? 🤖\n\n" +
                "• Cxperium, ürünlerimiz (CXPerium, Zozi RPA, Zozi Automate), referanslarımız ve WhatsApp Business API gibi konulardaki sorularınızı yazabilirsiniz.\n\n" +
                "Sohbetten çıkmak için *ayrıl* yazmanız yeterli.");
            this.Conversation.AddWaitAction(GetType(), WAIT_QUESTION);
        }

        private void HandleTurn()
        {
            string input = (this.Activity.Value ?? this.Activity.Text ?? string.Empty).Trim();

            if (IsExit(input))
            {
                ClearHistory();
                this.Conversation.RemoveWaitAction(GetType(), WAIT_QUESTION);
                this.Messages.SendButtonMessage(
                    "Soru-cevap bölümünden çıktınız. 👋\n\nTekrar başlamak için aşağıdan seçim yapabilirsiniz.",
                    BRAND, "", new List<Button> { MenuManager.AskAi, MenuManager.Home });
                return;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                this.Messages.SendMessage("Lütfen sorunuzu yazınız.");
                this.Conversation.AddWaitAction(GetType(), WAIT_QUESTION);
                return;
            }

            if (IsLiveChatRequest(input))
            {
                TransferToLiveChat();
                return;
            }

            if (IsMeetingRequest(input))
            {
                ClearHistory();
                this.Conversation.RemoveWaitAction(GetType(), WAIT_QUESTION);
                new MeetingRequest
                {
                    Contact = this.Contact,
                    Activity = this.Activity,
                    Conversation = this.Conversation
                }.RunDialog();
                return;
            }

            if (string.Equals(input, FEEDBACK_NO, StringComparison.OrdinalIgnoreCase))
            {
                LogController.Info("[AskAiDialog] Geri bildirim: yetersiz", this.Contact?.Phone ?? string.Empty, false);
                this.Messages.SendMessage("Üzgünüm, size tam yardımcı olamadım. 😔 Sizi müşteri temsilcimize bağlıyorum.");
                TransferToLiveChat();
                return;
            }

            if (string.Equals(input, FEEDBACK_YES, StringComparison.OrdinalIgnoreCase))
            {
                LogController.Info("[AskAiDialog] Geri bildirim: yeterli", this.Contact?.Phone ?? string.Empty, false);
                this.Messages.SendMessage("Yardımcı olabildiysem ne mutlu! 😊\n\nBaşka bir sorunuz olursa yazabilirsiniz; çıkmak için *ayrıl* yazmanız yeterli.");
                this.Conversation.AddWaitAction(GetType(), WAIT_QUESTION);
                return;
            }

            bool keepWaiting = true;
            try
            {
                var reply = Ask(input);
                keepWaiting = Render(reply);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AskAiDialog] Hata: {ex}");
                LogController.Info($"[AskAiDialog] Hata: {ex}", this.Contact?.Phone ?? string.Empty, false);
                this.Messages.SendMessage("Şu anda sorunuzu yanıtlayamıyorum. 😔 Lütfen daha sonra tekrar deneyin ya da müşteri temsilcimize bağlanın.");
            }

            if (keepWaiting)
                this.Conversation.AddWaitAction(GetType(), WAIT_QUESTION);
        }

        private BotReply Ask(string input)
        {
            var config = CxperiumConfigurationService.InitEnvironmentVariables().AiagentConfig;
            var provider = AIProviderFactory.Create(config);
            var history = LoadHistory();

            string searchQuery = string.Join(" ",
                history.Where(m => m["role"]?.ToString() == "user").Select(m => m["content"]?.ToString())
                       .Reverse().Take(2).Reverse().Append(input));

            string docContent = "İlgili doküman bulunamadı.";
            try
            {
                var embedding = string.IsNullOrWhiteSpace(STAGE_ID) ? null : this.EmbeddingService?.GetEmbeddingAsync(searchQuery, isQuery: true).Result;
                if (embedding != null && this.QdrantService != null)
                    docContent = this.QdrantService.HybridSearchAsync(embedding, searchQuery, STAGE_ID, SEARCH_LIMIT).Result;
            }
            catch (Exception ex)
            {
                string error = (ex as AggregateException)?.InnerException?.Message ?? ex.Message;
                Console.WriteLine($"[AskAiDialog] Doküman araması yapılamadı: {error}");
                LogController.Info($"[AskAiDialog] Doküman araması yapılamadı: {error}", this.Contact?.Phone ?? string.Empty, false);
            }

            var messages = new JArray
            {
                new JObject
                {
                    ["role"] = "system",
                    ["content"] = (config?.SystemPrompt ?? string.Empty) + "\n" + RESPONSE_FORMAT_PROMPT
                }
            };
            foreach (var m in history)
                messages.Add(m);
            messages.Add(new JObject
            {
                ["role"] = "user",
                ["content"] = $"Aşağıdaki dokümana göre müşterinin mesajını yanıtla.\n\nDoküman:\n{docContent}\n\nMüşteri mesajı: {input}"
            });

            string raw = provider.SendRequest(messages, null)?.TextResponse ?? string.Empty;
            var reply = BotReply.Parse(raw);

            history.Add(new JObject { ["role"] = "user", ["content"] = input });
            history.Add(new JObject { ["role"] = "assistant", ["content"] = reply.ToHistoryJson() });
            SaveHistory(history);

            return reply;
        }

        private bool Render(BotReply reply)
        {
            if (reply.Action != null)
                return RunAction(reply);

            if (reply.NotFound || (reply.Options.Count == 0 && string.IsNullOrWhiteSpace(reply.Text)))
            {
                var options = new List<string>(reply.Options);
                if (!options.Any(IsLiveChatRequest))
                    options.Insert(0, OPTION_LIVE_CHAT);
                SendOptions(string.IsNullOrWhiteSpace(reply.Text) ? NOT_FOUND_TEXT : reply.Text, options);
                return true;
            }

            if (reply.Options.Count > 0)
            {
                SendOptions(reply.Text, reply.Options);
                return true;
            }

            this.Messages.SendMessage(reply.Text);
            if (!reply.IsSmallTalk)
                AskFeedback();
            return true;
        }

        private bool RunAction(BotReply reply)
        {
            string name = reply.Action["name"]?.ToString()?.Trim().ToLowerInvariant() ?? string.Empty;

            if (name == ACTION_LIVE_CHAT)
            {
                TransferToLiveChat();
                return false;
            }

            Console.WriteLine($"[AskAiDialog] Bilinmeyen aksiyon: {name} | {reply.Action}");
            this.Messages.SendMessage(string.IsNullOrWhiteSpace(reply.Text)
                ? "Bu işlem için müşteri temsilcimize bağlanabilirsiniz."
                : reply.Text);
            return true;
        }

        private void AskFeedback()
        {
            this.Messages.SendButtonMessage("Bu sizin için yeterli oldu mu?", BRAND, "", new List<Button>
            {
                new Button { Reply = new Reply { Id = FEEDBACK_YES, Title = "Evet" } },
                new Button { Reply = new Reply { Id = FEEDBACK_NO, Title = "Hayır" } }
            });
        }

        private void SendOptions(string text, List<string> options)
        {
            if (string.IsNullOrWhiteSpace(text))
                text = "Lütfen seçiminizi yapınız:";

            if (options.Count <= 3)
            {
                var buttons = options.Select(o => new Button
                {
                    Reply = new Reply { Id = o, Title = Truncate(o, 20) }
                }).ToList();
                this.Messages.SendButtonMessage(text, BRAND, "", buttons);
                return;
            }

            var rows = options.Take(10).Select(o => new Row { Id = o, Title = Truncate(o, 24) }).ToList();
            this.Messages.SendListMessage(text, BRAND, "", "Seçenekler", rows);
        }

        private void TransferToLiveChat()
        {
            ClearHistory();
            this.Conversation.RemoveWaitAction(GetType(), WAIT_QUESTION);
            this.LiveChat.TransferToLiveChat();
        }

        private JArray LoadHistory()
        {
            try
            {
                string json = this.Conversation.GetData<string>(HISTORY_KEY);
                return string.IsNullOrWhiteSpace(json) ? new JArray() : JArray.Parse(json);
            }
            catch
            {
                return new JArray();
            }
        }

        private void SaveHistory(JArray history)
        {
            while (history.Count > MAX_HISTORY)
                history.RemoveAt(0);
            this.Conversation.PutData(HISTORY_KEY, history.ToString(Newtonsoft.Json.Formatting.None));
        }

        private void ClearHistory() => this.Conversation.RemoveData(HISTORY_KEY);

        private static bool IsExit(string text)
        {
            string t = text.ToLowerInvariant();
            return t == "ayrıl" || t == "ayril" || t == "çık" || t == "cik" || t == "çıkış" || t == "cikis";
        }

        private static bool IsMeetingRequest(string text) =>
            string.Equals(text?.Trim(), MenuManager.MeetingRequest.Reply.Id, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(text?.Trim(), OPTION_MEETING, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(text?.Trim(), "Toplanti Talep Et", StringComparison.OrdinalIgnoreCase);

        private static bool IsLiveChatRequest(string text) =>
            string.Equals(text?.Trim(), OPTION_LIVE_CHAT, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(text?.Trim(), "Temsilciye Baglan", StringComparison.OrdinalIgnoreCase);

        private static string Truncate(string s, int max) => s.Length <= max ? s : s.Substring(0, max);

        private class BotReply
        {
            public string Text { get; private set; } = string.Empty;
            public List<string> Options { get; private set; } = new();
            public JObject Action { get; private set; }
            public bool NotFound { get; private set; }
            public bool IsSmallTalk { get; private set; }

            public static BotReply Parse(string raw)
            {
                var reply = new BotReply();
                string s = (raw ?? string.Empty).Trim();

                var obj = TryParseObject(s);
                if (obj != null)
                {
                    try
                    {
                        reply.Text = obj["text"]?.ToString()?.Trim() ?? string.Empty;
                        reply.NotFound = obj["found"]?.Type == JTokenType.Boolean && !obj["found"].Value<bool>();
                        reply.IsSmallTalk = obj["smalltalk"]?.Type == JTokenType.Boolean && obj["smalltalk"].Value<bool>();

                        if (obj["options"] is JArray opts)
                            reply.Options = opts.Select(o => o?.ToString()?.Trim())
                                                .Where(o => !string.IsNullOrWhiteSpace(o))
                                                .Distinct().Take(10).ToList();

                        if (obj["action"] is JObject act && !string.IsNullOrWhiteSpace(act["name"]?.ToString()))
                            reply.Action = act;
                        else if (obj["action"]?.Type == JTokenType.String && !string.IsNullOrWhiteSpace(obj["action"].ToString()))
                            reply.Action = new JObject { ["name"] = obj["action"].ToString() };

                        return reply;
                    }
                    catch
                    {
                    }
                }

                reply.Text = s.Trim('`').Trim();
                return reply;
            }

            private static JObject TryParseObject(string s)
            {
                int start = s.IndexOf('{');
                if (start < 0)
                    return null;

                int end = s.LastIndexOf('}');
                if (end > start)
                {
                    try { return JObject.Parse(s.Substring(start, end - start + 1)); }
                    catch { }
                }

                string tail = s.Substring(start).TrimEnd().TrimEnd('`').TrimEnd();
                int missing = CountOpenBraces(tail);
                if (missing <= 0)
                    return null;

                try { return JObject.Parse(tail + new string('}', missing)); }
                catch { return null; }
            }

            private static int CountOpenBraces(string json)
            {
                int depth = 0;
                bool inString = false;
                for (int i = 0; i < json.Length; i++)
                {
                    char c = json[i];
                    if (inString)
                    {
                        if (c == '\\') i++;
                        else if (c == '"') inString = false;
                    }
                    else if (c == '"') inString = true;
                    else if (c == '{') depth++;
                    else if (c == '}') depth--;
                }
                return inString ? -1 : depth;
            }

            public string ToHistoryJson() => new JObject
            {
                ["text"] = Text,
                ["options"] = new JArray(Options),
                ["action"] = Action
            }.ToString(Newtonsoft.Json.Formatting.None);
        }
    }
}
