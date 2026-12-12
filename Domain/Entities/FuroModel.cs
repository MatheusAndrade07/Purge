namespace Seltte.Purge.Domain.Entities
{
    public class FuroModel
    {
        public long Handle { get; set; }
        public string Nome { get; set; }
        public (double X, double Y, double Z) Posicao { get; set; }
        public double RaioReal { get; set; }
        public double ScaleX { get; set; }
        public double ScaleY { get; set; }
        public double ScaleZ { get; set; }
        public double Rotacao { get; set; }
        public bool PrecisaNormalizar { get; set; }
        public bool PrecisaDeletar { get; set; }
        public bool Sobreposto { get; set; }
    }
}
