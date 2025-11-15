using DHurtadoS6.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;

namespace DHurtadoS6.Views;

public partial class vEstudiante : ContentPage
{
	private const string URL = "http://192.168.0.1/wsestudiante/RestEstudiante.php";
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
}