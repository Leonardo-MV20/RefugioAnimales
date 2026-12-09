using AutoMapper;
using RefugioAnimal.Application.Features.Donacion;
using RefugioAnimal.Application.Features.Donacion.Contratos;
using RefugioAnimal.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace RefugioAnimal.Infrastructure.Persistence.Donacion
{
    public class DonacionRepository : IDonacionRepository
    {
        private readonly RefugioContext _context;
        private readonly IMapper _mapper;

        public DonacionRepository(
            RefugioContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DonacionDto>> GetAll()
        {
            var donaciones = await _context.Donaciones
                .Include(d => d.Adoptante)
                .OrderByDescending(d => d.Fecha)
                .ToListAsync();

            return _mapper.Map<IEnumerable<DonacionDto>>(donaciones);
        }

        public async Task<DonacionDto> GetById(Guid id)
        {
            var donacion = await _context.Donaciones
                .Include(d => d.Adoptante)
                .FirstOrDefaultAsync(d => d.Id == id);

            return _mapper.Map<DonacionDto>(donacion);
        }

        public async Task Insert(DonacionRequest donacion)
        {
            var entity =
                _mapper.Map<Domain.Entities.Donacion>(donacion);

            entity.Id = Guid.NewGuid();

            _context.Donaciones.Add(entity);

            await _context.SaveChangesAsync();
        }

        public async Task Update(DonacionRequest donacion)
        {
            var entity = await _context.Donaciones
                .FirstOrDefaultAsync(d => d.Id == donacion.Id);

            if (entity == null)
                return;

            _mapper.Map(donacion, entity);

            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var entity = await _context.Donaciones
                .FirstOrDefaultAsync(d => d.Id == id);

            if (entity == null)
                return;

            _context.Donaciones.Remove(entity);

            await _context.SaveChangesAsync();
        }
    }
}