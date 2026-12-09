using FluentValidation;
using FluentValidation.Results;
using RefugioAnimal.Application.Features.Adoptante.Contratos;
using RefugioAnimal.Application.Features.Mascota.Contratos;
using RefugioAnimal.Application.Features.SolicitudAdopcion.Contratos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RefugioAnimal.Application.Features.SolicitudAdopcion
{
    public class SolicitudAdopcionService : ISolicitudAdopcionService
    {
        private readonly ISolicitudAdopcionRepository _repository;
        private readonly IAdoptanteRepository _adoptanteRepository;
        private readonly IMascotaRepository _mascotaRepository;
        private readonly IValidator<SolicitudAdopcionRequest> _validator;

        public SolicitudAdopcionService(
            ISolicitudAdopcionRepository repository,
            IAdoptanteRepository adoptanteRepository,
            IMascotaRepository mascotaRepository,
            IValidator<SolicitudAdopcionRequest> validator)
        {
            _repository = repository;
            _adoptanteRepository = adoptanteRepository;
            _mascotaRepository = mascotaRepository;
            _validator = validator;
        }

        public async Task<ValidationResult> Delete(Guid id)
        {
            var solicitud = await GetById(id);

            if (solicitud == null)
            {
                var validationResult = new ValidationResult();

                validationResult.Errors.Add(
                    new ValidationFailure(
                        "Id",
                        "La solicitud de adopción no existe."));

                return validationResult;
            }

            if (solicitud.Estado == "Aprobada")
            {
                var validationResult = new ValidationResult();

                validationResult.Errors.Add(
                    new ValidationFailure(
                        "",
                        "No se puede eliminar una solicitud aprobada."));

                return validationResult;
            }

            await _repository.Delete(id);

            return new ValidationResult();
        }

        public async Task<IEnumerable<SolicitudAdopcionDto>> GetAll()
        {
            return await _repository.GetAll();
        }

        public async Task<SolicitudAdopcionDto> GetById(Guid id)
        {
            return await _repository.GetById(id);
        }

        public async Task<IEnumerable<SolicitudAdopcionDto>> GetByAdoptanteId(
            Guid adoptanteId)
        {
            return await _repository.GetByAdoptanteId(adoptanteId);
        }

        public async Task<ValidationResult> Insert(
            SolicitudAdopcionRequest solicitud)
            => await Save(solicitud, false);

        public async Task<ValidationResult> Update(
            SolicitudAdopcionRequest solicitud)
            => await Save(solicitud, true);

        private async Task<ValidationResult> Save(
            SolicitudAdopcionRequest solicitud,
            bool isUpdate)
        {
            var result = await _validator.ValidateAsync(solicitud);

            if (!result.IsValid)
            {
                return result;
            }

            if (await _adoptanteRepository.GetById(solicitud.AdoptanteId) == null)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "AdoptanteId",
                        "El adoptante seleccionado no existe."));

                return result;
            }

            var mascota =
                await _mascotaRepository.GetById(solicitud.MascotaId);

            if (mascota == null)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "MascotaId",
                        "La mascota seleccionada no existe."));

                return result;
            }

            if (isUpdate)
            {
                var solicitudExistente =
                    await _repository.GetById(solicitud.Id);

                if (solicitudExistente == null)
                {
                    result.Errors.Add(
                        new ValidationFailure(
                            "Id",
                            "La solicitud que intenta actualizar no existe."));

                    return result;
                }

                if (solicitudExistente.Estado != "Pendiente")
                {
                    result.Errors.Add(
                        new ValidationFailure(
                            "",
                            "Solo se pueden editar solicitudes pendientes."));

                    return result;
                }

                if (solicitud.Estado != solicitudExistente.Estado)
                {
                    result.Errors.Add(
                        new ValidationFailure(
                            "Estado",
                            "Utilice los botones Aprobar o Rechazar para cambiar el estado."));

                    return result;
                }
            }

            if (solicitud.Estado != "Pendiente")
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Estado",
                        "La solicitud debe estar en estado Pendiente."));

                return result;
            }

            if (mascota.Estado != "Disponible" || !mascota.EstaActivo)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "MascotaId",
                        "La mascota no está disponible para adopción."));

                return result;
            }

            var solicitudes =
                await _repository.GetByAdoptanteId(solicitud.AdoptanteId);

            if (solicitudes.Any(s =>
                s.MascotaId == solicitud.MascotaId &&
                s.Estado == "Pendiente" &&
                s.Id != solicitud.Id))
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "",
                        "Ya existe una solicitud pendiente para esta mascota y este adoptante."));

                return result;
            }

            await (
                isUpdate
                    ? _repository.Update(solicitud)
                    : _repository.Insert(solicitud)
            );

            return result;
        }

        public async Task<ValidationResult> Aprobar(Guid id)
        {
            var result = new ValidationResult();

            var solicitud = await _repository.GetById(id);

            if (solicitud == null)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Id",
                        "La solicitud de adopción no existe."));

                return result;
            }

            if (solicitud.Estado != "Pendiente")
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "",
                        "Solo se pueden aprobar solicitudes pendientes."));

                return result;
            }

            var mascota =
                await _mascotaRepository.GetById(solicitud.MascotaId);

            if (mascota == null ||
                mascota.Estado != "Disponible" ||
                !mascota.EstaActivo)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "MascotaId",
                        "La mascota no está disponible para adopción."));

                return result;
            }

            var aprobado = await _repository.Aprobar(id);

            if (!aprobado)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "",
                        "No fue posible aprobar la solicitud."));
            }

            return result;
        }

        public async Task<ValidationResult> Rechazar(Guid id)
        {
            var result = new ValidationResult();

            var solicitud = await _repository.GetById(id);

            if (solicitud == null)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "Id",
                        "La solicitud de adopción no existe."));

                return result;
            }

            if (solicitud.Estado != "Pendiente")
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "",
                        "Solo se pueden rechazar solicitudes pendientes."));

                return result;
            }

            var rechazado = await _repository.Rechazar(id);

            if (!rechazado)
            {
                result.Errors.Add(
                    new ValidationFailure(
                        "",
                        "No fue posible rechazar la solicitud."));
            }

            return result;
        }
    }
}