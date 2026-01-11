using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JSON_LAb
{
    public class Busnetz
    {
        public Buslinie[] Buslinien { get; set; }

        public override string ToString()
        {
            if (Buslinien == null) return "Leer";
            return string.Join("\n", Buslinien.Select(b => b.ToString()));
        }
    }

    public class Buslinie
    {

        public string LinienNummer { get; set; }
        public string Fahrer { get; set; }
        public Haltestelle[] Haltestellen { get; set; }

        public override string ToString()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Linie {LinienNummer} (Fahrer: {Fahrer}):");
            foreach (var h in Haltestellen)
            {
                sb.AppendLine($"   {h}");
            }
            return sb.ToString();
        }
    }

    public class Haltestelle
    {

        public string Name { get; set; }
        public TimeOnly Zeit { get; set; }

        public override string ToString()
        {
            return $"{Zeit:HH:mm} Uhr - {Name}";
        }
    }
}