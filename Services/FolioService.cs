using MemorandumSistema.Data;

namespace MemorandumSistema.Services
{
    public class FolioService
    {
        private readonly ApplicationDbContext _context;

        public FolioService(ApplicationDbContext context)
        {
            _context = context;
        }

        public string GenerarFolio()
        {
            var year = DateTime.Now.Year;
            var prefix = "GER";

            // Contar memorandums del año actual
            var count = _context.Memorandums
                .Count(m => m.FechaCreacion.Year == year) + 1;

            // Limitar a 500 folios por año
            if (count > 500)
            {
                throw new InvalidOperationException("Se ha alcanzado el límite de 500 folios para este año");
            }

            return $"{prefix}/{count.ToString("D3")}/{year}";
        }
    }
}