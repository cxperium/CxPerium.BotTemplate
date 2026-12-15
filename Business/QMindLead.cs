using System.Net.Http.Json;
using System.Text.RegularExpressions;
using QSoft.CxPerium.Models;

namespace CxPerium.BotTemplate.Business
{
    public static class QMindLead
    {
        private const string Url = "https://qmind.qsoft.ai/in/leads";
        private const string LeadKey = "qm_LxvI3_aXll5bSh_z7fNrtC_zQLKUJXTxA9TTtt9cnGs";
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };

        public static async Task SendAsync(Contact contact)
        {
            if (contact == null) return;

            var phone = Regex.IsMatch(contact.Phone ?? "", @"^\+?\d{10,15}$")
                ? "+" + contact.Phone.TrimStart('+')
                : null;
            var email = string.IsNullOrWhiteSpace(contact.Email) ? null : contact.Email;

            if (phone == null && email == null)
            {
                Console.WriteLine($"QMIND_LEAD_SKIPPED telefon/e-posta yok ({contact.Phone})");
                return;
            }

            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Post, Url)
                {
                    Content = JsonContent.Create(new
                    {
                        name = contact.ProfileName ?? "",
                        email = email ?? "",
                        phone = phone ?? "",
                        company = "",
                        product = "",
                        message = "Yeni Cxperium Kullanıcısı",
                        external_id = "",
                    }),
                };
                request.Headers.Add("X-Lead-Key", LeadKey);

                using var response = await Client.SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"QMIND_LEAD {(int)response.StatusCode} {body}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"QMIND_LEAD_FAILED {ex.Message}");
            }
        }
    }
}
