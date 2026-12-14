using FormaGeometriche;
using System;

namespace FormeGeometriche
{
    public class Quadrato : FiguraGeometrica
    {
        private double lato;
        public Quadrato(double lato)
        {
            this.lato = lato;
        }

        public double   CalcolaPerimetro()
        {
            return lato * 4;

        }
        public double CalcolaArea()
        {
            return lato * lato;
        }
        public class Cerchio : FiguraGeometrica
        {
            
            private double raggio;

            public Cerchio(double raggio)
            {
             this.raggio = raggio;
            }
            public double CalcolaPerimetro()
            {

                return 2 * Math.PI * raggio;

            }

            public double CalcolaArea() {

                return Math.PI * raggio * raggio;
            
            }
        }

        public class TriangoloEquilatero : FiguraGeometrica
        {

            private double lato;

            public TriangoloEquilatero(double lato)
            {
                this.lato= lato;
            }
            public double CalcolaPerimetro()
            {

                return lato * 3;

            }

            public double CalcolaArea()
            {

                return (Math.Sqrt(3) / 4) * lato * lato;

            }

        }

        public class Esagono : FiguraGeometrica
        {

            private double lato;

            public Esagono(double lato)
            {
                this.lato = lato;
            }
            public double CalcolaPerimetro()
            {

                return lato * 6;

            }

            public double CalcolaArea()
            {

                return  6 * (Math.Sqrt(3) / 4) * lato * lato;

            }


        }
    }



}