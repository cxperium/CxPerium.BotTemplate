using Newtonsoft.Json.Linq;
using QSoft.CxPerium.Channel.WhatsApp;
using QSoft.CxPerium.Channel.WhatsApp.Flows;
using QSoft.CxPerium.Dialogs.WhatsApp;
using System.Security.Cryptography;

namespace CxPerium.BotTemplate.Dialogs.SubCategories
{
    public class TestDialog : BaseWhatsAppDialog, IWhatsAppDialog, IFlowReceiveMessage, IFlowDataExchange
    {
        public FlowResponse DataExchange(FlowRequest request)
        {
            var resp = FlowService.DecryptMedia((JArray)request.Data["Images"]);
            return null;
        }

        public void ReceiveFlowMessage()
        {
            var resp = WhatsAppService.GetMedia("1582756079007841", "image/jpeg");
        }

        public void RunDialog()
        {
            var response = this.Messages.SendFlowMessage("Deneme Mesaj", "HEADER", "FOOTER", "FORMU", typeof(CxPerium.BotTemplate.Dialogs.SubCategories.TestDialog), "media_upload_exchange", "STAGE_ONE");
        }

        public byte[] DecryptMedia(string cdnUrl, string encryptedHash, string iv, string encryptionKey, string hmacKey, string plaintextHash)
        {
            using (HttpClient client = new HttpClient())
            {
                byte[] cdnFile = client.GetByteArrayAsync(cdnUrl).Result;

                using (SHA256 sha256 = SHA256.Create())
                {
                    string cdnFileHash = Convert.ToBase64String(sha256.ComputeHash(cdnFile));
                    if (cdnFileHash != encryptedHash)
                        throw new Exception("SHA256 hash mismatch.");
                }

                byte[] cipherText = new byte[cdnFile.Length - 10];
                byte[] hmac10 = new byte[10];
                Array.Copy(cdnFile, 0, cipherText, 0, cipherText.Length);
                Array.Copy(cdnFile, cipherText.Length, hmac10, 0, hmac10.Length);

                byte[] calculatedHmac;
                using (HMACSHA256 hmac = new HMACSHA256(Convert.FromBase64String(hmacKey)))
                {
                    hmac.Initialize();
                    hmac.TransformBlock(Convert.FromBase64String(iv), 0, Convert.FromBase64String(iv).Length, null, 0);
                    hmac.TransformFinalBlock(cipherText, 0, cipherText.Length);
                    calculatedHmac = hmac.Hash;
                }
                if (!calculatedHmac[..10].SequenceEqual(hmac10))
                    throw new Exception("HMAC mismatch.");

                byte[] decryptedMedia;
                using (Aes aes = Aes.Create())
                {
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;
                    aes.Key = Convert.FromBase64String(encryptionKey);
                    aes.IV = Convert.FromBase64String(iv);

                    using (ICryptoTransform decryptor = aes.CreateDecryptor())
                    {
                        decryptedMedia = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);
                    }
                }

                using (SHA256 sha256 = SHA256.Create())
                {
                    string decryptedMediaHash = Convert.ToBase64String(sha256.ComputeHash(decryptedMedia));
                    if (decryptedMediaHash != plaintextHash)
                        throw new Exception("Plaintext hash mismatch.");
                }

                return decryptedMedia;
            }
        }
    }
}
