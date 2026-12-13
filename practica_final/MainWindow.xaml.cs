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


namespace practica_final
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private GestionDatos cd = null; //Miembro de la clase ¿o atributo de clase?
        ObservableCollection<Hoja> listaHojas = new ObservableCollection<Hoja>();

        public MainWindow()
        {
            InitializeComponent();

            Hoja h1 = new Hoja("Hoja 1");
            h1.Puntos.Add(new Punto(1, 2));
            h1.Puntos.Add(new Punto(2, 4));
            listaHojas.Add(h1);

            Hoja h2 = new Hoja("Hoja 2");
            h2.Puntos.Add(new Punto(5, 10));
            h2.Puntos.Add(new Punto(6, 12));
            listaHojas.Add(h2);
        }

        private void Salir_click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void GestionarHojas_Click(object sender, RoutedEventArgs e)
        {
            if (cd == null) //Si no está abierta se crea
            {
                cd = new GestionDatos(listaHojas);
                cd.Owner = this; //Para que se cierre cuando está abierta y cerramos la ventana principal
                cd.Closed += Cd_Closed; //Se asigna un metodo al evento closed para que cuando se cierre la ventana, cd vuelva a estar a null 
                cd.Show(); //Ventana en modo no modal
            }
        }

        private void Cd_Closed (object sender, EventArgs e)
        {
            cd = null;
        }
    }
}
