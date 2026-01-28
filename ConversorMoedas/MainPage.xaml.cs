namespace ConversorMoedas
{
    public partial class MainPage : ContentPage
    {
        private readonly Dictionary<string, decimal> _toBRLb = new()
        {
            { "USD", 5.25m },
            { "EUR", 5.60m },
            { "JPY", 6.20m },
            { "BRL", 4.38m },
        };

        private readonly Dictionary<string, string> _cultureCurrency = new()
        {
            { "USD", "en-US" },
            { "EUR", "fr-FR" },
            { "JPY", "ja-JP" },
            { "BRL", "pt-BR" },
        };

        public MainPage()
        {
            InitializeComponent();
        }

       
    }
}
