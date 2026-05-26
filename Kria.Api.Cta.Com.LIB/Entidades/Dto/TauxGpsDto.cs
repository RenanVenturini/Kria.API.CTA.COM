namespace Kria.Api.Cta.Com.LIB.Entidades.Dto
{
    public class TauxMapemanetoGpsDto
    {
        public int CodRodovia { get; set; }
        public int CodSentido { get; set; }
        public int CodSentAsc { get; set; }
        public int CodSentDesc { get; set; }
        public int KM { get; set; }
        public int MT { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        
        public float? Erro { get; set; }
        public float? Cerca { get; set; }
        public float? AngIni0 { get; set; }
        public int? AngFim0 { get; set; }
        public float? AngIni1 { get; set; }
        public int? AngFim1 { get; set; }
        public int? CodLocal { get; set; }
        public int? SelKM { get; set; }
        public int? CodConcessionaria { get; set; }
        public string? SiglaRodovia { get; set; }
        public string? Concessionaria { get; set; }
    }

}
