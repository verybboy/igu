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
using System.Collections.ObjectModel;

namespace EnlaceTabla
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ObservableCollection<Amigo> listaamigos;
        public MainWindow()
        {
            InitializeComponent();
            listaamigos = new ObservableCollection<Amigo>();
            lista.ItemsSource = listaamigos;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Amigo amigo = new Amigo(Caja1.Text, Caja2.Text, 25);
            listaamigos.Add(amigo);
           
        }

        private void lista_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {
            /* Cada vez que se selecciona un elemento, se muestra en la etiqueta de abajo su edad */
            Amigo amigo = (Amigo)lista.SelectedItem;
            if (amigo != null)
            {
                /* Al seleccionar un elemento de la tabla se muestra en la etiqueta de abajo la edad 
                 * correspondiente al elemento.
                 * Además, para probar cómo funciona la modificación de las propiedades, hacemos que 
                 * cuando se seleccione un elemento se incremente su edad */
                amigo.Edad += 10;     // Modificamos cualquier propiedad del elemento seleccionado
                CajaSalida.Content = amigo.Edad;
                /* En este caso,  como Amigo implementa la interfaz INotifyPropertyChanged, el cambio
                 * del valor de Edad se verá reflejado en la tabla de modo inmediato
                 * Para probarlo, añadir un par de elementos a la tabla y seleccionarlos
                 * de modo alternativo
                 */

            }

        }
    }
}
