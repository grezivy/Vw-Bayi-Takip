using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp13
{

    [Table("AracStok")]
    public class AracStok
        {
        
        [Key]
            public int AracID { get; set; }
            public string ModelAdi { get; set; }
            public string Donanim { get; set; }
            public int StokAdedi { get; set; }

            // İlişki: Bir aracın birden fazla sıra bekleyen müşterisi olabilir
            public virtual ICollection<Musteri> Musteriler { get; set; }
        }
    
}
