using System;

namespace probando_delegados
{

    delegate void delegado(); //Delegado

    //Programa
    class Program
    {
        static void Main(string[] args)
        {
            progreso miProgreso = new progreso();
            miProgreso.enProgreso();
        }
    }

    class progreso
    {
        trabajo tbj = new trabajo();

        public progreso() //Constructor
        {
            tbj = new trabajo();
        }

        public void enProgreso()
        {
            System.Console.WriteLine("VAMOS A PROBARLO");
            tbj.d += Informe1;
            tbj.d += Informe2;

            tbj.trabajando();
        }

        void Informe1()
        {
            string str = String.Format("Ya llevamos el {0}", tbj.trabajado);
            Console.WriteLine(str);
        }
        void Informe2()
        {
            Console.WriteLine("**");
        }
    }

    class trabajo
    {
        public delegado d; //Esto tiene que ser public para que otras clases lo puedan usar
        public int trabajado = 0;

        public trabajo()
        {
         
        }

        public void trabajando()
        {
            for (int i=0; i<=500; i++)
            {
                System.Threading.Thread.Sleep(1);
                switch (i)
                {
                    case 100:
                        trabajado = 100;
                        if (d != null)
                            d();
                        break;
                    case 200:
                        trabajado = 200;
                        if (d != null)
                            d();
                        break;
                    case 300:
                        trabajado = 300;
                        if (d != null)
                            d();
                        break;
                    case 400:
                        trabajado = 400;
                        if (d != null)
                            d();
                        break;
                    case 500:
                        trabajado = 500;
                        if (d != null)
                            d();
                        break;
                }
            }
        }
    }
}
