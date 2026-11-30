using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;
using System.ComponentModel;

namespace WpfApplication1
{
    public enum Figuras { rectangulo, elipse };
    public class Figura : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        double x_, y_;

        public Figuras tipo { get; set; }
        public double x //Lo ideal es que als propiedades sean en mayúscula
        {
            get { return x_; } 
            set {x_ = value; OnPropertyChanged ("x");}
        }
        public double y 
        {
            get { return y_; }
            set { y_ = value; OnPropertyChanged("y"); } 
        }
        public int deltax { get; set; } //Son propiedad que no notifican los camios, es decir, no está en la tabla. Si está en la tabla sí necesita el PropertyChanged
        public int deltay { get; set; }
        public Shape fig { get; set; } 
        public Color color;

        public Figura()
        {
            Random rand = new Random();
            x = rand.Next(200);
            y = rand.Next(200);
            deltax = rand.Next(10);
            deltay = rand.Next(10);
            color = new Color();
            color.A = 255;
            color.B = (byte)rand.Next(255);
            color.G = (byte)rand.Next(255);
            color.R = (byte)rand.Next(255);
            tipo = (Figuras)rand.Next(2);
            if (tipo == Figuras.rectangulo) fig = new Rectangle();
            else fig = new Ellipse();
            fig.Fill = new SolidColorBrush(color);
            fig.Height = rand.Next(10, 20);
            fig.Width = rand.Next(10, 20);
            fig.Tag = this; //Etiqueta dentro del fig donde podemos hacer referencia a lo que queramos, en este caso a la figura para luego borrarla
        }

        public Figura(int maxx, int maxy)
        {
            Random rand = new Random();
            x = rand.Next(maxx);
            y = rand.Next(maxy);
            deltax = rand.Next(10);
            deltay = rand.Next(10);
            color = new Color();
            color.A = 255;
            color.B = (byte)rand.Next(255);
            color.G = (byte)rand.Next(255);
            color.R = (byte)rand.Next(255);
            tipo = (Figuras)rand.Next(2);
            if (tipo == Figuras.rectangulo) fig = new Rectangle();
            else fig = new Ellipse();
            fig.Fill = new SolidColorBrush(color);
            fig.Height = rand.Next(10, 20);
            fig.Width = rand.Next(10, 20);
            fig.Tag = this; //Etiqueta dentro del fig donde podemos hacer referencia a lo que queramos, en este caso a la figura para luego borrarla
        }

        void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }


        public void mueve(double ancho, double alto)
        {
            if (deltax > 0)
                if (x + deltax + fig.Width < ancho) x += deltax;
                else
                {
                    x = ancho - fig.Width;
                    deltax *= -1;
                }
            else
                if (x + deltax > 0) x += deltax;
                else
                {
                    x = 0;
                    deltax *= -1;
                }

            if (deltay > 0)
                if (y + deltay + fig.Height < alto) y += deltay;
                else
                {
                    y = alto - fig.Height;
                    deltay *= -1;
                }
            else
                if (y + deltay > 0) y += deltay;
                else
                {
                    y = 0;
                    deltay *= -1;
                }

        }

    }
}
