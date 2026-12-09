using AutoMapper;
using Microsoft.AspNet.Identity;
using RefugioAnimal.Application.Features.Adoptante;
using RefugioAnimal.Application.Features.Adoptante.Contratos;
using RefugioAnimal.Application.Features.Mascota.Contratos;
using RefugioAnimal.Application.Features.SolicitudAdopcion;
using RefugioAnimal.Application.Features.SolicitudAdopcion.Contratos;
using RefugioAnimal.Web.ViewModels.Adoptante;
using RefugioAnimal.Web.ViewModels.SolicitudAdopcion;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace RefugioAnimal.Web.Controllers
{
    [Authorize]
    public class MiAdopcionController : Controller
    {
        private readonly IAdoptanteService _adoptanteService;
        private readonly IMascotaService _mascotaService;
        private readonly ISolicitudAdopcionService _solicitudService;
        private readonly IMapper _mapper;

        public MiAdopcionController(
            IAdoptanteService adoptanteService,
            IMascotaService mascotaService,
            ISolicitudAdopcionService solicitudService,
            IMapper mapper)
        {
            _adoptanteService = adoptanteService;
            _mascotaService = mascotaService;
            _solicitudService = solicitudService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Perfil()
        {
            var userId = User.Identity.GetUserId();

            var adoptante =
                await _adoptanteService.GetByUserId(userId);

            if (adoptante != null)
            {
                TempData["Exito"] = "Ya tienes un perfil de adoptante.";

                return RedirectToAction("Index", "Mascotas");
            }

            var model = new CrearAdoptanteFormModel
            {
                Correo = User.Identity.Name
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Perfil(
            CrearAdoptanteFormModel model)
        {
            var userId = User.Identity.GetUserId();

            var adoptante =
                await _adoptanteService.GetByUserId(userId);

            if (adoptante != null)
            {
                return RedirectToAction("Index", "Mascotas");
            }

            model.Correo = User.Identity.Name;
            model.Observaciones = null;

            ModelState.Remove("Correo");
            ModelState.Remove("Observaciones");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var request = _mapper.Map<AdoptanteRequest>(model);

            request.ApplicationUserId = userId;

            var resultado = await _adoptanteService.Insert(request);

            if (!resultado.IsValid)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(
                        error.PropertyName,
                        error.ErrorMessage);
                }

                return View(model);
            }

            TempData["Exito"] =
                "Tu perfil de adoptante fue registrado correctamente.";

            return RedirectToAction("Index", "Mascotas");
        }

        [HttpGet]
        public async Task<ActionResult> Solicitar(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return new HttpStatusCodeResult(
                    400,
                    "Debe indicar la mascota.");
            }

            var mascota = await _mascotaService.GetById(id.Value);

            if (mascota == null)
            {
                return HttpNotFound("La mascota no existe.");
            }

            if (mascota.Estado != "Disponible" || !mascota.EstaActivo)
            {
                TempData["Error"] =
                    "La mascota no está disponible para adopción.";

                return RedirectToAction("Index", "Mascotas");
            }

            var userId = User.Identity.GetUserId();

            var adoptante =
                await _adoptanteService.GetByUserId(userId);

            if (adoptante == null)
            {
                TempData["Error"] =
                    "Primero debes completar tu perfil de adoptante.";

                return RedirectToAction("Perfil");
            }

            var model = new SolicitarAdopcionFormModel
            {
                MascotaId = mascota.Id,
                MascotaNombre = mascota.Nombre
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Solicitar(SolicitarAdopcionFormModel model)
        {
            var userId = User.Identity.GetUserId();

            var adoptante =
                await _adoptanteService.GetByUserId(userId);

            if (adoptante == null)
            {
                return RedirectToAction("Perfil");
            }

            if (model.MascotaId == Guid.Empty)
            {
                return new HttpStatusCodeResult(
                    400,
                    "Debe indicar la mascota.");
            }

            var mascota =
                await _mascotaService.GetById(model.MascotaId);

            if (mascota == null)
            {
                return HttpNotFound("La mascota no existe.");
            }

            if (mascota.Estado != "Disponible" || !mascota.EstaActivo)
            {
                TempData["Error"] =
                    "La mascota no está disponible para adopción.";

                return RedirectToAction("Index", "Mascotas");
            }

            model.MascotaNombre = mascota.Nombre;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var request =
                _mapper.Map<SolicitudAdopcionRequest>(model);

            request.AdoptanteId = adoptante.Id;
            request.FechaSolicitud = DateTime.Today;
            request.Estado = "Pendiente";

            var resultado =
                await _solicitudService.Insert(request);

            if (!resultado.IsValid)
            {
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(
                        error.PropertyName,
                        error.ErrorMessage);
                }

                return View(model);
            }

            TempData["Exito"] = "Tu solicitud de adopción fue registrada correctamente.";

            return RedirectToAction("MisSolicitudes");
        }

        [HttpGet]
        public async Task<ActionResult> MisSolicitudes()
        {
            var userId = User.Identity.GetUserId();

            var adoptante =
                await _adoptanteService.GetByUserId(userId);

            if (adoptante == null)
            {
                TempData["Error"] =
                    "Primero debes completar tu perfil de adoptante.";

                return RedirectToAction("Perfil");
            }

            var solicitudes =
                await _solicitudService.GetByAdoptanteId(adoptante.Id);

            var model =
                _mapper.Map<IEnumerable<SolicitudAdopcionViewModel>>(solicitudes);

            return View(model);
        }
    }
}