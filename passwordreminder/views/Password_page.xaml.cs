namespace passwordreminder;

public partial class Password_page : ContentView
{
	public string id { get; set; } = "";
	public string usuario { get; set; } = "";
	public string url { get; set; } = "";
    public string password { get; set; } = "";

    public delegate void onDelete(Password_page password);
    public onDelete borrar {  get; set; }

    public delegate void onUpdate(Password_page password);
    public onUpdate actualizar { get; set; }

    public delegate void onCopy(Password_page password);
    public onCopy copiar { get; set; }

    public delegate void onSend(Password_page password);
    public onSend send { get; set; }

    public Password_page(password_gui data)
	{

        

        InitializeComponent();
		this.id = data.id;
		this.usuario = data.usuario;
		this.url = data.url;
        this.password = data.Desencriptar();

        BindingContext = this;


    }

    public void D_Boton(object sender, EventArgs e)
    {
        if (borrar != null)
        {
            borrar(this);
        }

    }

    public void Send_Button(object sender, EventArgs e)
	{
        if (send != null)
        {
            send(this);
        }
		
	}

    public void Layout(object sender, EventArgs e)
    {
        if (copiar != null)
        {
            copiar(this);
        }
    }

    public void U_Boton(object sender,EventArgs e)
    {
        if (actualizar != null)
        {
            actualizar(this);
        }
    }

    private void ImageButton_Clicked(object sender, EventArgs e)
    {
        bool vis = Pass.IsVisible;
        
        Pass.IsVisible = !vis;
        if (vis) {
            Eye.Source = ImageSource.FromFile("closedeye.png");
        }
        else
        {
            Eye.Source = ImageSource.FromFile("openeye.png");
            
        }
    }
}