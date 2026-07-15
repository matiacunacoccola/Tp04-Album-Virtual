using Microsoft.AspNetCore.Mvc;
using TPFinal.Models;

namespace TPFinal.Controllers
{
    public class AlbumController : Controller
    {
        private BD bd = new BD();

        [HttpGet]
        public IActionResult Index()
        {
            List<Jugador> jugadores= bd.ObtenerJugadores();
            List<Seleccion> selecciones= bd.ObtenerSelecciones();
            List<Figurita> figuritas= bd.ObtenerFiguritas();
            List<Album> album = new List<Album>();
            for (int i=0; i<jugadores.Count;i++)
            {
                Jugador j = jugadores[i];
                string nombreSeleccion = "";
                for (int k=0; k<selecciones.Count;k++)
                {
                    if(selecciones[k].Id == j.IdSeleccion)
                    {
                        nombreSeleccion=selecciones[k].Nombre;
                    }
                }
                Figurita figuritaEncontrada = null;
                for (int m=0;m<figuritas.Count;m++)
                {
                    if(figuritas[m].IdJugador==j.Id)
                    {
                        figuritaEncontrada=figuritas[m];
                    }
                }
                Album item=new Album();
                item.IdJugador=j.Id;
                item.NombreJugador=j.Nombre;
                item.Posicion=j.Posicion;
                item.NumeroCamiseta=j.NumeroCamiseta;
                item.NombreSeleccion=nombreSeleccion;

                if (figuritaEncontrada==null)
                {
                    item.Cantidad= 0;
                    item.Pegada= false;
                    item.EsFaltante= true;
                }
                else
                {
                    item.Cantidad= figuritaEncontrada.Cantidad;
                    item.Pegada= figuritaEncontrada.Pegada;
                    item.EsFaltante=false;
                }
                album.Add(item);
            }
            return View(album);
        }
        [HttpPost]
        public IActionResult Pegar(int idJugador)
        {
            bd.MarcarPegada(idJugador);
            return RedirectToAction("Index");
        }
    }
}