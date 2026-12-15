using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp13
{
    
    
        [Table("MusteriSira")] // Veritabanındaki tablo adınız farklıysa burayı güncelleyin
        public class Musteri
        {
            [Key]
            public int MusteriID { get; set; }
            public int AracID { get; set; }
            public string AdSoyad { get; set; }
            public string Telefon { get; set; }
            public DateTime KayitTarihi { get; set; } = DateTime.Now;

            [ForeignKey("AracID")]
            public virtual AracStok Arac { get; set; }
        }
    
}
