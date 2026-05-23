using System.Windows;
using VisualizadorGrafos.Core.Modelos;

namespace VisualizadorGrafos.App
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ProbarGrafo();
        }

        private void ProbarGrafo()
        {
            // Creamos un grafo no dirigido
            var grafo = new Grafo(esDirigido: false);

            // Agregamos 4 nodos
            var a = grafo.AgregarNodo("A");
            var b = grafo.AgregarNodo("B");
            var c = grafo.AgregarNodo("C");
            var d = grafo.AgregarNodo("D");

            // Agregamos aristas con pesos
            grafo.AgregarArista(a, b, 5);
            grafo.AgregarArista(a, c, 3);
            grafo.AgregarArista(b, d, 2);
            grafo.AgregarArista(c, d, 7);

            // Armamos un reporte
            var reporte = $"Grafo con {grafo.CantidadNodos} nodos y {grafo.CantidadAristas} aristas\n\n";

            reporte += "Nodos:\n";
            foreach (var n in grafo.ObtenerNodos())
                reporte += $"  {n}\n";

            reporte += "\nAristas:\n";
            foreach (var ar in grafo.ObtenerAristas())
                reporte += $"  {ar}\n";

            reporte += $"\nVecinos de A:\n";
            foreach (var v in grafo.ObtenerVecinos(a))
                reporte += $"  {v}\n";

            MessageBox.Show(reporte, "Prueba del núcleo del grafo");
        }
    }
}