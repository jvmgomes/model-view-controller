using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;

namespace Observer_Pattern
{
    public class Subject
    {
        private List<IObserver> universities = new List<IObserver>();

        public void addObserver(IObserver university)
        {
            universities.Add(university);
        }

        public void removeObserver(IObserver university)
        {
            universities.Remove(university);
        }
        // mudança, agora o objeto data, de cada rio é passado como parâmetro, assim atualizamos os observers com os dados e não com o subject
        //além disso é manifestado aqui a relação de inversão de controle, quando há uma nova medição é chamado notifyUniverisities, o observer é notificado
        // acontecendo a inversão de controle, à medida que eles são notificados, os observers não consultam o subject
        public void notifyUniversities(DataMeasuring data)
        {
            foreach (IObserver obs in universities)
            {
                obs.update(data);
            }
        }
    }
}