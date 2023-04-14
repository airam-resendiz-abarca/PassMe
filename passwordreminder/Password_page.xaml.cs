namespace passwordreminder;

public partial class Password_page : ContentView
{
	public string id { get; set; } = "";
	public string usuario { get; set; } = "";
	public string url { get; set; } = "";
    public string password { get; set; } = "";

    private string openeye = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources\\Images\\openeye.svg");
    private string closedeye = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources\\Images\\closedeye.svg");



    public Password_page(password_gui data)
	{

        

        InitializeComponent();
		this.id = data.id;
		this.usuario = data.usuario;
		this.url = data.url;
        this.password = data.Desencriptar();

        BindingContext = this;
        Eye.Source = closedeye;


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

    private void ImageButton_Clicked(object sender, EventArgs e)
    {
        bool vis = Pass.IsVisible;
        Pass.IsVisible = !vis;
        if (vis) {
            Eye.Source = closedeye;
        }
        else
        {
            Eye.Source = openeye;
        }
    }
}