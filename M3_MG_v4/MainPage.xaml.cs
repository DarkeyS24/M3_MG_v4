using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using M3_MG_v4.Models;

namespace M3_MG_v4
{
    public partial class MainPage : ContentPage
    {
        private readonly HttpClient http;

        public MainPage(HttpClient http)
        {
            InitializeComponent();
            this.http = http;
        }

        public class UserAuth
        {
            public string CPF { get; set; }
            public string Senha { get; set; }
        }

        private async void OnClickToLogin(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(entryLogin.Text) || string.IsNullOrWhiteSpace(entrySenha.Text))
            {
                await DisplayAlert("Dados invalidos","CPF ou Senha invalida", "Ok");
                return;
            }
            else
            {   
                UserAuth auth = new UserAuth 
                {
                    CPF = entryLogin.Text,
                    Senha = entrySenha.Text
                };
                var json = JsonSerializer.Serialize(auth);

                var response = await http.PostAsync("Usuarios/IsUser", new StringContent(json, Encoding.UTF8, "application/json"));
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var usuario = JsonSerializer.Deserialize<Usuario>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true});

                    Preferences.Default.Set("PessoaId", usuario.Id);
                    if (usuario.Perfil == "Idoso")
                    {
                        await Shell.Current.GoToAsync("//IdosoPage");
                    }
                    else
                    {
                        await Shell.Current.GoToAsync("//CuidadorPage");
                    }
                }
                else
                {
                    await DisplayAlert("Credenciais invalidas", "Usuario não encontrado", "Ok");
                }
            }
        }

        private async void OnClickToRegister(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//RegisterPage");
        }
    }

}
