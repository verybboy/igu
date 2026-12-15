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

namespace pruebas_finales
{
    /// <summary>
    /// Lógica de interacción para CDConfiguracion.xaml
    /// </summary>
    public partial class CDConfiguracion : Window
    {
        public int Velocidad;

        public event EventHandler<VelociodadArg> eventoVelocidad;

        //EVENTO CANCELAR DESCARGA
        public event EventHandler<CancelarArg> eventoCancelar;

        public CDConfiguracion(int velocidad)
        {
            InitializeComponent();

            Velocidad = velocidad;
            sliderVelocidad.Value = (double)Velocidad;
            etiquetaVelocidad.Content = Velocidad.ToString();
            //etiquetaValorSlider.Content = Velocidad.ToString();
            etiquetaValorSlider.Content = sliderVelocidad.Value.ToString();

            if (Velocidad == 0)
            {
                botonParar.IsEnabled = false;
                botonAplicar.IsEnabled = false;
                sliderVelocidad.IsEnabled = false;
                botonReanudar.IsEnabled = true;
            }
            else
            {
                botonParar.IsEnabled = true;
                botonAplicar.IsEnabled = true;
                sliderVelocidad.IsEnabled = true;
                botonReanudar.IsEnabled = false;
            }
        }

        public class VelociodadArg : EventArgs
        {
            public int valor { get; set; }

            public VelociodadArg(int v)
            {
                valor = v;
            }
        }

        void OnEventoVelocidad(VelociodadArg e)
        {
            if (eventoVelocidad != null)
            {
                eventoVelocidad(this, e);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            VelociodadArg velocidadArg = new VelociodadArg(Velocidad);

            Velocidad = (int)sliderVelocidad.Value;
            velocidadArg.valor = Velocidad;
            etiquetaVelocidad.Content = Velocidad.ToString();
            OnEventoVelocidad(velocidadArg);
        }

        private void SliderVelocidad_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

        }

        private void cambioValor_Slider(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if(etiquetaValorSlider != null)
            {
                etiquetaValorSlider.Content = sliderVelocidad.Value.ToString();
            }
        }

        private void pararDescarga_Click(object sender, RoutedEventArgs e)
        {
            VelociodadArg velocidadArg = new VelociodadArg(Velocidad);

            Velocidad = 0;
            etiquetaVelocidad.Content = Velocidad.ToString();
            velocidadArg.valor = Velocidad;
            OnEventoVelocidad(velocidadArg);

            botonParar.IsEnabled = false;
            botonAplicar.IsEnabled = false;
            sliderVelocidad.IsEnabled = false;
            botonReanudar.IsEnabled = true;
        }

        private void reanudarDescarga_Click(object sender, RoutedEventArgs e)
        {
            if (Velocidad == 0)
            {
                VelociodadArg velocidadArg = new VelociodadArg(Velocidad);

                Velocidad = (int)sliderVelocidad.Value;
                velocidadArg.valor = Velocidad;
                etiquetaVelocidad.Content = Velocidad.ToString();
                OnEventoVelocidad(velocidadArg);

                botonParar.IsEnabled = true;
                botonAplicar.IsEnabled = true;
                sliderVelocidad.IsEnabled = true;
                botonReanudar.IsEnabled = false;
            }
        }

        public class CancelarArg : EventArgs
        {
            public Boolean Valor { get; set; }

            public CancelarArg(Boolean b)
            {
                Valor = b;
            }
        }

        void OnEventoCancelar(CancelarArg e)
        {
            if (eventoCancelar != null)
            {
                eventoCancelar(this, e);
            }
        }

        //EVENTO CANCELAR
        private void cancelarDescargar_Click(object sender, RoutedEventArgs e)
        {
            CancelarArg cancelar = new CancelarArg(true);
            OnEventoCancelar(cancelar);
        }
    }
}
