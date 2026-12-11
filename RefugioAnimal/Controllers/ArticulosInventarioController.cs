using AutoMapper;
using FluentValidation.Results;
using RefugioAnimal.Application.Features.ArticuloInventario;
using RefugioAnimal.Application.Features.ArticuloInventario.Contratos;
using RefugioAnimal.Infrastructure.Logging;
using RefugioAnimal.Web.ViewModels.ArticuloInventario;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace RefugioAnimal.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ArticulosInventarioController : Controller
    {
        private readonly IArticuloInventarioService _service;
        private readonly IMapper _mapper;

        public ArticulosInventarioController(
            IArticuloInventarioService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var articulos = await _service.GetAll();

            var model =
                _mapper.Map<IEnumerable<ArticuloInventarioViewModel>>(articulos);

            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> Detalle(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return new HttpStatusCodeResult(
                    400,
                    "Debe indicar el artículo.");
            }

            var articulo = await _service.GetById(id.Value);

            if (articulo == null)
            {
                return HttpNotFound("El artículo no existe.");
            }

            var model =
                _mapper.Map<ArticuloInventarioViewModel>(articulo);

            return View(model);
        }

        [HttpGet]
        public ActionResult Crear()
        {
            var model = new CrearArticuloInventarioFormModel
            {
                EstaActivo = true
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Crear(
            CrearArticuloInventarioFormModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var request =
                    _mapper.Map<ArticuloInventarioRequest>(model);

                var resultado = await _service.Insert(request);

                if (!resultado.IsValid)
                {
                    AgregarErrores(resultado);

                    return View(model);
                }

                TempData["Exito"] =
                    "El artículo fue registrado correctamente.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error(
                    Server.MapPath("~/App_Data/Logs"),
                    ex);
                TempData["Error"] =
                    "Ocurrió un error al registrar el artículo.";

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
                    "Debe indicar el artículo.");
            }

            var articulo = await _service.GetById(id.Value);

            if (articulo == null)
            {
                return HttpNotFound("El artículo no existe.");
            }

            var model =
                _mapper.Map<EditarArticuloInventarioFormModel>(articulo);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Editar(
            Guid id,
            EditarArticuloInventarioFormModel model)
        {
            if (id != model.Id)
            {
                return new HttpStatusCodeResult(
                    400,
                    "El identificador del artículo no coincide.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var articulo = await _service.GetById(id);

                if (articulo == null)
                {
                    return HttpNotFound("El artículo no existe.");
                }

                var request =
                    _mapper.Map<ArticuloInventarioRequest>(model);

                var resultado = await _service.Update(request);

                if (!resultado.IsValid)
                {
                    AgregarErrores(resultado);

                    return View(model);
                }

                TempData["Exito"] =
                    "El artículo fue actualizado correctamente.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error(
                    Server.MapPath("~/App_Data/Logs"),
                    ex);
                TempData["Error"] =
                    "Ocurrió un error al actualizar el artículo.";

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
                    "Debe indicar el artículo.");
            }

            var articulo = await _service.GetById(id.Value);

            if (articulo == null)
            {
                return HttpNotFound("El artículo no existe.");
            }

            if (articulo.StockActual > 0)
            {
                TempData["Error"] =
                    "No se puede eliminar un artículo que tiene existencias.";

                return RedirectToAction("Index");
            }

            var model =
                _mapper.Map<ArticuloInventarioViewModel>(articulo);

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
                    "El artículo fue eliminado correctamente.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                Logger.Error(
                    Server.MapPath("~/App_Data/Logs"),
                    ex);
                TempData["Error"] =
                    "Ocurrió un error al eliminar el artículo.";

                return RedirectToAction("Index");
            }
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