using System.Globalization;
using System.Collections.Generic;
using Microsoft.Maui.Controls;

namespace ConversorMoedas
{
    public partial class MainPage : ContentPage
    {
        private readonly Dictionary<string, decimal> _toBRLb = new()
        {
            { "USD", 5.25m },
            { "EUR", 5.60m },
            { "JPY", 6.20m },
            { "BRL", 1.00m },
        };

        private readonly Dictionary<string, string> _cultureByCurrency = new()
        {
            { "USD", "en-US" },
            { "EUR", "fr-FR" },
            { "JPY", "ja-JP" },
            { "BRL", "pt-BR" },
        };

        public MainPage()
        {
            InitializeComponent();
            InitDefaults();
        }

        void InitDefaults() //serve para inicializar os valores padrão dos pickers e labels
        {
            FromPicker.SelectedIndex = IndexOf(FromPicker, "BRL"); // serve para definir o valor padrão do FromPicker como "BRL"
            ToPicker.SelectedIndex = IndexOf(ToPicker, "USD");

            InfoLabel.Text = "Taxas de câmbio aproximadas apenas para fins educacionais.";
            ResultLabel.Text = string.Empty; // serve para limpar o texto do ResultLabel

        }

        int IndexOf(Picker picker, string item) => picker.Items.IndexOf(item); // serve para retornar o índice do item especificado no picker

        void OnInverterClicked(object? sender, EventArgs e)
        {
            var formIndex = FromPicker.SelectedIndex; // serve para armazenar o índice selecionado do FromPicker em uma variável temporária
            FromPicker.SelectedIndex = ToPicker.SelectedIndex; // serve para definir o índice selecionado do FromPicker como o índice selecionado do ToPicker
            ToPicker.SelectedIndex = formIndex;
        }

        void OnPickerChanged(object? sender, EventArgs e)
        {
            ResultLabel.Text = string.Empty; // serve para limpar o texto do ResultLabel quando o valor selecionado em qualquer um dos pickers for alterado
        }

        void OnAmountChanged(object? sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AmountEntry.Text))
            {
                InfoLabel.Text = "Por favor, insira um valor numérico para converter.";

            }
        }

            async void OnConverterClicked(object sender, EventArgs e) // serve para lidar com o evento de clique do botão de conversão
            {
                try
                {
                    var from = GetFrom(); // serve para obter o valor selecionado do FromPicker
                    var to = GetTo();

                    if (string.IsNullOrWhiteSpace(AmountEntry.Text))
                    {
                        await DisplayAlert("Atenção", "Informe um número valido.", "OK");
                        return;

                    }

                    if (!decimal.TryParse(AmountEntry.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount) || (amount < 0))// serve para tentar converter o texto inserido no AmountEntry para um valor decimal
                    {
                        await DisplayAlert("Atenção", "Valor Inválido", "OK");

                        return;
                    }
                    var result = Convert(from, to, amount); // serve para converter o valor inserido de uma moeda para outra

                    var culture = new CultureInfo(_cultureByCurrency[to]); // serve para obter a cultura da moeda de destino

                    var formated = result.ToString("C", culture); // serve para formatar o valor convertido como moeda

                    ResultLabel.Text = $"{amount} {from}= {formated}"; // serve para exibir o valor convertido no ResultLabel
                }

                catch (Exception ex) // serve para capturar qualquer exceção que ocorra durante o processo de conversão
                {
                    await DisplayAlert("Erro", $"Falha ao converter: {ex.Message}", "OK");
                }
            }

            decimal Convert(string from, string to, decimal amount) // serve para converter o valor inserido de uma moeda para outra
            {
                if (from == to) return amount; // serve para retornar o valor inserido se as moedas de origem e destino forem iguais

                var brl = amount * _toBRLb[from]; // SERVE PARA CONVERTER O VALOR INSERIDO PARA BRL
                var result = brl / _toBRLb[to]; // Serve para converter o valor em BRL para a moeda de destino
                return decimal.Round(result, 4); // serve para arredondar o valor convertido para 4 casas decimais
            }
        
            string? GetFrom() => FromPicker.SelectedIndex >= 0 ? FromPicker.Items[FromPicker.SelectedIndex] : null; // serve para obter o valor selecionado do FromPicker

            string? GetTo() => ToPicker.SelectedIndex >= 0 ? ToPicker.Items[ToPicker.SelectedIndex] : null;

        }
    }


                

                
            
        
    

