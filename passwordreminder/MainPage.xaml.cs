using Microsoft.Maui.Controls;
using System.Runtime.CompilerServices;
using System.IO;
using CommunityToolkit.Maui.Views;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;

using System.Reflection;
using CommunityToolkit.Maui.Alerts;

namespace passwordreminder;

public partial class MainPage : ContentPage
{
	int count = 0;

    string json_file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Passwords.json");//"P:\\passwordreminder\\passwordreminder\\Passwords.json";
    List <password_gui> list_of_passwords = null;
    List<Password_page> password_pages = null;

	public MainPage()
	{
        InitializeComponent();

        list_of_passwords = new List<password_gui>();
        password_pages = new List<Password_page>();

        if (File.Exists(json_file))
        {
            CReadUD();
            gen_Pass_List();
        }
        else
        {
            

            File.CreateText(json_file);
            Last_Button();
        }

		

    }

	private async void Add_New_Password(object sender, EventArgs e)
	{

        await Show_popup();
        gen_Pass_List();
        CreateRUD();
        
	}

    private async void Copy_Clipboard(object sender, EventArgs e)
    {
        Button sender_B = (Button)sender;
        string ID = sender_B.ClassId.Substring(1);
        password_gui del = null;
        foreach (password_gui passw in list_of_passwords)
        {
            if (passw.id == ID)
            {
                del = passw;
            }
        }

        if (del != null)
        {
            string textoACopiar = del.Desencriptar(); // Establece el texto a copiar

            // Copia el texto al portapapeles
            await Clipboard.SetTextAsync(textoACopiar);

            // Muestra un Toast+++++++++++++++++++++++++++
            Toast toast = new Toast() {
                Text = "Contraseña copiada en portapapeles"
            };
            
            await toast.Show();
            
        }
        
    }

    private async Task Show_popup() 
    {

        var Width = this.Width;
        var height = this.Height;
        double[] variable = { Width, height };

        var popup = new PopupPage(variable);
        var new_password = await this.ShowPopupAsync(popup);
        if(new_password is not null) 
        {
            
            
            password_gui nuevo = (password_gui)new_password;
            list_of_passwords.Add(nuevo);
        }
        
    }

    private async Task Show_popup(password_gui update)
    {
        var Width = this.Width;
        var height = this.Height;
        double[] variable = { Width, height };
        var popup = new PopupPage(update,variable);
        var updated_password = await this.ShowPopupAsync(popup);
        if (updated_password is not null)
        {

            int indice = list_of_passwords.IndexOf(update);

            password_gui nuevo = (password_gui)updated_password;
            list_of_passwords[indice] = nuevo;
        }

    }

    private void CReadUD()
	{
        

        string json_text = File.ReadAllText(json_file);
        if(json_text == "")
        {
            return;
        }
        list_of_passwords = JsonSerializer.Deserialize<List<password_gui>>(json_text);
		

        
    }

    private void CreateRUD()
    {
        string json = JsonSerializer.Serialize(list_of_passwords);
        File.WriteAllText(json_file, json);
    }

    private void CRUDelete(object sender, EventArgs e)
    {
        Button sender_B = (Button)sender;
        string ID =  sender_B.ClassId.Substring(1);
        password_gui del = null;
        foreach (password_gui passw in list_of_passwords)
        {
            if(passw.id == ID)
            {
                del = passw;
            }
        }

        if (del != null)
        {
            list_of_passwords.Remove(del);
            gen_Pass_List();
            CreateRUD();
        }


    }

    private async void CRUpdateD(object sender, EventArgs e)
    {
        Button sender_B = (Button)sender;
        string ID = sender_B.ClassId.Substring(1);
        password_gui del = null;
        foreach (password_gui passw in list_of_passwords)
        {
            if (passw.id == ID)
            {
                del = passw;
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
    {
        VerticalStackLayout lista_pass = this.FindByName<VerticalStackLayout>("passwords");
        lista_pass.Children.Clear();
        password_pages.Clear();
        foreach (password_gui passw in list_of_passwords)
        {
            
            Password_page nuevo = new Password_page(passw);
            Button delete = nuevo.D_Boton();
            Button update = nuevo.U_Boton();
            Button texto = nuevo.Layout();
            texto.Clicked += Copy_Clipboard;
            delete.Clicked += CRUDelete;
            update.Clicked += CRUpdateD;
            lista_pass.Children.Add(nuevo);
        }

        Last_Button();
    }

    private void Last_Button()
    {
        VerticalStackLayout lista_pass = this.FindByName<VerticalStackLayout>("passwords");
        Button new_pass = new Button();
        new_pass.Text = "+ Agregar nueva contraseña";
        Color border_color = new Color(0, 0, 255);
        new_pass.BorderColor = border_color;
        new_pass.BorderWidth = 3;
        new_pass.BackgroundColor = new Color(255, 255, 255);
        new_pass.Margin = new Thickness(15, 10, 15, 10);
        new_pass.TextColor = border_color;
        new_pass.Clicked += Add_New_Password;
        lista_pass.Children.Add(new_pass);
    }
}

public class password_gui
{
	public string id {  get; set; }
	public string usuario { get; set; }
	public string password { get; set; }
    public string url { get; set; }
    public string Fecha { get; set; }
    public bool is_gened { get; set; }
    
    
    public password_gui() { }

    public password_gui(string id, string usuario, string password , string url, string fecha,bool is_gened)
    {
        this.id = id;
        this.usuario = usuario;
        this.url = url;
        this.Fecha = fecha;
        
        this.password = Encriptar(password);
        this.is_gened = is_gened;



    }

    private string GetClave()
    {
        using (var sha256 = SHA256.Create())
        {
            byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(this.Fecha));
            return Convert.ToBase64String(hash).Substring(0, 32);
        }
    }

    private string Encriptar(string mensaje)
    {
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
    {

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

