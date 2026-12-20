
using Microsoft.UI.Xaml;
using System;

namespace ModelloApplicazione
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            AppWindow.Resize(
                new Windows.Graphics.SizeInt32(850, 600));

            AppWindow.SetIcon(
                System.IO.Path.Combine(
                    AppContext.BaseDirectory,
                    "Assets",
                    "flag.ico"));

            RootFrame.Navigate(typeof(MainPage));
        }
    }
}
