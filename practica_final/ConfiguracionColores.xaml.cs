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

namespace practica_final
{
    /// <summary>
    /// Lógica de interacción para ConfiguracionColores.xaml
    /// </summary>
    public partial class ConfiguracionColores : Window
    {
        public ConfiguracionColores()
        {
            InitializeComponent();
        }

        private void Aceptar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Cancelar_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        public Color ColorPolilinea
        {
            get
            {
                return Color.FromRgb(
                    (byte)Math.Round(rojoPolilinea.Value),
                    (byte)Math.Round(verdePolilinea.Value),
                    (byte)Math.Round(azulPolilinea.Value));
            }

            set
            {
                rojoPolilinea.Value = value.R;
                verdePolilinea.Value = value.G;
                azulPolilinea.Value = value.B;
            }
        }

        public Color ColorBarras
        {
            get
            {
                return Color.FromRgb(
                    (byte)Math.Round(rojoBarras.Value),
                    (byte)Math.Round(verdeBarras.Value),
                    (byte)Math.Round(azulBarras.Value));
            }

            set
            {
                rojoBarras.Value = value.R;
                verdeBarras.Value = value.G;
                azulBarras.Value = value.B;
            }
        }
    }
}
