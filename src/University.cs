using System;

namespace Observer_Pattern
{   
    public class University : IObserver
    {
        private string universityName = "";

        public University(String name)
        {
            setUniversityName(name);
        }

        public void setUniversityName(String name)
        {
            this.universityName = name;
        }

        public string getUniversityName()
        {
            return universityName;
        }
        //mudança, agora o sistema busca de uma classe que organiza as informações do rio e cada rio possui um objeto data
        public void update (DataMeasuring data)
        {
            Console.WriteLine("Medições da " + universityName);
            Console.WriteLine("Rio monitorado: " + data.RiverName);
            Console.WriteLine("Temperatura Celsius: " + data.Temp);
            Console.WriteLine("Ph da água: " + data.Ph);
            Console.WriteLine("Umidade do ar: " + data.Umid + "%");
            Console.WriteLine("\n");
        
        
        }
    }
}