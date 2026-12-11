using AutoMapper;
using FluentValidation.Results;
using RefugioAnimal.Application.Features.Adoptante.Contratos;
using RefugioAnimal.Application.Features.Donacion;
using RefugioAnimal.Application.Features.Donacion.Contratos;
using RefugioAnimal.Infrastructure.Logging;
using RefugioAnimal.Web.ViewModels.Donacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;


namespace RefugioAnimal.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class DonacionesController : Controller
    {
        private readonly IDonacionService _service;
        private readonly IAdoptanteService _adoptanteService;
        private readonly IMapper _mapper;

        public DonacionesController(
            IDonacionService service,
            IAdoptanteService adoptanteService,
            IMapper mapper)
        {
            _service = service;
            _adoptanteService = adoptanteService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var donaciones = await _service.GetAll();

            var model =
                _mapper.Map<IEnumerable<DonacionViewModel>>(donaciones);

            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> Detalle(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return new HttpStatusCodeResult(
                    400,
                    "Debe indicar la donación.");
            }

            var donacion = await _service.GetById(id.Value);

            if (donacion == null)
            {
                return HttpNotFound("La donación no existe.");
            }

            var model =
                _mapper.Map<DonacionViewModel>(donacion);

            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> Crear()
        {
            var model = new CrearDonacionFormModel
            {
                Fecha = DateTime.Today
            };

            await CargarOpciones(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Crear(
            CrearDonacionFormModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarOpciones(model);

                return View(model);
            }

            try
            {
                var request =
                    _mapper.Map<DonacionRequest>(model);

                var resultado = await _service.Insert(request);

                if (!resultado.IsValid)
                {
                    AgregarErrores(resultado);

                    await CargarOpciones(model);

                    return View(model);
                }

                TempData["Exito"] =
                    "La donación fue registrada correctamente.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error(
                    Server.MapPath("~/App_Data/Logs"),
                    ex);
                TempData["Error"] =
                    "Ocurrió un error al registrar la donación.";

                await CargarOpciones(model);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Editar(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return new HttpStatusCodeResult(
                    400,
                    "Debe indicar la donación.");
            }

            var donacion = await _service.GetById(id.Value);

            if (donacion == null)
            {
                return HttpNotFound("La donación no existe.");
            }

            var model =
                _mapper.Map<EditarDonacionFormModel>(donacion);

            await CargarOpciones(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Editar(
            Guid id,
            EditarDonacionFormModel model)
        {
            if (id != model.Id)
            {
                return new HttpStatusCodeResult(
                    400,
                    "El identificador de la donación no coincide.");
            }

            if (!ModelState.IsValid)
            {
                await CargarOpciones(model);

                return View(model);
            }

            try
            {
                var donacion = await _service.GetById(id);

                if (donacion == null)
                {
                    return HttpNotFound("La donación no existe.");
                }

                var request =
                    _mapper.Map<DonacionRequest>(model);

                var resultado = await _service.Update(request);

                if (!resultado.IsValid)
                {
                    AgregarErrores(resultado);

                    await CargarOpciones(model);

                    return View(model);
                }

                TempData["Exito"] =
                    "La donación fue actualizada correctamente.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error(
                    Server.MapPath("~/App_Data/Logs"),
                    ex);
                TempData["Error"] =
                    "Ocurrió un error al actualizar la donación.";

                await CargarOpciones(model);

                return View(model);
            }
        }

        [HttpGet]
        public async Task<ActionResult> Eliminar(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return new HttpStatusCodeResult(
                    400,
                    "Debe indicar la donación.");
            }

            var donacion = await _service.GetById(id.Value);

            if (donacion == null)
            {
                return HttpNotFound("La donación no existe.");
            }

            var model =
                _mapper.Map<DonacionViewModel>(donacion);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ConfirmarEliminar(Guid id)
        {
            try
            {
                var resultado = await _service.Delete(id);

                if (!resultado.IsValid)
                {
                    TempData["Error"] =
                        resultado.Errors[0].ErrorMessage;

                    return RedirectToAction("Index");
                }

                TempData["Exito"] =
                    "La donación fue eliminada correctamente.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error(
                    Server.MapPath("~/App_Data/Logs"),
                    ex);
                TempData["Error"] =
                    "Ocurrió un error al eliminar la donación.";

                return RedirectToAction("Index");
            }
        }

        private async Task CargarOpciones(
            DonacionFormModelBase model)
        {
            var adoptantes = await _adoptanteService.GetAll();

            model.AdoptanteOptions = adoptantes.Select(
                a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = a.NombreCompleto
                });
        }

        private void AgregarErrores(ValidationResult resultado)
        {
            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(
                    error.PropertyName,
                    error.ErrorMessage);
            }
        }
    }
}