using System.Collections.Generic;

namespace ControlAcademico.Logica
{
    public class GestorAcademico
    {
        public List<Materia> ListaMaterias { get; private set; }

        public GestorAcademico()
        {
            ListaMaterias = new List<Materia>();
        }

        public void AgregarMateria(Materia nuevaMateria)
        {
            ListaMaterias.Add(nuevaMateria);
        }

        public double CalcularPromedioPonderado()
        {
            if (ListaMaterias.Count == 0) return 0;

            double sumaProductos = 0;
            int totalCreditos = 0;

            foreach (Materia m in ListaMaterias)
            {
                sumaProductos += (m.Calificacion * m.Creditos);
                totalCreditos += m.Creditos;
            }

            return totalCreditos == 0 ? 0 : sumaProductos / totalCreditos;
        }

        public double CalcularNotaNecesaria(double promedioDeseado, int creditosRestantes)
        {
            double sumaProductosActual = 0;
            int totalCreditosActual = 0;

            foreach (Materia m in ListaMaterias)
            {
                sumaProductosActual += (m.Calificacion * m.Creditos);
                totalCreditosActual += m.Creditos;
            }

            int totalCreditosFuturo = totalCreditosActual + creditosRestantes;
            double sumaProductosObjetivo = promedioDeseado * totalCreditosFuturo;
            double sumaProductosNecesaria = sumaProductosObjetivo - sumaProductosActual;

            return creditosRestantes == 0 ? 0 : sumaProductosNecesaria / creditosRestantes;
        }
    }
}