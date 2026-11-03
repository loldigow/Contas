using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.DTO
{
    public class MoedaInfoDTO
    {
        public string IDMoeda { get; set; }
        public string Name { get; set; }
        public int QuantidadeLancamentos { get; set; }
        public decimal Total { get; set; }
        public string Simbolo { get; set; }
    }
}
