using Microsoft.AspNetCore.Mvc;
using MvcCoreSession.Extensions;
using MvcCoreSession.Helpers;
using MvcCoreSession.Models;

namespace MvcCoreSession.Controllers
{
    public class EjemploSessionController : Controller
    {
        HelperSessionContextAccessor helper;
        public EjemploSessionController(HelperSessionContextAccessor helper)
        {
            this.helper = helper;
        }
        public IActionResult Index()
        {
            List<Mascota> mascotas = this.helper.GetMascotasSession();    
            return View(mascotas);
            
        }
        public IActionResult SessionSimple(string accion)
        {
            if(accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    HttpContext.Session.SetString("nombre", "Programeitor");
                    HttpContext.Session.SetString("hora", DateTime.Now.ToLongTimeString());
                    ViewData["MENSAJE"] = "Datos almacenados en session";
                } else if (accion.ToLower() == "mostrar")
                {
                    //RECUPERAMOS LOS DATOS DE SESSION
                    ViewData["NOMBRE"] = HttpContext.Session.GetString("nombre");
                    ViewData["HORA"] = HttpContext.Session.GetString("hora");
                }
            }
            return View();
        }
        public IActionResult SessionMascotaBytes(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Wall-E";
                    mascota.Raza = "Cleanner";
                    mascota.Edad = 18;
                    //Para almacenar la mascota en session, debemos convertirlo a byte[]
                    byte[] data = HelperBinarySession.ObjectToByte(mascota);
                    //ALMACENAMOS EL OBJETO SESSION
                    HttpContext.Session.Set("MASCOTA", data);
                    ViewData["MENSAJE"] = "Mascota almacenada en session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //RECUPERAMOS LOS DATOS DE MASCOTA EN BYTES QUE TENEMOS EN SESSION
                    byte[] data = HttpContext.Session.Get("MASCOTA");
                    Mascota mascota = (Mascota)HelperBinarySession.ByteToObject(data);
                    //PARA REPRESENTARLO DE FORMA VISUAL, LO ENVIAMOS A VIEWDATA
                    ViewData["MASCOTA"] = mascota;

                }
            }
            return View();
        }
        public IActionResult SessionMascotaCollectionBytes(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    //GUARDAMOS DATOS EN SESSION
                    List<Mascota> mascotas = new List<Mascota>
                    {
                        new Mascota{Nombre = "Nala", Raza = "Leona", Edad = 21},
                        new Mascota{Nombre = "Sebastian", Raza = "Cangrejo", Edad = 24},
                        new Mascota{Nombre = "Rafiki", Raza = "Mono", Edad = 60},
                        new Mascota{Nombre = "Olaf", Raza = "Muñeco", Edad = 14},
                    };

                    byte[] data = HelperBinarySession.ObjectToByte(mascotas);
                    HttpContext.Session.Set("MASCOTAS", data);
                    ViewData["MENSAJE"] = "Mascotas almacenadas en session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    //RECUPERAMOS LAS MASCOTAS EN BYTES QUE TENEMOS EN SESSION
                    byte[] data = HttpContext.Session.Get("MASCOTAS");
                    List<Mascota> mascotas = (List<Mascota>)HelperBinarySession.ByteToObject(data);
                    //PARA REPRESENTARLO DE FORMA VISUAL, LO ENVIAMOS A VIEWDATA
                    return View(mascotas);

                }
            }
            return View();
        }
        public IActionResult SessionMascotaJson(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Wall-E";
                    mascota.Raza = "Cleanner";
                    mascota.Edad = 18;
                    // QUEREMOS GUARDAR EL OBJETO MASCOTA COMO STRING EN SESSION
                    string mascotaJson = HelperJsonSession.SerializeObject(mascota);
                    HttpContext.Session.SetString("MASCOTAJSON", mascotaJson);
                    ViewData["MENSAJE"] = "Mascota almacenada en session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    string mascotaJson = HttpContext.Session.GetString("MASCOTAJSON");
                    Mascota mascota = HelperJsonSession.DeserializeObject<Mascota>(mascotaJson);
                    //PARA REORESENTARLO DE FORMA VISUAL LO ENVIAMOS A VIEWDATA
                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }

        public IActionResult SessionMascotaGeneric(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    Mascota mascota = new Mascota();
                    mascota.Nombre = "Fujur";
                    mascota.Raza = "Dragón";
                    mascota.Edad = 18;

                    HttpContext.Session.SetObject<Mascota>("MASCOTAGENERIC", mascota);
                    ViewData["MENSAJE"] = "Mascota almacenada en session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    Mascota mascota = HttpContext.Session.GetObject<Mascota>("MASCOTAGENERIC");
                    ViewData["MASCOTA"] = mascota;
                }
            }
            return View();
        }
        public IActionResult SessionMascotasCollectionGeneric(string accion)
        {
            if (accion != null)
            {
                if (accion.ToLower() == "almacenar")
                {
                    List<Mascota> mascotas = new List<Mascota>
                    {
                        new Mascota { Nombre = "Fujur", Raza = "Dragón", Edad = 18 },
                        new Mascota { Nombre = "Wall-E", Raza = "Robot", Edad = 166 },
                        new Mascota { Nombre = "Pancho", Raza = "Perro millonario", Edad = 10 }
                    };
                    
                    HttpContext.Session.SetObject<List<Mascota>>("MASCOTASCOLLECTIONGENERIC", mascotas);
                    ViewData["MENSAJE"] = "Mascotas almacenadas en session";
                }
                else if (accion.ToLower() == "mostrar")
                {
                    List<Mascota> mascotas = HttpContext.Session.GetObject<List<Mascota>>("MASCOTASCOLLECTIONGENERIC");
                    ViewData["MASCOTAS"] = mascotas;
                }
            }
            return View();
        }
    }
}
