using CadastroEventos;
using CadastroEventos.Models;

namespace EtecCadastroEventos;

public partial class CadastrarEventoPage : ContentPage
{
    public CadastrarEventoPage()
	{
		InitializeComponent();
	}

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        var evento = new Evento
        {
            CustoPorParticipante = Convert.ToDouble(CustoParticipante.Text),
            DataInicio = DataInicio.Date,
            DataTermino = DataFim.Date,
            Local = LocalEvento.Text,
            Nome = NomeEvento.Text,
            NumeroParticipantes = Convert.ToInt32(stp_participantes.Value) 
        };
        await Navigation.PushAsync(new ResumoPage()
            {
                BindingContext = evento
            }
        );
    }
}