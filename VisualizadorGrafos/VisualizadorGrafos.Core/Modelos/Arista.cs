namespace VisualizadorGrafos.Core.Modelos
{
    /// <summary>
    /// Representa una arista (conexión) entre dos nodos.
    /// Puede tener peso (para Dijkstra, Prim, Kruskal) y dirección.
    /// </summary>
    public class Arista
    {
        /// <summary>
        /// Nodo de origen de la arista.
        /// </summary>
        public Nodo Origen { get; }

        /// <summary>
        /// Nodo de destino de la arista.
        /// </summary>
        public Nodo Destino { get; }

        /// <summary>
        /// Peso o costo de recorrer esta arista.
        /// Por defecto 1.0 (grafos no ponderados).
        /// </summary>
        public double Peso { get; set; }

        public Arista(Nodo origen, Nodo destino, double peso = 1.0)
        {
            Origen = origen;
            Destino = destino;
            Peso = peso;
        }

        public override string ToString() =>
            $"{Origen.Etiqueta} --[{Peso}]--> {Destino.Etiqueta}";
    }
}