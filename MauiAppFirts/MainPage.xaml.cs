namespace MauiAppFirts
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {

                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);

                string message = "";

                if (etanol <= (gasolina * 0.7))
                {
                    message = "O etanol esta compensando.";
                }

                else
                {
                    message = " A gasolina esta compensando";
                }

                DisplayAlertAsync("Cauculado", message, "Ok");

            }
            catch (Exception ex) 
            {
                DisplayAlertAsync("Ops", ex.Message, "Fechar");
            }
        }
    }
}
