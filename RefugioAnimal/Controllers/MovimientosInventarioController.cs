using AutoMapper;
using FluentValidation.Results;
using RefugioAnimal.Application.Features.ArticuloInventario.Contratos;
using RefugioAnimal.Application.Features.MovimientoInventario;
using RefugioAnimal.Application.Features.MovimientoInventario.Contratos;
using RefugioAnimal.Infrastructure.Logging;
using RefugioAnimal.Web.ViewModels.MovimientoInventario;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace RefugioAnimal.Web.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class MovimientosInventarioController : Controller
    {
        private readonly IMovimientoInventarioService _service;
        private readonly IArticuloInventarioService _articuloService;
        private readonly IMapper _mapper;

        public MovimientosInventarioController(
            IMovimientoInventarioService service,
            IArticuloInventarioService articuloService,
            IMapper mapper)
        {
            _service = service;
            _articuloService = articuloService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult> Index(Guid? articuloId)
        {
            if (articuloId.HasValue)
            {
                var articulo =
                    await _articuloService.GetById(articuloId.Value);

                if (articulo == null)
                {
                    return HttpNotFound("El artículo no existe.");
                }

                ViewBag.ArticuloId = articulo.Id;
                ViewBag.ArticuloNombre = articulo.Nombre;
                ViewBag.StockActual = articulo.StockActual;
                ViewBag.UnidadMedida = articulo.UnidadMedida;

                var movimientos =
                    await _service.GetByArticuloId(articuloId.Value);

                var model =
                    _mapper.Map<IEnumerable<MovimientoInventarioViewModel>>(
                        movimientos);

                return View(model);
            }

            var todosMovimientos = await _service.GetAll();

            var todosModel =
                _mapper.Map<IEnumerable<MovimientoInventarioViewModel>>(
                    todosMovimientos);

            return View(todosModel);
        }

        [HttpGet]
        public async Task<ActionResult> Detalle(Guid? id)
        {
            if (id == null || id == Guid.Empty)
            {
                return new HttpStatusCodeResult(
                    400,
                    "Debe indicar el movimiento.");
            }

            var movimiento = await _service.GetById(id.Value);

            if (movimiento == null)
            {
                return HttpNotFound("El movimiento no existe.");
            }

            var model =
                _mapper.Map<MovimientoInventarioViewModel>(movimiento);

            return View(model);
        }

        [HttpGet]
        public async Task<ActionResult> Crear(Guid? articuloId)
        {
            var model = new MovimientoInventarioFormModel
            {
                Fecha = DateTime.Today
            };

            if (articuloId.HasValue)
            {
                var articulo =
                    await _articuloService.GetById(articuloId.Value);

                if (articulo == null)
                {
                    return HttpNotFound("El artículo no existe.");
                }

                if (!articulo.EstaActivo)
                {
                    TempData["Error"] =
                        "No se pueden registrar movimientos en artículos inactivos.";

                    return RedirectToAction(
                        "Detalle",
                        "ArticulosInventario",
                        new { id = articulo.Id });
                }

                model.ArticuloInventarioId = articulo.Id;
            }

            await CargarOpciones(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Crear(
            MovimientoInventarioFormModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarOpciones(model);

                return View(model);
            }

            try
            {
                var request =
                    _mapper.Map<MovimientoInventarioRequest>(model);

                var resultado = await _service.Insert(request);

                if (!resultado.IsValid)
                {
                    AgregarErrores(resultado);

                    await CargarOpciones(model);

                    return View(model);
                }

                TempData["Exito"] =
                    "El movimiento fue registrado correctamente.";

                return RedirectToAction(
                    "Index",
                    new { articuloId = model.ArticuloInventarioId });
            }
            catch (Exception ex)
            {
                Logger.Error(
                    Server.MapPath("~/App_Data/Logs"),
                    ex);
                TempData["Error"] =
                    "Ocurrió un error al registrar el movimiento.";

                await CargarOpciones(model);

                return View(model);
            }
        }

        private async Task CargarOpciones(
            MovimientoInventarioFormModel model)
        {
            var articulos = await _articuloService.GetAll();

            model.ArticuloOptions = articulos
                .Where(a => a.EstaActivo)
                .Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = a.Nombre +
                           " - Stock: " +
                           a.StockActual.ToString("0.##") +
                           " " +
                           a.UnidadMedida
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