using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pruebas_finales
{
    class Porcentaje : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private double pC;

        public Porcentaje(double porcentaje)
        {
            PorcentajeCompletado = porcentaje;
        }

        public double PorcentajeCompletado
        {
            get
            {
                return pC;
            }
            set
            {
                pC = Math.Round(value, 2);
                OnPropertyChanged("PorcentajeCompletado");
            }
        }

        void OnPropertyChanged(string propertyName)
        {
            if(PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
