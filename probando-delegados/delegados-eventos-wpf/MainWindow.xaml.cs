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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace delegados_eventos_wpf
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    /// 

    delegate void delegado(int x);
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void MiBoton_Click(object sender, RoutedEventArgs e)
        {
            progreso miProgreso = new progreso(this);
            descarga miDescarga = new descarga();
            TextBlock descargaFinalizada = new TextBlock();

            miDescarga.miDelegado += miProgreso.infoProgreso;

            await miDescarga.descargando();

            descargaFinalizada.Text = "DESCARGA FINALIZADA";
            descargaFinalizada.Background = Brushes.Green;
            //descargaFinalizada.HorizontalAlignment = HorizontalAlignment.Center;
            miStackPanel.Children.Add(descargaFinalizada);
        }
    }

    class progreso
    {
        MainWindow ventana;

        public progreso(MainWindow v)
        {
            ventana = v;
        }

        public void infoProgreso(int x)
        {
            TextBlock miTextBlock = new TextBlock();
            miTextBlock.Text = String.Format("{0}", x);
            miTextBlock.Background = Brushes.Green;
            //miTextBlock.HorizontalAlignment = HorizontalAlignment.Center;

            ventana.miStackPanel.Children.Add(miTextBlock);
        }
    }

    class descarga
    {
        public descarga()
        {

        }

        public delegado miDelegado;

        public async Task descargando()
        {

            for (int i = 0; i <= 500; i++)
            {
                await Task.Delay(10);
                switch (i)
                {
                    case 100:
                        if (miDelegado != null)
                            miDelegado(i);
                        break;
                    case 200:
                        if (miDelegado != null)
                            miDelegado(i);
                        break;
                    case 300:
                        if (miDelegado != null)
                            miDelegado(i);
                        break;
                    case 400:
                        if (miDelegado != null)
                            miDelegado(i);
                        break;
                    case 500:
                        if (miDelegado != null)
                            miDelegado(i);
                        break;
                }
            }
        }
    }
}
