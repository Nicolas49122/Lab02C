using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lab02C
{
    /// <summary>
    /// Lógica de interacción para MenuPrincipal.xaml
    /// </summary>
    public partial class MenuPrincipal : Window
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnOperaciones_Click(object sender, RoutedEventArgs e)
        {
            VentanaOperaciones operaciones = new VentanaOperaciones();
            operaciones.Show();
        }

        private void btnMantenimiento_Click(object sender, RoutedEventArgs e)
        {
            VentanaMantenimiento mantenimiento = new VentanaMantenimiento();
            mantenimiento.Show();
        }

        private void btnReportes_Click(object sender, RoutedEventArgs e)
        {
            MenuPrincipal menu = new MenuPrincipal();
            menu.Show();
        }
    }
}
