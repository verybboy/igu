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
using System.Collections.ObjectModel;

namespace WpfApplication1
{
    /// <summary>
    /// Lógica de interacción para Secundaria.xaml
    /// </summary>
    
    public class CambioSeleccionEventArgs : EventArgs 
    {
        public Figura figuraseleccionada { get; set; }
        public int indicefiguraseleccionada { get; set; }

        public CambioSeleccionEventArgs (Figura f, int i)
        {
            figuraseleccionada = f;
            indicefiguraseleccionada = i;
        }
    }
    
    
    public partial class Secundaria : Window
    {
        public event EventHandler<CambioSeleccionEventArgs> CambioSeleccion;

        ObservableCollection<Figura> listafiguras;

        public Secundaria(ObservableCollection<Figura> l)
        {
            InitializeComponent();
            listafiguras = l;
            tabla.ItemsSource = listafiguras;
        }

        void OnCambioSeleccion (CambioSeleccionEventArgs e) //Esto es para apuntar al 11 en el examen
        {
            if (CambioSeleccion!=null)
                CambioSeleccion(this, e);
        }

        private void tabla_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CambioSeleccionEventArgs misargs = new CambioSeleccionEventArgs
                ((Figura)tabla.SelectedItem, tabla.SelectedIndex);
            OnCambioSeleccion(misargs);

            if (tabla.SelectedItem!=null)
            {
                //  cajax.Text = ((Figura)tabla.SelectedItem).x.ToString();
                //  cajay.Text = ((Figura)tabla.SelectedItem).y.ToString();
                cajax.DataContext = tabla.SelectedItem;
                cajay.DataContext = tabla.SelectedItem;
                botonborrar.IsEnabled = true;
                botonmodif.IsEnabled = true;
            }
            else
            {
                cajax.DataContext = null;
                cajay.DataContext = null;
                botonborrar.IsEnabled = false;
                botonmodif.IsEnabled = false;

            }

        }

        private void Modif_Button_Click(object sender, RoutedEventArgs e)
        {
            // Si las cajas de texto están enlazadas con el element seleccionado, no hace falta hacer esto
            /*
            if (tabla.SelectedItem != null)
            {
                ((Figura)tabla.SelectedItem).x = Double.Parse(cajax.Text);
                ((Figura)tabla.SelectedItem).y = Double.Parse(cajay.Text);
            }
            */
        }
        private void Crear_Button_Click(object sender, RoutedEventArgs e)
        {
            Figura f = new Figura();
            listafiguras.Add(f);
        }
        private void Borrar_Button_Click(object sender, RoutedEventArgs e)
        {
            if (tabla.SelectedItem!=null)
               listafiguras.Remove((Figura)tabla.SelectedItem);
        }
    }
}
