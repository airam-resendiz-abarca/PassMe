using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Devices;
using System.Text;

namespace passwordreminder;

public partial class PopupPage : Popup
{
    password_gui edit_create = null;
    private password_gui prev = null;

    public PopupPage(double [] size_app)
	{ /*Constructor para ingresar datos de una contraseña*/
        

        InitializeComponent();
        original_Colors(this.usuario);
        original_Colors(this.password);
        original_Colors(this.url);

        Popup_widget.Size = new Size() { Width = size_app[0] * 0.75, Height = size_app[1]*0.6 };
        

    }

    public PopupPage(password_gui started, double [] size_app)
    {/* Constructor para una contraseña con datos previos */
        this.prev = started;
        InitializeComponent();
        original_Colors(this.usuario);
        original_Colors(this.password);
        original_Colors(this.url);

        this.usuario.Text = prev.usuario ;
        string passw = prev.Desencriptar();
        
        this.url.Text = prev.url;

        if (started.is_gened)
        {
            Create.IsChecked = true;
            this.password.Text = passw.Substring(0, passw.Length - 9);
            
        }
        else
        {
            this.password.Text = passw;
        }

        Popup_widget.Size = new Size() { Width = size_app[0] * 0.75, Height = size_app[1] * 0.6 };


    }



    private void Cancel_Clicked(object sender, EventArgs e)
    {/* Cerrar  */
		Close(edit_create);
    }

    private void original_Colors(Entry field) 
    {//Cambiar colores de la interfaz si estan debidamente requisitados
        field.BackgroundColor = Color.FromRgb(174, 248, 255);
        field.TextColor = Color.FromRgb(0, 0, 0);
    }

    private void altered_Colors(Entry field)
    {//Cambiar colores de la interfaz si no estan debidamente requisitados
        field.BackgroundColor = Color.FromRgb(255, 0, 0);
        field.TextColor = Color.FromRgb(255, 255, 255);
    }

    private void OK_Clicked(object sender, EventArgs e)
    {//Comprueba si los datos estan correctos y regresa la contraseña como un objeto
        string usuario = this.usuario.Text;
        string password = this.password.Text;
        string url = this.url.Text;

        

        

        if (!is_Complete()) 
        {
            string resultado;
            string Fecha;
            string password_g;
            

            if (this.prev is null)
            {
                
                resultado = gen_password();
                Fecha = DateTime.Now.ToString("dd/MM/yy-HH:mm:ss:ff");
                
            }
            else
            {
                resultado = this.prev.id;
                Fecha = this.prev.Fecha;
                
            }

            if(Create.IsChecked)
            {
                password_g = this.password.Text + resultado.ToString();
            }
            else
            {
                password_g = this.password.Text;
            }
            edit_create = new password_gui(
                resultado.ToString(),
                usuario,
                password_g,
                url,
                Fecha,
                Create.IsChecked
                );
            Close(edit_create);
        }


    }

    private string gen_password()
    {//Funcion para generar una contraseña
        const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnpqrstuvwxyz123456789";
        DateTime now = DateTime.Now;

        string signos = "!$*+=%";

        var random = new Random();
        return
            caracteres[now.Day].ToString() +
            caracteres[now.Month].ToString() +
            caracteres[now.Year % 100].ToString() +
            caracteres[now.Hour].ToString() +
            caracteres[now.Minute].ToString() +
            caracteres[now.Second].ToString() +
            (now.Millisecond % 100).ToString() +
            signos[random.Next(signos.Length)].ToString();
    }

    private bool is_Complete()
    {//Comprueba que los campos esten correctamente llenados
        bool red_Flag = false;

        string usuario = this.usuario.Text;
        string password = this.password.Text;
        string url = this.url.Text;

        if (String.IsNullOrWhiteSpace(usuario))
        {
            altered_Colors(this.usuario);
            red_Flag = true;
        }
        else { original_Colors(this.usuario); }

        if (String.IsNullOrWhiteSpace(password))
        {
            altered_Colors(this.password);
            red_Flag = true;
        }
        else { original_Colors(this.password); }

        if (String.IsNullOrWhiteSpace(url))
        {
            altered_Colors(this.url);
            red_Flag = true;
        }
        else
        {
            original_Colors(this.url);
        }

        return red_Flag;
    }

    private void Create_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {//Cambia el estatus si la contraseña se genera o se ingresa manualmente
        password.Text = "";
        if (Create.IsChecked)
        {
            password.MaxLength = 7;
            
        }
        else
        {
            password.MaxLength = 100;
        }
    }
}