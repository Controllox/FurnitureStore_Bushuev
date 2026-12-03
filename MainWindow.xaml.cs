using System.Windows;
using System.Windows.Controls;
namespace FurnitureStore_Bushuev
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            OpenPage(new Pages.Main());
        }
        public void OpenPage(Page _page)
        {
            frame.Navigate(_page);
        }
    }
}
