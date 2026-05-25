using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace esercitazione2Branch
{
    public class Libro
    {
        
        public string Autore { get; set; }
        public string Titolo { get; set; }
        public int AnnoPubblicazione { get; set; }
        public string Editore { get; set; }
        public int NumeroPagine { get; set; }

        
        public Libro(string autore, string titolo, int annoPubblicazione, string editore, int numeroPagine)
        {
            Autore = autore;
            Titolo = titolo;
            AnnoPubblicazione = annoPubblicazione;
            Editore = editore;
            NumeroPagine = numeroPagine;
        }

        
        public override string ToString()
        {
            return $"Titolo: {Titolo} | Autore: {Autore} | Anno: {AnnoPubblicazione} | Editore: {Editore} | Pagine: {NumeroPagine}";
        }

        
        public string ReadingTime()
        {
            if (NumeroPagine < 100)
            {
                return "1h";
            }
            else if (NumeroPagine >= 100 && NumeroPagine <= 200)
            {
                return "2h";
            }
            else
            {
                return "Superiore alle 2 ore";
            }
        }
    }
}
