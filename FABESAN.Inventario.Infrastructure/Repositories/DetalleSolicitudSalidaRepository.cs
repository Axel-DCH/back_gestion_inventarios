using FABESAN.Inventario.Core.Entities;
using FABESAN.Inventario.Core.Interfaces;
using FABESAN.Inventario.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FABESAN.Inventario.Infrastructure.Repositories
{
	public class DetalleSolicitudSalidaRepository : IDetalleSolicitudSalidaRepository
	{
		private readonly FabLabInventarioContext _context;

		public DetalleSolicitudSalidaRepository(FabLabInventarioContext context)
		{
			_context = context;
		}

		public async Task<DetalleSolicitudSalida?> getById(int id)
		{
			var detalle = await _context.DetalleSolicitudSalida.FindAsync(id);
			return (detalle != null)? detalle : null;
		}
		public async Task<IEnumerable<DetalleSolicitudSalida>> getAll()
		{
			var detalle = await _context.DetalleSolicitudSalida.ToListAsync();
			return (detalle.Any()) ? detalle : Enumerable.Empty<DetalleSolicitudSalida>();
		}
		public async Task<bool> postDetalleSolicitudSalida(DetalleSolicitudSalida d)
		{
			await _context.DetalleSolicitudSalida.AddAsync(d);
			int rows = await _context.SaveChangesAsync();
			return rows > 0;
		}
		public async Task<bool> update(DetalleSolicitudSalida d)
		{
			_context.Update(d);
			int rows = await _context.SaveChangesAsync();
			return rows > 0;
		}
		public async Task<bool> delete(int id)
		{
			var d = await _context.DetalleSolicitudSalida.FindAsync(id);
			if (d != null)
			{
				_context.DetalleSolicitudSalida.Remove(d);
				int rows = await _context.SaveChangesAsync();
				return (rows > 0);
			}
			else
			{
				return false;
			}
		}
        public async Task<IEnumerable<DetalleSolicitudSalidaSQL>> GetDetalleSolicitudSalidaByIdAsync(int solicitudSalidaId)
        {
            var result = await (from de in _context.DetalleSolicitudSalida
                                join ma in _context.Material on de.MaterialId equals ma.MaterialId
                                join cat in _context.Categoria on ma.CategoriaId equals cat.CategoriaId
                                join mo in _context.Modelo on ma.ModeloId equals mo.ModeloId
                                join mar in _context.Marca on ma.MarcaId equals mar.MarcaId
                                where de.SolicitudSalidaId == solicitudSalidaId
                                select new DetalleSolicitudSalidaSQL
                                {
                                    DetalleSolicitudSalidaId = de.DetalleSolicitudSalidaId,
                                    M_descripcion = ma.MDescripcion,
                                    Categoria_descripcion = cat.CategoriaDescripcion,
                                    Marca_descripcion = mar.MarcaDescripcion,
                                    Modelo_descripcion = mo.ModeloDescripcion,
                                    DssCantidadSolicitada = (float)de.DssCantidadSolicitada,
                                    DssCantidadRetornada = (float)de.DssCantidadRetornada,
                                    DssCantidadActual = (float)ma.MCantidadStock,
                                    DssDevolucionEstado = (bool)de.DssDevolucionEstado,
                                    DssMaterialRetornable = (bool)de.DssMaterialRetornable,
                                    FechaInicial = de.FechaInicial,
                                    FechaDevolucion = de.FechaDevolucion,
                                    DiasPrestamo = de.DiasPrestamo,
                                    ImagenURL = ma.ImagenMaterial,
                                }).ToListAsync();

            return result;
        }
		public async Task<IEnumerable<DetalleSalidaSQLBasic>> GetDetallesSalida(int solicitudSalidaID)
		{
			var result = await (from de in _context.DetalleSolicitudSalida
								join ma in _context.Material on de.MaterialId equals ma.MaterialId
								where de.SolicitudSalidaId == solicitudSalidaID
								select new DetalleSalidaSQLBasic
								{
                                    DetalleSolicitudSalidaId = de.DetalleSolicitudSalidaId,
                                    M_descripcion = ma.MDescripcion,
                                    MaterialId = ma.MaterialId,
									CategoriaId = ma.CategoriaId,
                                    MarcaId = ma.MarcaId,
									ModeloId = ma.ModeloId,
                                    mEstado = ma.MEstado,
                                    mCantidadOriginal = ma.MCantidadOriginal,
                                    mCantidadStock = ma.MCantidadStock,
                                    mLimitePeticion = ma.MLimitePeticion,
                                    fechaResgistro = ma.FechaRegistro,
                                    fechaActualizacion = ma.FechaActualizacion,
                                    observación = ma.Observacion,
                                    imageMaterial = ma.ImagenMaterial,
                                    unidadId = ma.UnidadId,
                                    MRetornable = de.DssMaterialRetornable,
                                    cantidadSolicitada = de.DssCantidadSolicitada
                                }

                                ).ToListAsync(); 
			return result;
		}
    }
}
