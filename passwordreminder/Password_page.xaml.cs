namespace passwordreminder;

public partial class Password_page : ContentView
{
	public string id { get; set; } = "";
	public string usuario { get; set; } = "";
	public string url { get; set; } = "";

	

	public Password_page(password_gui data)
	{
        
        InitializeComponent();
		this.id = data.id;
		this.usuario = data.usuario;
		this.url = data.url;

        BindingContext = this;



    }

	public Button D_Boton()
	{
		return this.Borrar;
	}

    public Button Layout()
    {
        return this.copie;
    }

    public Button U_Boton()
    {
        return this.Editar;
    }
}