namespace WebComplejoDeportivo_MCV.Models
{
    public class FranjaHoraria
    {
        public int id { get; set; }
        public int CanchaId { get; set; }
        public DateTime HoraDesde { get; set; }
        public DateTime HoraHasta { get; set; }

        public Cancha? Cancha { get; set; }
        public decimal Precio { get; set; }



    }
}
