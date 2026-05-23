using VisualizadorGrafos.Core.Estructuras;

namespace VisualizadorGrafos.Core.Modelos
{
    /// <summary>
    /// Representa un grafo G = (V, E) usando lista de adyacencia.
    /// Puede ser dirigido o no dirigido.
    /// </summary>
    public class Grafo
    {
        /// <summary>
        /// Indica si el grafo es dirigido.
        /// Si es false, cada arista A->B implica también B->A.
        /// </summary>
        public bool EsDirigido { get; }

        /// <summary>
        /// Lista de todos los nodos del grafo (el conjunto V).
        /// </summary>
        private ListaEnlazada<Nodo> nodos;

        /// <summary>
        /// Lista de todas las aristas del grafo (el conjunto E).
        /// </summary>
        private ListaEnlazada<Arista> aristas;

        /// <summary>
        /// Contador para asignar IDs únicos a los nodos.
        /// </summary>
        private int siguienteId;

        public int CantidadNodos => nodos.Conteo;
        public int CantidadAristas => aristas.Conteo;

        public Grafo(bool esDirigido = false)
        {
            EsDirigido = esDirigido;
            nodos = new ListaEnlazada<Nodo>();
            aristas = new ListaEnlazada<Arista>();
            siguienteId = 0;
        }

        /// <summary>
        /// Agrega un nuevo nodo al grafo y devuelve el nodo creado.
        /// El Id se asigna automáticamente.
        /// </summary>
        public Nodo AgregarNodo(string etiqueta, double x = 0, double y = 0)
        {
            var nodo = new Nodo(siguienteId++, etiqueta, x, y);
            nodos.Agregar(nodo);
            return nodo;
        }

        /// <summary>
        /// Agrega una arista entre dos nodos.
        /// Si el grafo es no dirigido, la conexión es bidireccional.
        /// </summary>
        public Arista AgregarArista(Nodo origen, Nodo destino, double peso = 1.0)
        {
            // Validación: ambos nodos deben existir en el grafo
            if (!nodos.Contiene(origen))
                throw new InvalidOperationException(
                    $"El nodo origen {origen} no pertenece a este grafo.");
            if (!nodos.Contiene(destino))
                throw new InvalidOperationException(
                    $"El nodo destino {destino} no pertenece a este grafo.");

            var arista = new Arista(origen, destino, peso);
            aristas.Agregar(arista);
            return arista;
        }

        /// <summary>
        /// Devuelve todos los nodos del grafo (solo lectura).
        /// </summary>
        public IEnumerable<Nodo> ObtenerNodos() => nodos.Recorrer();

        /// <summary>
        /// Devuelve todas las aristas del grafo (solo lectura).
        /// </summary>
        public IEnumerable<Arista> ObtenerAristas() => aristas.Recorrer();

        /// <summary>
        /// Devuelve los vecinos directos de un nodo.
        /// Si el grafo es no dirigido, considera las aristas en ambos sentidos.
        /// </summary>
        public IEnumerable<Nodo> ObtenerVecinos(Nodo nodo)
        {
            foreach (var arista in aristas.Recorrer())
            {
                if (arista.Origen.Equals(nodo))
                {
                    yield return arista.Destino;
                }
                else if (!EsDirigido && arista.Destino.Equals(nodo))
                {
                    yield return arista.Origen;
                }
            }
        }
    }
}