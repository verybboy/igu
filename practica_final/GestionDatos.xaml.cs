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

namespace practica_final
{
    /// <summary>
    /// Lógica de interacción para GestionDatos.xaml
    /// </summary>
    public partial class GestionDatos : Window
    {
        ObservableCollection<Hoja> coleccionHojas; //En el constructor se hace referencia al objeto compartido y sirve para que los metodos que declaremos puedan acceder a la colección
        
        public GestionDatos(ObservableCollection<Hoja> hojas) //El constructor del CD de gestión de datos tiene que recibir la lista de figuras
        {
            InitializeComponent();

            coleccionHojas = hojas; //Simplemente referencia el mismo objeto, no crea uno nuevo

            listaHojas.ItemsSource = coleccionHojas; //Esto lo hacemos para que el {Binding Nombre} sepa de donde coger el Nomrbe
        }

        private void AñadirHoja_Click(object sender, RoutedEventArgs e)
        {
            if (cajaNombre.Text != "")
            {
                Hoja nuevaHoja = new Hoja(cajaNombre.Text);
                coleccionHojas.Add(nuevaHoja);
            }
        }

        private void EliminarHoja_Click(object sender, RoutedEventArgs e)
        {
            Hoja hojaSeleccionada = (Hoja)listaHojas.SelectedItem; //Esto es una conversión explicita (casting)

            if(hojaSeleccionada != null)
            {
                coleccionHojas.Remove(hojaSeleccionada);
            }
        }

        private void ModificarHoja_Click(object sender, RoutedEventArgs e)
        {
            Hoja hojaSeleccionada = (Hoja)listaHojas.SelectedItem;

            /* Label etiqueta = new Label();
            etiqueta.Foreground = Brushes.Red;
            probando.Children.Add(etiqueta); */

            if (hojaSeleccionada != null && cajaNombre.Text != "")
            {
                hojaSeleccionada.Nombre = cajaNombre.Text;
                //probando.Children.Remove(etiqueta);
            }
            /*else
            {
                etiqueta.Content = "Selecciona una hoja y escribe su nuevo nombre";
            }*/
        }

        private void listaHojas_SelectionChanged(object sender, SelectionChangedEventArgs e) //Que sucede cuando seleccionamos una hoja
        {
            Hoja hojaSeleccionada = (Hoja)listaHojas.SelectedItem;

            if(hojaSeleccionada != null)
            {
                listaPuntos.ItemsSource = hojaSeleccionada.Puntos;
            }
            else
            {
                listaPuntos.ItemsSource = null;
            }
        }
    }
}
