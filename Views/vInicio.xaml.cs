namespace lgavidiaS1.Views;

public partial class vInicio : ContentPage
{
    public vInicio()
    {
        InitializeComponent();
    }


    private void txtCI_TextChanged(object sender, TextChangedEventArgs e)
    {
        string texto = txtCI.Text;
        string filtrado = new string(texto.Where(char.IsDigit).ToArray());
        if (texto != filtrado)
        {

            DisplayAlert("ERROR", "SOLO ES PERMITIDO NUMEROS VERIFIQUE. ", "OK");
            txtCI.Text = filtrado;
            txtCI.CursorPosition = filtrado.Length;

        }

    }

    private void btnGuardar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtCI.Text))
            {
                DisplayAlert("Error", "INGRESA DATOS, CAMPOS VACIOS !!!..", "Ok");
                return;
            }

            int identificacion = int.Parse(txtCI.Text);
            string mensaje = $"Bienvenido {identificacion}\n";
            DisplayAlert("Resultado", mensaje, "Cerrar");
        }
        catch (FormatException)
        {
            DisplayAlert("Error", "Formato de cédula incorrecto", "Ok");
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", $"Error: {ex.Message}", "Ok");
        }

    }
}