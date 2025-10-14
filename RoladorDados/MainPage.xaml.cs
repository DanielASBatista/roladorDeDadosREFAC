using RoladorDados.Models;

namespace RoladorDados
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private void RolarDadoBtn_Clicked(object sender, EventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(QteLadosPck.SelectedItem);
                Dado dado = new Dado(n);
                dado.Rolar();
                NumSorteadoLbl.Text = Convert.ToString(dado.LadoSorteado);
            }
            catch (System.Exception)
            {
                DisplayAlert("Vacilou!", "Você precisa escolher uma quantidade de lados.", "Desculpe, Aroldinho.");
            }

        }
    }

}
