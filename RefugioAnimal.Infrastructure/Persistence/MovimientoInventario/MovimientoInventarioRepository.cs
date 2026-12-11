using AutoMapper;
using RefugioAnimal.Application.Features.MovimientoInventario;
using RefugioAnimal.Application.Features.MovimientoInventario.Contratos;
using RefugioAnimal.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace RefugioAnimal.Infrastructure.Persistence.MovimientosInventario
{
    public class MovimientoInventarioRepository
        : IMovimientoInventarioRepository
    {
        private readonly RefugioContext _context;
        private readonly IMapper _mapper;

        public MovimientoInventarioRepository(
            RefugioContext context,
            IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MovimientoInventarioDto>> GetAll()
        {
            var movimientos = await _context.MovimientosInventario
                .Include(m => m.ArticuloInventario)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();

            return _mapper.Map<IEnumerable<MovimientoInventarioDto>>(
                movimientos);
        }

        public async Task<MovimientoInventarioDto> GetById(Guid id)
        {
            var movimiento = await _context.MovimientosInventario
                .Include(m => m.ArticuloInventario)
                .FirstOrDefaultAsync(m => m.Id == id);

            return _mapper.Map<MovimientoInventarioDto>(movimiento);
        }

        public async Task<IEnumerable<MovimientoInventarioDto>> GetByArticuloId(
            Guid articuloId)
        {
            var movimientos = await _context.MovimientosInventario
                .Include(m => m.ArticuloInventario)
                .Where(m => m.ArticuloInventarioId == articuloId)
                .OrderByDescending(m => m.Fecha)
                .ToListAsync();

            return _mapper.Map<IEnumerable<MovimientoInventarioDto>>(
                movimientos);
        }

        public async Task<bool> Insert(
            MovimientoInventarioRequest movimiento)
        {
            var articulo = await _context.ArticulosInventario
                .FirstOrDefaultAsync(
                    a => a.Id == movimiento.ArticuloInventarioId);

            if (articulo == null || !articulo.EstaActivo)
            {
                return false;
            }

            if (movimiento.Cantidad <= 0)
            {
                return false;
            }

            if (movimiento.TipoMovimiento == "Entrada")
            {
                articulo.StockActual =
                    articulo.StockActual + movimiento.Cantidad;
            }
            else if (movimiento.TipoMovimiento == "Salida")
            {
                if (movimiento.Cantidad > articulo.StockActual)
                {
                    return false;
                }

                articulo.StockActual =
                    articulo.StockActual - movimiento.Cantidad;
            }
            else
            {
                return false;
            }

            var entity =
                _mapper.Map<Domain.Entities.MovimientoInventario>(
                    movimiento);

            entity.Id = Guid.NewGuid();

            _context.MovimientosInventario.Add(entity);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}