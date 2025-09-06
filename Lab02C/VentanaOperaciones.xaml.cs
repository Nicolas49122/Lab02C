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
    /// Lógica de interacción para VentanaOperaciones.xaml
    /// </summary>
    public partial class VentanaOperaciones : Window
    {
        public VentanaOperaciones()
        {
            InitializeComponent();
        }

        private void btnIngresos_Click(object sender, RoutedEventArgs e)
        {
            FormularioIngresos ingresos = new FormularioIngresos();
            ingresos.Show();
        }

        private void btnSalida_Click(object sender, RoutedEventArgs e)
        {
            FormularioSalida salida = new FormularioSalida();
            salida.Show();
        }
    }
}
