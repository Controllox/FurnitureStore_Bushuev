using System;
using System.IO;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace FurnitureStore_Bushuev.Elements
{
    public partial class Item : UserControl
    {
        public Item(Classes.Item item)
        {
            InitializeComponent();
            if(item != null)
            {
                if (File.Exists(Directory.GetCurrentDirectory() + "/" + item.src))
                    iImage.Source = new BitmapImage(new Uri(Directory.GetCurrentDirectory() + "/" + item.src));
                iPrice.Content = item.price + " р.";
                iName.Content = item.name;
            }
        }
    }
}
