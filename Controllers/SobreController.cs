using Microsoft.AspNetCore.Mvc;
using TPFinal.Models;

namespace TPFinal.Controllers
{
    public class SobreController : Controller
    {
        private BD bd = new BD();

        [HttpGet]
        public IActionResult Abrir()
        {
            List<Jugador> jugadores=bd.ObtenerJugadores();
            List<Seleccion> selecciones=bd.ObtenerSelecciones();

            Random random= new Random();
            List<Jugador> elegidos= new List<Jugador>();

            while(elegidos.Count< 5)
            {
                int i= random.Next(0, jugadores.Count);
                Jugador candidato = jugadores[i];

                if(!elegidos.Contains(candidato))
                {
                    elegidos.Add(candidato);
                }
            }

            List<Album> figuritasSobre= new List<Album>();
            for(int i= 0; i< elegidos.Count;i++)
            {
                Jugador j= elegidos[i];
                string nombreSeleccion= "";
                for(int k=0; k<selecciones.Count; k++)
                {
                    if(selecciones[k].Id==j.IdSeleccion)
                    {
                        nombreSeleccion= selecciones[k].Nombre;
                    }
                }

                Album item= new Album();
                item.IdJugador=j.Id;
                item.NombreJugador=j.Nombre;
                item.Posicion=j.Posicion;
                item.NumeroCamiseta=j.NumeroCamiseta;
                item.NombreSeleccion=nombreSeleccion;

                figuritasSobre.Add(item);
            }
            return View(figuritasSobre);
        }

        [HttpPost]
        public IActionResult Confirmar(List<int> idsJugadores)
        {
            for(int i= 0; i< idsJugadores.Count;i++)
            {
                int idJugador= idsJugadores[i];
                Figurita existente= bd.ObtenerFiguritaPorJugador(idJugador);

                if(existente == null)
                {
                    bd.InsertarFigurita(idJugador);
                }
                else
                {
                    bd.IncrementarCantidad(idJugador);
                }
            }
            return RedirectToAction("Index", "Album");
        }
    }
}