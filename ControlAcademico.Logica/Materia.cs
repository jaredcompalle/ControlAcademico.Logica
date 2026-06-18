namespace ControlAcademico.Logica
{
    public class Materia
    {
        public string Nombre { get; set; }
        public double Calificacion { get; set; }
        public int Creditos { get; set; }

        public Materia(string nombre, double calificacion, int creditos)
        {
            Nombre = nombre;
            Calificacion = calificacion;
            Creditos = creditos;
        }

        public bool EstaAprobada()
        {
            return Calificacion >= 70.0;
        }
    }
}