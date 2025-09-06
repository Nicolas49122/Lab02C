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
    /// Lógica de interacción para VentanaMantenimiento.xaml
    /// </summary>
    public partial class VentanaMantenimiento : Window
    {
        public VentanaMantenimiento()
        {
            InitializeComponent();
        }

        private void btnConductores_Click(object sender, RoutedEventArgs e)
        {
            FormularioConductores conductores = new FormularioConductores();
            conductores.Show();
        }

        private void btnTransportistas_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void btnCamiones_Click(object sender, RoutedEventArgs e)
        {
            FormularioCamiones camiones = new FormularioCamiones();
            camiones.Show();
        }

        private void btnProductos_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
