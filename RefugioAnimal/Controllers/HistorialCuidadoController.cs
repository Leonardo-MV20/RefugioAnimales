using AutoMapper;
using RefugioAnimal.Application.Features.HistorialCuidado;
using RefugioAnimal.Application.Features.HistorialCuidado.Contratos;
using RefugioAnimal.Web.ViewModels.HistorialCuidado;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace RefugioAnimal.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class HistorialCuidadoController : Controller
    {
        private readonly IHistorialCuidadoService _historialCuidadoService;
        private readonly IMapper _mapper;

        public HistorialCuidadoController(IHistorialCuidadoService historialCuidadoService, IMapper mapper)
        {
            _historialCuidadoService = historialCuidadoService;
            _mapper = mapper;
        }

        public async Task<ActionResult> Index(Guid mascotaId)
        {
            var dtos = await _historialCuidadoService.GetByMascota(mascotaId);
            var viewModel = _mapper.Map<IEnumerable<HistorialCuidadoViewModel>>(dtos);

            ViewBag.MascotaId = mascotaId;
            return View(viewModel);
        }

        [Authorize(Roles = "Administrador")]
        public ActionResult Crear(Guid mascotaId)
        {
            var model = new CrearHistorialCuidadoFormModel { MascotaId = mascotaId };
            return View(model);
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Crear(CrearHistorialCuidadoFormModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var request = _mapper.Map<HistorialCuidadoRequest>(model);

            var validationResult = await _historialCuidadoService.Insert(request);

            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(model);
            }

            return RedirectToAction("Index", new { mascotaId = model.MascotaId });
        }
    }
}