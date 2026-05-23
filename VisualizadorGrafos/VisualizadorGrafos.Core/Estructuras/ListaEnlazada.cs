namespace VisualizadorGrafos.Core.Estructuras
{
    public class NodoLista<T>
    {
        public T Valor { get; set; }
        public NodoLista<T>? Siguiente { get; set; }

        public NodoLista(T valor)
        {
            Valor = valor;
            Siguiente = null;
        }
    }

    public class ListaEnlazada<T>
    {
        private NodoLista<T>? cabeza;
        private int conteo;

        public int Conteo => conteo;
        public bool EstaVacia => cabeza == null;

        public ListaEnlazada()
        {
            cabeza = null;
            conteo = 0;
        }

        public void Agregar(T valor)
        {
            var nuevo = new NodoLista<T>(valor);

            if (cabeza == null)
            {
                cabeza = nuevo;
            }
            else
            {
                var actual = cabeza;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevo;
            }

            conteo++;
        }


        public bool Eliminar(T valor)
        {
            if (cabeza == null) return false;

            if (cabeza.Valor!.Equals(valor))
            {
                cabeza = cabeza.Siguiente;
                conteo--;
                return true;
            }

            var actual = cabeza;
            while (actual.Siguiente != null)
            {
                if (actual.Siguiente.Valor!.Equals(valor))
                {
                    actual.Siguiente = actual.Siguiente.Siguiente;
                    conteo--;
                    return true;
                }
                actual = actual.Siguiente;
            }

            return false;
        }

        public bool Contiene(T valor)
        {
            var actual = cabeza;
            while (actual != null)
            {
                if (actual.Valor!.Equals(valor)) return true;
                actual = actual.Siguiente;
            }
            return false;
        }
        public IEnumerable<T> Recorrer()
        {
            var actual = cabeza;
            while (actual != null)
            {
                yield return actual.Valor;
                actual = actual.Siguiente;
            }
        }
    }
}