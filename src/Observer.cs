using System;

namespace Observer_Pattern
{
    public interface IObserver
    { 
        //mudança, interface agora exige o objeto data como parâmetro
        public void update (DataMeasuring data)  ;
    }
}