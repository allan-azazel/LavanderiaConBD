using LavanderiaConBD.model;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lavanderia.model
{
    internal class OrdenServicio
    {
        public int idOrden {  get; set; }
        public string estado {  get; set; }
        public Cliente cliente {  get; set; }
        public DateTime fecha {  get; set; }
        public List<PrendaOrden> prendas { get; set; }
        public float total { get; set; }
    }
}
