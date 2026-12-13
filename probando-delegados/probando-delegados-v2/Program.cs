using System;

namespace probando_delegados
{

    delegate void delegado(int x); //Delegado

    //Programa
    class Program
    {
        static void Main(string[] args)
        {
            trabajo miTrabajo = new trabajo();
            progreso miProgreso = new progreso();

            miTrabajo.miDelegado += miProgreso.Informe1;
            miTrabajo.miDelegado += miProgreso.Informe2;

            miTrabajo.trabajando();
        }
    }

    class progreso
    {

        public progreso() //Constructor
        {

        }

        public void Informe1(int x)
        {
            string str = String.Format("Ya llevamos el {0}", x);
            Console.WriteLine(str);
        }
        public void Informe2(int x)
        {
            Console.WriteLine("**");
        }
    }

    class trabajo
    {
        public delegado miDelegado; //Esto tiene que ser public para que otras clases lo puedan usar
        public int trabajado = 0;

        public trabajo()
        {

        }

        public void trabajando()
        {
            for (int i = 0; i <= 500; i++)
            {
                System.Threading.Thread.Sleep(1);
                switch (i)
                {
                    case 100:
                        trabajado = 100;
                        if (miDelegado != null)
                            miDelegado(trabajado);
                        break;
                    case 200:
                        trabajado = 200;
                        if (miDelegado != null)
                            miDelegado(trabajado);
                        break;
                    case 300:
                        trabajado = 300;
                        if (miDelegado != null)
                            miDelegado(trabajado);
                        break;
                    case 400:
                        trabajado = 400;
                        if (miDelegado != null)
                            miDelegado(trabajado);
                        break;
                    case 500:
                        trabajado = 500;
                        if (miDelegado != null)
                            miDelegado(trabajado);
                        break;
                }
            }
        }
    }
}
