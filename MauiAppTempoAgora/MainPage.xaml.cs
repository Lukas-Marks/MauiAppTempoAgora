using System.Threading.Tasks;
using MauiAppTempoAgora.Models;
using MauiAppTempoAgora.Services;


namespace MauiAppTempoAgora
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                if(!string.IsNullOrEmpty(txt_cidade.Text))
                {
                    Tempo? t = await DataService.GetPrevisao(txt_cidade.Text);

                    if (t != null)
                    {
                        string dados_previsao = "";
                        dados_previsao = $"Latitude: {t.lat} \n" +
                                           $"Longitude: {t.lon} \n" +
                                           $"Nascer do Sol: {t.sunrise} \n" +
                                           $"Por do sol: {t.sunset} \n" +
                                           $"Temp Max: {t.temp_max} \n" +
                                           $"temp Min: {t.temp_min} \n" +
                                           $"Descrição do tempo: {t.description} \n" +
                                            $"Velocidade do vento: {t.speed} \n" +
                                            $"Visibilidade: {t.visibility} \n";


                        lbl_res.Text = dados_previsao;

                    }
                    else
                    {
                        lbl_res.Text = "Cidade não encontrada";
                    }
                }
                else
                {
                    lbl_res.Text = "Preencha a Cidade";
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("OPS", ex.Message, "OK");
            }
        }
    }
}
