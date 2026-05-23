namespace VisualizadorGrafos.Core.Modelos
{
    /// <summary>
    /// Representa un vértice (nodo) en un grafo.
    /// Cada nodo tiene un identificador único, una etiqueta para mostrar,
    /// y una posición en pantalla para cuando lo dibujemos en la UI.
    /// </summary>
    public class Nodo
    {
        /// <summary>
        /// Identificador único e inmutable del nodo.
        /// Se asigna al crearlo y nunca cambia.
        /// </summary>
        public int Id { get; }

        /// <summary>
        /// Etiqueta visible (ej: "A", "B", "Casa", "Escuela").
        /// El usuario puede cambiarla.
        /// </summary>
        public string Etiqueta { get; set; }

        /// <summary>
        /// Posición X en el lienzo (para dibujarlo más adelante).
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// Posición Y en el lienzo.
        /// </summary>
        public double Y { get; set; }

        public Nodo(int id, string etiqueta, double x = 0, double y = 0)
        {
            Id = id;
            Etiqueta = etiqueta;
            X = x;
            Y = y;
        }

        // ¿Por qué sobrescribimos Equals y GetHashCode?
        // Porque dos nodos son "el mismo" si tienen el mismo Id,
        // sin importar su posición o etiqueta. Esto será crucial
        // cuando usemos nodos en estructuras como tablas hash.
        public override bool Equals(object? obj)
        {
            if (obj is Nodo otro) return Id == otro.Id;
            return false;
        }

        public override int GetHashCode() => Id.GetHashCode();

        public override string ToString() => $"Nodo({Id}, \"{Etiqueta}\")";
    }
}