using WkHtmlToPdfDotNet.Contracts;

namespace WkHtmlToPdfDotNet
{
    public class WatermarkSettings : ISettings
    {
        public bool Enabled { get; set; }

        public string Text { get; set; } = "order not payed";

        public bool ApplyToLocalFilePages { get; set; } = true;
    }
}
