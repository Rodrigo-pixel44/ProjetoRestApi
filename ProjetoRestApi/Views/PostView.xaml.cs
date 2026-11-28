namespace ProjetoRestApi.Views;

public partial class PostView : ContentPage
{
	public PostView()
	{
		InitializeComponent();
		this.BindingContext = new PostViewModel();
	}
}