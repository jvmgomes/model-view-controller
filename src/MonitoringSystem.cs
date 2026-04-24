using System;

namespace Observer_Pattern
{
    public class SistemaMonitoramento
    {
        private Random random = new Random();

        public void coletarDados(Pcd pcd)
        {
            // simulando dados em um intervalo para cada rio
            double temp = random.Next(20, 35);
            double ph = 6.5 + random.NextDouble(); 
            double umid = random.Next(70, 95);

            pcd.novaMedicao(temp, ph, umid);
        }
    }
}