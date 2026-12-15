using QSoft.CxPerium.Channel.WhatsApp;

namespace CxPerium.BotTemplate.Business
{
    public static class MenuManager
    {
        public static Button Home
        {
            get
            {
                return new Button() { Reply = new() { Id = "Main_Dialog_Return", Title = "🏠 Ana Menü" } };
            }
        }

        public static Button AskAi
        {
            get
            {
                return new Button() { Reply = new() { Id = "Main_AskAi", Title = "🤖 AI'a Sor", Description = "Sorularınızı yapay zekâ asistanımıza sorun" } };
            }
        }

        public static Button About
        {
            get
            {
                return new Button() { Reply = new() { Id = "Main_AboutUs", Title = "🔖Hakkımızda", Description = "Biz kimiz ?" } };
            }
        }

        public static Button References
        {
            get
            {
                return new Button() { Reply = new() { Id = "Main_References", Title = "🌟 Referanslarımız", Description = "Mutlu Müşterilerimiz" } };
            }
        }

        public static Button BusinessPartner
        {
            get
            {
                return new Button() { Reply = new() { Id = "Main_BusinessPartner", Title = "🤝 İş Ortaklarımız", Description = "Tecrübeli iş ortaklarımız" } };
            }
        }

        public static Button Products
        {
            get
            {
                return new Button() { Reply = new() { Id = "Main_Products", Title = "🚀 Ürünlerimiz", Description = "Ürünlerimiz hakkında bilgi alın" } };
            }
        }

        public static Button DemoRequest
        {
            get
            {
                return new Button() { Reply = new() { Id = "Main_DemoRequest", Title = "👨‍💻 Demo Talep Edin", Description = "Ürünlerimiz hakkında daha detaylı bilgi için bir demo talep edin" } };
            }
        }

        public static Button ContactUs
        {
            get
            {
                return new Button() { Reply = new() { Id = "ContactUs", Title = "📧 Bize Ulaşın", Description = "İletişim bilgilerimiz" } };
            }
        }

        public static Button ForgetMe
        {
            get
            {
                return new Button() { Reply = new() { Id = "forget_me", Title = "🙋‍ Beni Unut", Description = "Gizliliğinize önem veriyoruz.Kişisel verilerinizi anonimleştirin." } };
            }
        }

        public static Button CXPerium
        {
            get
            {
                return new Button() { Reply = new() { Id = "Products_PollBot", Title = "📊 CXPerium" } };
            }
        }

        public static Button Zozi360
        {
            get
            {
                return new Button() { Reply = new() { Id = "Products_Zozi", Title = "🤖 Zozi 360" } };
            }
        }

        public static Button Zozi360Presentation
        {
            get
            {
                return new Button() { Reply = new() { Id = "Zozi360_Presentation", Title = "🔖 Sunum Dosyası" } };
            }
        }

        public static Button MeetingRequest
        {
            get
            {
                return new Button() { Reply = new() { Id = "MeetingRequest", Title = "📅 Toplantı Talep Et" } };
            }
        }

        public static Button UseCase
        {
            get
            {
                return new Button() { Reply = new() { Id = "Use_Case", Title = "🎥 Örnek Süreç" } };
            }
        }

        public static Button BecomePartner
        {
            get
            {
                return new Button() { Reply = new() { Id = "BecomePartner", Title = "İş Ortağımız Olun" } };
            }
        }

        public static Button TransferToRepresentative
        {
            get
            {
                return new Button() { Reply = new() { Id = "TrasnferToRepresentative", Title = "💬 Canlı Destek", Description = "👩‍ Müşteri temsilcimize bağlanın." } };
            }
        }
    }
}
