using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GreenSteam.Views.Components
{
    /// <summary>
    /// Логика взаимодействия для Title.xaml
    /// </summary>
    public partial class Title : UserControl
    {
        public Title()
        {
            InitializeComponent();
        }
        private Window GetWindow => Window.GetWindow(this);
        public void CustomMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (GetWindow == null) return;

            if (e.ClickCount == 2) MaximizeCheck();
            else if (e.LeftButton == MouseButtonState.Pressed) GetWindow.DragMove();
        }
        public void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (GetWindow == null) return;
            GetWindow.WindowState = WindowState.Minimized;
        }
        public void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            MaximizeCheck();
        }
        public void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            GetWindow?.Close();
        }
        public void MaximizeCheck()
        {
            if(GetWindow == null) return;
            if (GetWindow.WindowState == WindowState.Maximized)
            {
                GetWindow.WindowState = WindowState.Normal;
                MaximizeButton.Content = "▢";
            }
            else
            {
                GetWindow.WindowState = WindowState.Maximized;
                MaximizeButton.Content = "❐";

            }
          
        }
    }
}
