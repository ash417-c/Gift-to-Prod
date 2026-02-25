using Gift_to_Prod.ViewModel;

namespace Gift_to_Prod
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
            this.BindingContext = new NotesViewModel();


        }
    }
}
