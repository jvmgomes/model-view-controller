using System;

namespace Observer_Pattern
{
    class Test
    {
        static void Main(String[] args)
        {
            Pcd tapajos = new Pcd("Tapajós");
            Pcd solimoes = new Pcd("Solimões");
            Pcd negro = new Pcd("Negro");
            tapajos.addObserver(new University ("Unifesp"));
            tapajos.addObserver(new University ("Usp"));
            tapajos.addObserver(new University ("Unip"));
            negro.addObserver(new University ("Ufrj"));
            negro.addObserver(new University ("Usp"));
            solimoes.addObserver(new University ("Unip"));
            solimoes.addObserver(new University ("Unifesp"));

            // -----------------------------
            // mudando informações
            var sistema = new SistemaMonitoramento();

            sistema.coletarDados(tapajos);
            sistema.coletarDados(negro);
            sistema.coletarDados(solimoes);
        }
    }
}