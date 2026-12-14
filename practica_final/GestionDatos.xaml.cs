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

        public event EventHandler<CambioSeleccionEventArgs> CambioSeleccion; //Evento para que interactue la ventana de gestionDatos con la MainWindow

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
                hojaSeleccionada.Nombre = cajaNombre.Text; //Hay una llamada del metodo On cuando se hace un set del nombre
                //probando.Children.Remove(etiqueta);
            }
            /*else
            {
                etiqueta.Content = "Selecciona una hoja y escribe su nuevo nombre";
            }*/
        }

        private void listaHojas_SelectionChanged(object sender, SelectionChangedEventArgs e) //Que sucede cuando seleccionamos una hoja, declarado en la propiedad SelectionChanged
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

            CambioSeleccionEventArgs misArgs = new CambioSeleccionEventArgs(hojaSeleccionada); //Se instancia esa clase Event Args para almacenar la hoja

            OnCambioSeleccion(misArgs); // Y es ese objeto el que se pasa al metodo q notifica que se han cambiado
        }

        private void AñadirPunto_Click(object sender, RoutedEventArgs e)
        {
            Hoja hojaSeleccionada = (Hoja)listaHojas.SelectedItem;

            if (hojaSeleccionada != null)
            {
                double x, y;

                if (double.TryParse(cajaX.Text, out x) && double.TryParse(cajaY.Text, out y))
                {
                    Punto nuevoPunto = new Punto(x, y);

                    hojaSeleccionada.Puntos.Add(nuevoPunto);
                }
            }
        }

        private void EliminarPunto_Click(object sender, RoutedEventArgs e)
        {
            Hoja hojaSeleccionada = (Hoja)listaHojas.SelectedItem;
            Punto puntoSeleccionado = (Punto)listaPuntos.SelectedItem;

            if (hojaSeleccionada != null && puntoSeleccionado != null)
            {
                hojaSeleccionada.Puntos.Remove(puntoSeleccionado);
            }
        }

        private void ModificarPunto_Click(object sender, RoutedEventArgs e)
        {
            Punto puntoSeleccionado = (Punto)listaPuntos.SelectedItem;

            if (puntoSeleccionado != null)
            {
                double x, y;

                if(double.TryParse(cajaX.Text, out x) && double.TryParse(cajaY.Text, out y))
                {
                    puntoSeleccionado.X = x;
                    puntoSeleccionado.Y = y;
                }
            }
        }

        void OnCambioSeleccion(CambioSeleccionEventArgs e) //Metodo para registrar el cambio de selecion
        {
            if (CambioSeleccion != null)
            {
                CambioSeleccion(this, e);
            }
        }

    }

    //Clase para gestionar los eventos entre ventanas
    public class CambioSeleccionEventArgs : EventArgs
    {
        public Hoja HojaSeleccionada { get; set; }

        public CambioSeleccionEventArgs(Hoja h)
        {
            HojaSeleccionada = h;
        }
    }

}
