using System;

namespace ProyectoMonitoreo
{
    class Medicion
    {
        private int cpu;
        private double ram;
        private double temperatura;

        public bool Conectada { get; set; }
        public DateTime Fecha { get; set; }

        public int Cpu
        {
            get { return cpu; }
            set
            {
                if (value < 0 || value > 100)
                    throw new Exception("CPU fuera de rango");

                cpu = value;
            }
        }

        public double Ram
        {
            get { return ram; }
            set
            {
                if (value < 0 || value > 100)
                    throw new Exception("RAM fuera de rango");

                ram = value;
            }
        }

        public double Temperatura
        {
            get { return temperatura; }
            set
            {
                if (value < 0)
                    throw new Exception("Temperatura inválida");

                temperatura = value;
            }
        }

        public Medicion(int cpu,
                         double ram,
                         double temperatura,
                         bool conectada)
        {
            Cpu = cpu;
            Ram = ram;
            Temperatura = temperatura;
            Conectada = conectada;
            Fecha = DateTime.Now;
        }
    }
}