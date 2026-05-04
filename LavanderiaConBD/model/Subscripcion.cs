using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LavanderiaConBD.model
{
    internal class Subscripcion
    {
        public string idSubscripcion { get; set; }
        public string nombre { get; set; }
        public float precio { get; set; }
        public string frecuenciaRecogida { get; set; }
        public int limitePrendas { get; set; }
    }
}
