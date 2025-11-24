using DHurtadoS6.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Text;



namespace DHurtadoS6.Views;

public partial class vEstudiante : ContentPage
{
	private const string URL = "http://172.20.224.1/wsestudiante/RestEstudiante.php";
	private readonly HttpClient cliente = new HttpClient();
	private ObservableCollection<Estudiante> _estudiante;

	public async void Mostrar() 
		{
			var content = await cliente.GetStringAsync(URL);
			List<Estudiante> mostrarest = JsonConvert.DeserializeObject<List<Estudiante>>(content);
			_estudiante = new ObservableCollection<Estudiante>(mostrarest);
			listaEstudiantes.ItemsSource = _estudiante;	
		}
	public vEstudiante()
	{

		InitializeComponent();
		Mostrar();
        

    }

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        var seleccionado = listaEstudiantes.SelectedItem as Estudiante;
        if (seleccionado == null)
        {
            await DisplayAlert("Aviso", "Seleccione un estudiante para actualizar.", "OK");
            return;
        }

        

        try
        {
            
            string json = JsonConvert.SerializeObject(seleccionado);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            
            var response = await cliente.PutAsync($"{URL}?id={seleccionado.codigo}", content);

            if (response.IsSuccessStatusCode)
            {
                await DisplayAlert("Correcto", "Estudiante actualizado correctamente.", "OK");
                Mostrar(); 
            }
            else
            {
                await DisplayAlert("Error", "No se pudo actualizar el estudiante.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void  btnEliminar_Clicked(object sender, EventArgs e)
    {
        var seleccionado = listaEstudiantes.SelectedItem as Estudiante;
        if (seleccionado == null)
        {
            await DisplayAlert("Aviso", "Seleccione un estudiante para eliminar.", "OK");
            return;
        }

        bool confirma = await DisplayAlert("Confirmar",
            $"¿Desea eliminar al estudiante {seleccionado.nombre}?",
            "Sí", "No");

        if (!confirma)
            return;

        try
        {
            
            var response = await cliente.DeleteAsync($"{URL}?id={seleccionado.codigo}");

            if (response.IsSuccessStatusCode)
            {
                
                _estudiante.Remove(seleccionado);
                await DisplayAlert("Correcto", "Estudiante eliminado.", "OK");
            }
            else
            {
                await DisplayAlert("Error", "No se pudo eliminar el estudiante.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}
    
