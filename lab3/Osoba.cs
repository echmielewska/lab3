using System;

namespace lab3
{
    [Serializable]
    public class Osoba
    {
        public int ID { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public int Wiek { get; set; }
        public string Stanowisko { get; set; }

        public Osoba()
        {
            // parameterless constructor for serialization
        }
    }
}
