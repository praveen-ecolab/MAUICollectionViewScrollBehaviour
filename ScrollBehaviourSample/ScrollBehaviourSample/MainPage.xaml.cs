namespace ScrollBehaviourSample;

public partial class MainPage : ContentPage
{


	MainViewModel viewModel;
	public MainPage()
	{
		InitializeComponent();
		BindingContext = viewModel = new MainViewModel();
	}

	private void btnLoadData_Clicked(object sender, EventArgs e)
	{
		if (viewModel != null)
		{
			if (viewModel.LoadDataCommand.CanExecute(null))
			{
				viewModel.LoadDataCommand.Execute(null);
			}
		}
    }
}
