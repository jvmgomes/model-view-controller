using System;

namespace Observer_Pattern
{
    public class DataMeasuring
    {
        //classe que define o conjunto de informações em um rio
        public string RiverName { get; set; } = "";
        public double Temp { get; set; }
        public double Ph { get; set; }
        public double Umid { get; set; }
    }
}