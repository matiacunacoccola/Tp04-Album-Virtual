namespace TPFinal.Models
{
    public class Album
    {
        public int IdJugador { get; set; }
        public string NombreJugador { get; set; }
        public string Posicion { get; set; }
        public int NumeroCamiseta { get; set; }
        public string NombreSeleccion { get; set; }
        public int Cantidad { get; set; }
        public bool Pegada { get; set; }
        public bool EsFaltante { get; set; }
    }
}