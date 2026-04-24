using System;

namespace Observer_Pattern
{
    public class Pcd : Subject
    {

        private string riverName;

        public Pcd(String name)
        {
            this.riverName = name;
        }

        public string getRiverName()
        {
            return riverName;
        }
        private double temp;
        private double ph;
        private double umid_ar;

        public double getTemp()
        {
            return temp;
        }

        public double getPh()
        {
            return ph;
        }
        public double getUmid()
        {
            return umid_ar;
        }

        public void setTemp(double temp)
        {
            this.temp = temp;
        }
        public void setPh(double ph)
        {
            this.ph = ph;
        }
        public void setUmid(double umid_ar)
        {
            this.umid_ar = umid_ar;
        }

        //mudança, agora novaMedição chama notifyUniversities, gerando consistencia de dados, antes os próprios sets faziam isso
        public void novaMedicao(double temp, double ph, double umid)
        {
            this.temp = temp;
            this.ph = ph;
            this.umid_ar = umid;

            var data = new DataMeasuring
            {
                RiverName = riverName,
                Temp = temp,
                Ph = ph,
                Umid = umid_ar
            };

            notifyUniversities(data);
        }
    }
}