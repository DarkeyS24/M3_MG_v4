using System.Text;
using System.Text.Json;
using M3_MG_v4.Models;
#if ANDROID
using Android.Media;
#endif

namespace M3_MG_v4;

public partial class RegisterPage : ContentPage
{
    private readonly HttpClient http;

	public RegisterPage(HttpClient http)
	{
		InitializeComponent();
        this.http = http;
        SetComboBox();
	}

    private void SetComboBox()
    {
        entryPicker.Items.Add("Selecione");
        entryPicker.Items.Add("Idoso");
        entryPicker.Items.Add("Cuidador");
        entryPicker.SelectedIndex = 0;

        //var response = await http.GetAsync("Servicos");
        //if (response.IsSuccessStatusCode)
        //{
        //    var content = response.Content.ReadAsStringAsync();
        //    var srvicos = JsonSerializer.Deserialize<List<Servico>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true});

        //    entryPicker.ItemsSource.Add("Selecione");
        //    foreach (var item in srvicos.Select(s => s.Nome).ToList())
        //    {
        //        entryPicker.ItemsSource.Add(item);
        //    }
        //}
    }

    public class PessoaDTO
    {
        public string Nome { get; set; } = null!;

        public string? Telefone { get; set; }
    }

    public class UsuarioDTO
    {
        public int Id { get; set; }
        public string Login { get; set; } = null!;

        public string SenhaHash { get; set; } = null!;

        public string Perfil { get; set; } = null!;
    }

    public class ClienteDTO
    {
        public int Id { get; set; }
        public DateOnly DataNascimento { get; set; }

        public string Cpf { get; set; } = null!;

        public int? ResponsavelId { get; set; }
    }

    private async void OnClickToSave(object sender, EventArgs e)
    {
        if (!EmptyFields())
        {
            PessoaDTO pessoa= new PessoaDTO 
            {
                Nome = entryNome.Text,
                Telefone = entryTel.Text
            };

            var boolJson = JsonSerializer.Serialize(entryCpf.Text);
            var response = await http.PostAsync($"Usuarios/IsCpf?cpf={entryCpf.Text}", new StringContent(boolJson, System.Text.Encoding.UTF8, "application/json"));
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var boolean = JsonSerializer.Deserialize<bool>(content);

                if (!boolean)
                {
                    var pJson = JsonSerializer.Serialize(pessoa);
                    response = await http.PostAsync("Pessoas", new StringContent(pJson, System.Text.Encoding.UTF8, "application/json"));
                    if (response.IsSuccessStatusCode)
                    {

                        labelCpf.IsVisible = false;
                        frameCpf.BorderColor = Colors.Black ;
                        content = await response.Content.ReadAsStringAsync();
                        var p = JsonSerializer.Deserialize<Pessoa>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true});

                        Preferences.Default.Set("PessoaId", p.Id);

                        UsuarioDTO usuario = new UsuarioDTO
                        {
                            Id = p.Id,
                            Login = entryCpf.Text,
                            Perfil = entryPicker.SelectedItem.ToString(),
                            SenhaHash = entrySenha.Text
                        };

                        ClienteDTO cliente = new ClienteDTO
                        {
                            Id = p.Id,
                            Cpf = entryCpf.Text,
                            DataNascimento = DateOnly.FromDateTime(entryNasc.Date),
                            ResponsavelId = null
                        };

                        var cJson = JsonSerializer.Serialize(cliente);
                        var uJson = JsonSerializer.Serialize(usuario);

                        response = await http.PostAsync("Usuarios", new StringContent(uJson, System.Text.Encoding.UTF8, "application/json"));
                        if (response.IsSuccessStatusCode)
                        {
                            
                            response = await http.PostAsync("Clientes", new StringContent(cJson, System.Text.Encoding.UTF8, "application/json"));
                            if (response.IsSuccessStatusCode)
                            {
                                await Shell.Current.GoToAsync("//ListPage");
                            }
                        }
                    }
                    else
                    {
                        await DisplayAlert("Erro", "Ocoreeu um problema ao cadastrar usuario, tente novamente mais tarde","Ok");
                    }
                }
                else
                {
                    labelCpf.IsVisible = true;
                    frameCpf.BorderColor = Colors.Red;
                }
            }
        }
    }

    private bool EmptyFields()
    {
        var value = true;

        if (entryPicker.SelectedIndex == 1)
        {

            if (entryNasc.Date.AddYears(65) < DateTime.Now)
            {
                labelNasc.IsVisible = false;
                frameNasc.BorderColor = Colors.Black;
                value = false;
            }
            else
            {
                labelNasc.IsVisible = true;
                frameNasc.BorderColor = Colors.Red;
                value = true;
            }

            value = OtherFields(value);
        }
        else if (entryPicker.SelectedIndex == 2)
        {
            if (entryNasc.Date.AddYears(18) < DateTime.Now)
            {
                labelNasc.IsVisible = false;
                frameNasc.BorderColor = Colors.Black;
            }
            else
            {
                labelNasc.IsVisible = true;
                frameNasc.BorderColor = Colors.Red;
                value = true;
            }

            value = OtherFields(value);
        }
        else 
        {
            labelPicker.IsVisible = true;
            framePicker.BorderColor = Colors.Red;
            value = true;
        }
        return value;
    }

    private bool OtherFields(bool v)
    {
        var value = v;
        if (!string.IsNullOrWhiteSpace(entryNome.Text))
        {
            labelNome.IsVisible = false;
            frameNome.BorderColor = Colors.Black;
            value = false;
        }
        else
        {
            labelNome.IsVisible = true;
            frameNome.BorderColor = Colors.Red;
            value = false;
        }

        if (!string.IsNullOrWhiteSpace(entryCpf.Text) && entryCpf.Text.Length == 11)
        {
            labelCpf.IsVisible = false;
            frameCpf.BorderColor = Colors.Black;
            value = false;
        }
        else
        {
            labelCpf.IsVisible = true;
            frameCpf.BorderColor = Colors.Red;
            value = false;
        }

        if (!string.IsNullOrWhiteSpace(entryTel.Text))
        {
            labelTel.IsVisible = false;
            frameTel.BorderColor = Colors.Black;
            value = false;
        }
        else
        {
            labelTel.IsVisible = true;
            frameTel.BorderColor = Colors.Red;
            value = false;
        }

        if (!string.IsNullOrWhiteSpace(entrySenha.Text))
        {
            labelSenha.IsVisible = false;
            frameSenha.BorderColor = Colors.Black;
            value = false;
        }
        else
        {
            labelSenha.IsVisible = true;
            frameSenha.BorderColor = Colors.Red;
            value = false;
        }

        if (!string.IsNullOrWhiteSpace(entryReSenha.Text) && entryReSenha.Text == entrySenha.Text)
        {
            labelReSenha.IsVisible = false;
            frameReSenha.BorderColor = Colors.Black;
            value = false;
        }
        else
        {
            labelReSenha.IsVisible = true;
            frameReSenha.BorderColor = Colors.Red;
            value = false;
        }

        return value;
    }

    private async void OnClickToLogin(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//LoginPage");
    }

    private async void Tap(object sender, TappedEventArgs e)
    {
        #if ANDROID
        var context = Android.App.Application.Context;
        var media = MediaPlayer.Create(context, Resource.Raw.alarm);
        media.Start();
        #endif
        await Shell.Current.GoToAsync("//LoginPage");
    }
}