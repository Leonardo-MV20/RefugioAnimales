using AutoMapper;
using RefugioAnimal.Application.Features.ArticuloInventario;
using RefugioAnimal.Application.Features.ArticuloInventario.Contratos;
using RefugioAnimal.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace RefugioAnimal.Infrastructure.Persistence.ArticulosInventario
{
    public class ArticuloInventarioRepository
        : IArticuloInventarioRepository
    {
        private readonly RefugioContext _context;
        private readonly IMapper _mapper;

        public ArticuloInventarioRepository(
            RefugioContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ArticuloInventarioDto>> GetAll()
        {
            var articulos = await _context.ArticulosInventario
                .OrderBy(a => a.Nombre)
                .ToListAsync();

            return _mapper.Map<IEnumerable<ArticuloInventarioDto>>(articulos);
        }

        public async Task<ArticuloInventarioDto> GetById(Guid id)
        {
            var articulo = await _context.ArticulosInventario
                .FirstOrDefaultAsync(a => a.Id == id);

            return _mapper.Map<ArticuloInventarioDto>(articulo);
        }

        public async Task Insert(ArticuloInventarioRequest articulo)
        {
            var entity =
                _mapper.Map<Domain.Entities.ArticuloInventario>(articulo);

            entity.Id = Guid.NewGuid();

            entity.StockActual = 0;

            _context.ArticulosInventario.Add(entity);

            await _context.SaveChangesAsync();
        }

        public async Task Update(ArticuloInventarioRequest articulo)
        {
            var entity = await _context.ArticulosInventario
                .FirstOrDefaultAsync(a => a.Id == articulo.Id);

            if (entity == null)
                return;

            _mapper.Map(articulo, entity);

            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var entity = await _context.ArticulosInventario
                .FirstOrDefaultAsync(a => a.Id == id);

            if (entity == null)
                return;

            _context.ArticulosInventario.Remove(entity);

            await _context.SaveChangesAsync();
        }
    }
}