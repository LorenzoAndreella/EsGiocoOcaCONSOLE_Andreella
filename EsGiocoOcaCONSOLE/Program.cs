namespace EsGiocoOcaCONSOLE
{
    class Program
    {
        static void Main(string[] args)
        {
            CTabellone tabellone = new CTabellone();
            tabellone.Messaggio += OnMessaggio;
            
            Console.WriteLine("Benvenuti al Gioco dell'Oca!");

            int numeroGiocatori = NumeroGiocatori();
            for (int i=0; i < numeroGiocatori; i++)
            {
                string nomeGiocatore = NomeGiocatore(i + 1);
                tabellone.Giocatori.Add(new CGiocatore(nomeGiocatore));
            }
            
            //tabellone.Giocatori.Add(new CGiocatore("Giocatore 1"));
            //tabellone.Giocatori.Add(new CGiocatore("Giocatore 2"));
            //tabellone.Giocatori.Add(new CGiocatore("Giocatore 3"));

            while (!tabellone.Finita)
            {
                tabellone.Turno();
                Console.WriteLine();
                Console.ReadLine();
            }
        }
    
        static void OnMessaggio(object? sender, string testo)
        {
            Console.WriteLine(testo);
            Console.ReadLine();
        }

        public static int NumeroGiocatori()
        {
            int numeroGiocatori;
            do
            {
                Console.WriteLine("Quanti giocatori partecipano? (2-4): ");
            } while (!int.TryParse(Console.ReadLine(), out numeroGiocatori) || numeroGiocatori < 2 || numeroGiocatori > 4);
            return numeroGiocatori;
        }
        
        public static string NomeGiocatore(int numeroGiocatore)
        {
            string? nome;
            do
            {
                Console.WriteLine($"Inserisci il nome del giocatore {numeroGiocatore}: ");
                nome = Console.ReadLine();
            } while (nome == null || string.IsNullOrWhiteSpace(nome));
            return nome;
        }
        
    }
}
