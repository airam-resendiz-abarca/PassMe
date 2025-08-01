using CommunityToolkit.Maui.Views;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;

using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Storage;

#if ANDROID

using System.IO;
using Android.OS;
using Android.App;

#endif


namespace passwordreminder;

public partial class MainPage : ContentPage
{/* Paguina principal de la aplicacion */
    int count = 0;

    string json_file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Passwords.json");//"P:\\passwordreminder\\passwordreminder\\Passwords.json";
    List<password_gui> list_of_passwords = null;
    public IBluetoothService _bluetoothService;
    public bool connected;
    //__________________________________________________________________________________
    public MainPage()
    {
        /*Muestra y genera la lista de contraseñas en caso de que no este hecha*/
        InitializeComponent();

        list_of_passwords = new List<password_gui>();
    }

    private async void Add_New_Password(object sender, EventArgs e)
    {/* Agrega una nueva contraseña, regenera la lista de contraseñas y la agrega la archivo */

        await Show_popup();
        gen_Pass_List();
        CreateRUD();
        GC.Collect();

    }

    private async void Copy_Clipboard(Password_page sender)
    {/* Mueve la contraseña al portapapeles */
        
       
            // Copia el texto al portapapeles
            await Clipboard.SetTextAsync(sender.password);

            // Muestra un Toast+++++++++++++++++++++++++++
            Toast toast = new Toast() {
                Text = "Contraseña copiada en portapapeles"
            };

            await toast.Show();

    }

    private async void SendTo(Password_page sender)
    {/* Mueve la contraseña al portapapeles */


        // Copia el texto al portapapeles
        bool status = _bluetoothService.SendMessage(sender.password);

        // Muestra un Toast+++++++++++++++++++++++++++

        if (status)
        {
            Toast toast = new Toast()
            {
                Text = "Contraseña enviada"
            };

            await toast.Show();
        }
        else
        {
            Toast toast = new Toast()
            {
                Text = "Ocurrio un error al enviar"
            };

            await toast.Show();
        }
        

    }


    private async Task Show_popup()
    {/* Muestra el popup para colocar los datos de la contraseña*/

        var Width = this.Width;
        var height = this.Height;
        double[] variable = { Width, height };

        var popup = new PopupPage(variable);
        var new_password = await this.ShowPopupAsync(popup);
        if (new_password is not null)
        {


            password_gui nuevo = (password_gui)new_password;
            list_of_passwords.Add(nuevo);
        }


    }

    private async Task Show_popup(password_gui update)
    {/* Muestra el popup para cambiar los datos de la contraseña*/
        var Width = this.Width;
        var height = this.Height;
        double[] variable = { Width, height };
        var popup = new PopupPage(update, variable);
        var updated_password = await this.ShowPopupAsync(popup);
        if (updated_password is not null)
        {

            int indice = list_of_passwords.IndexOf(update);

            password_gui nuevo = (password_gui)updated_password;
            list_of_passwords[indice] = nuevo;
        }

    }

    private void CReadUDAsync(string archieve)
    {/* Lee los datos de las contraseñas en el documento de guardado */


        string json_text = File.ReadAllText(archieve);
        if (json_text == "")
        {
            return;
        }
        list_of_passwords = JsonSerializer.Deserialize<List<password_gui>>(json_text);

        gen_Pass_List();

    }

    private void CreateRUD()
    {/* Crea los datos de las contraseñas en el documento de guardado */
        string json = JsonSerializer.Serialize(list_of_passwords);
        File.WriteAllText(json_file, json);
    }

    private void CRUDelete(Password_page sender)
    {/* Borra la contraseña en el archivo de guardado */
        
        string ID = sender.id;
        password_gui del = null;
        foreach (password_gui passw in list_of_passwords)
        {
            if (passw.id == ID)
            {
                del = passw;
                break;
            }
        }

        if (del != null)
        {
            list_of_passwords.Remove(del);
            gen_Pass_List();
            CreateRUD();
        }


    }

    private async void CRUpdateD(Password_page sender)
    {/* Actualiza los datos en el archivo de guardado */
        string ID = sender.id;
        password_gui del = null;
        foreach (password_gui passw in list_of_passwords)
        {
            if (passw.id == ID)
            {
                del = passw;
                break;
            }
        }

        if (del != null)
        {
            await Show_popup(del);
            gen_Pass_List();
            CreateRUD();
        }
    }

    private void gen_Pass_List()
    {/* Genera la lista de contraseñas */
        VerticalStackLayout lista_pass = passwords;
        lista_pass.Children.Clear();
        
        foreach (password_gui passw in list_of_passwords)
        {

            Password_page nuevo = new Password_page(passw);
            nuevo.borrar += CRUDelete;
            nuevo.actualizar += CRUpdateD;
            nuevo.copiar += Copy_Clipboard;
            nuevo.send += SendTo;

            lista_pass.Children.Add(nuevo);
        }
    }

    private void search_pass_list(object sender, TextChangedEventArgs e)
    {/* Genera la lista de contraseñas */
        SearchBar busqueda = (SearchBar)sender;
        foreach (Password_page passw in passwords.Children )
        {
            if (passw.url.ToUpper().Contains(busqueda.Text.ToUpper()))
            {
                passw.IsVisible = true;
            }
            else
            {
                passw.IsVisible = false;
            }
            
        }
    }
#if ANDROID

    public string GetDownloadFolderPath()
    {
        Java.IO.File downloadsDir = Android.OS.Environment.GetExternalStoragePublicDirectory(Android.OS.Environment.DirectoryDownloads);
        return downloadsDir.AbsolutePath;
    }
#endif

    private async void export_button(object sender, EventArgs e)
    {
        try
        {



#if ANDROID
            var folder = GetDownloadFolderPath(); //folder_R.Folder;
#else

            var folder_R = await FolderPicker.PickAsync(default);

            if (folder_R.Folder == null)
            {
                await new Toast { Text = "No se seleccionó carpeta." }.Show();
                return;
            }

            var folder = folder_R.Folder.Path;
#endif
            string fecha = DateTime.Now.ToString("ddMMyy_HHmm");
            string json = JsonSerializer.Serialize(list_of_passwords);
            string path = Path.Combine(folder, $"respaldo_{fecha}.backup");

            File.WriteAllText(path, json);

            Toast toast = new Toast()
            {
                Text = $"Archivo creado en: {folder}"
            };

            await toast.Show();


        }
        catch (Exception ex)
        {
            Toast toast = new Toast()
            {
                Text = $"Error al exportar: {ex.Message}"
            };

            await toast.Show();
            return;
        }
    }

    private async void import_button(object sender, EventArgs e)
    {
        try
        {
            var archieve = await FilePicker.PickAsync();

            if(archieve == null)
            {
                return;
            }

            CReadUDAsync(archieve.FullPath);
            CreateRUD();

            Toast toast = new Toast()
            {
                Text = $"Importacion correcta"
            };

            await toast.Show();



        }
        catch (Exception ex)
        {

            Toast toast = new Toast()
            {
                Text = $"Fallo importacion: {ex.Message}"
            };

            await toast.Show();
            return;
        }
    }

    private async void ConnectTo(object sender, EventArgs e)
    {
        bool status = _bluetoothService.ConnectToDevice("Invernadero");
        connected = status;
        if (status)
        {
            Toast toast = new Toast()
            {
                Text = "Dispositivo Conectado"
            };

            await toast.Show();

            ButtonConnect.Text = "D";
            ButtonConnect.Clicked += DisconnectTo;

        }
        else
        {
            Toast toast = new Toast()
            {
                Text = "Fallo conexion"
            };

            await toast.Show();
        }
    }

    private async void DisconnectTo(object sender, EventArgs e)
    {
        bool status = _bluetoothService.DisconnectToDevice();
        connected = !status;
        if (status)
        {
            Toast toast = new Toast()
            {
                Text = "Dispositivo Desconectado"
            };

            await toast.Show();

            ButtonConnect.Text = "C";
            ButtonConnect.Clicked += ConnectTo;

        }
        else
        {
            Toast toast = new Toast()
            {
                Text = "Fallo desconexion"
            };

            await toast.Show();
        }
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        var tiktok = this.Handler.MauiContext.Services.GetService(typeof(IBluetoothService));
        if (tiktok != null)
        {
#if ANDROID
                _bluetoothService = (IBluetoothService)tiktok;
#endif
        }

        if (File.Exists(json_file))
        {
            CReadUDAsync(json_file);
        }
        else
        {
            File.CreateText(json_file);
        }


    }

}

public class password_gui
{
    public string id { get; set; }
    public string usuario { get; set; }
    public string password { get; set; }
    public string url { get; set; }
    public string Fecha { get; set; }
    public bool is_gened { get; set; }


    public password_gui() { }

    public password_gui(string id, string usuario, string password, string url, string fecha, bool is_gened)
    {/* Constructor donde se pasanlos datos de una contraseña */
        this.id = id;
        this.usuario = usuario;
        this.url = url;
        this.Fecha = fecha;

        this.password = Encriptar(password);
        this.is_gened = is_gened;



    }

    private string GetClave()
    {/* Obtiene la clave de encriptacion */
        using (var sha256 = SHA256.Create())
        {
            byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(this.Fecha));
            return Convert.ToBase64String(hash).Substring(0, 32);
        }
    }

    private string Encriptar(string mensaje)
    {/* Encrit¡pta la contraseña */
        Aes aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(GetClave());
        aes.IV = new byte[16];
        aes.GenerateIV();

        ICryptoTransform encriptador = aes.CreateEncryptor();
        byte[] mensajeBytes = Encoding.UTF8.GetBytes(mensaje);

        MemoryStream memoriaEncriptada = new MemoryStream();
        CryptoStream flujoEncriptado = new CryptoStream(memoriaEncriptada, encriptador, CryptoStreamMode.Write);

        flujoEncriptado.Write(mensajeBytes, 0, mensajeBytes.Length);
        flujoEncriptado.FlushFinalBlock();

        return Convert.ToBase64String(aes.IV.Concat(memoriaEncriptada.ToArray()).ToArray());
    }

    public string Desencriptar()
    {/* desencripta la contraseña */

        byte[] textoEncriptadoBytes = Convert.FromBase64String(this.password);

        byte[] vectorInicializacion = new byte[16];
        Array.Copy(textoEncriptadoBytes, vectorInicializacion, 16);

        byte[] mensajeCifrado = new byte[textoEncriptadoBytes.Length - 16];
        Array.Copy(textoEncriptadoBytes, 16, mensajeCifrado, 0, mensajeCifrado.Length);

        Aes aes = Aes.Create();
        aes.Key = Encoding.UTF8.GetBytes(GetClave());
        aes.IV = vectorInicializacion;

        ICryptoTransform desencriptador = aes.CreateDecryptor();

        MemoryStream memoriaDesencriptada = new MemoryStream();
        CryptoStream flujoDesencriptado = new CryptoStream(memoriaDesencriptada, desencriptador, CryptoStreamMode.Write);

        flujoDesencriptado.Write(mensajeCifrado, 0, mensajeCifrado.Length);
        flujoDesencriptado.FlushFinalBlock();

        byte[] mensajeDesencriptadoBytes = memoriaDesencriptada.ToArray();

        string mensaje = Encoding.UTF8.GetString(mensajeDesencriptadoBytes);

        return mensaje;

    }
}




