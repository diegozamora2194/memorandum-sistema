using MemorandumSistema.Data;
using MemorandumSistema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace MemorandumSistema.Controllers
{
    [Authorize] // Solo usuarios autenticados pueden acceder
    public class MemorandumController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MemorandumController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Memorandum
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var memorandums = await _context.Memorandums
                .Include(m => m.Usuario)
                .Where(m => m.UsuarioId == userId)
                .OrderByDescending(m => m.FechaCreacion)
                .ToListAsync();

            return View(memorandums);
        }

        // GET: Memorandum/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var memorandum = await _context.Memorandums
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (memorandum == null)
            {
                return NotFound();
            }

            // Verificar que el memorandum pertenezca al usuario actual
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (memorandum.UsuarioId != userId)
            {
                return Forbid(); // No tiene permiso
            }

            return View(memorandum);
        }

        // GET: Memorandum/Create
        // GET: Memorandum/Create
        public IActionResult Create()
        {
            // Generar folio automático
            var folio = GenerarFolioAutomatico();
            ViewData["FolioGenerado"] = folio;

            // Obtener lista de departamentos activos para el dropdown
            ViewData["DepartamentoId"] = new SelectList(_context.Departamentos
                .Where(d => d.Activo)
                .OrderBy(d => d.Nombre),
                "Id",
                "Nombre");

            return View();
        }

        // POST: Memorandum/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Memorandum memorandum)
        {
            // Remover errores de validación de campos que se generan automáticamente
            ModelState.Remove("Folio");
            ModelState.Remove("UsuarioId");
            ModelState.Remove("FechaCreacion");

            if (ModelState.IsValid)
            {
                try
                {
                    // Obtener usuario actual
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    var user = await _userManager.FindByIdAsync(userId);

                    // Generar folio con formato correcto: GER/001/2025
                    memorandum.Folio = GenerarFolioAutomatico();

                    // Asignar valores automáticos
                    memorandum.UsuarioId = userId;
                    memorandum.FechaCreacion = DateTime.Now;
                    memorandum.Estatus = memorandum.Estatus ?? "Activo";

                    // Si el usuario no puso "De", usar su nombre
                    if (string.IsNullOrEmpty(memorandum.De) && user != null)
                    {
                        memorandum.De = user.NombreCompleto ?? user.Email;
                    }

                    _context.Add(memorandum);
                    await _context.SaveChangesAsync();

                    // Redirigir a la lista después de guardar exitosamente
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Agregar mensaje de error a la vista
                    ModelState.AddModelError("", $"Error al guardar: {ex.Message}");
                }
            }

            // Si hay errores, volver a mostrar el formulario
            return View(memorandum);
        }

        // GET: Memorandum/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var memorandum = await _context.Memorandums.FindAsync(id);
            if (memorandum == null)
            {
                return NotFound();
            }

            // Verificar que el memorandum pertenezca al usuario actual
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (memorandum.UsuarioId != userId)
            {
                return Forbid();
            }

            return View(memorandum);
        }

        // POST: Memorandum/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Folio,De,Para,Fecha,Asunto,Contenido,Estatus,MotivoCancelacion,FechaCancelacion,UsuarioId")] Memorandum memorandum)
        {
            if (id != memorandum.Id)
            {
                return NotFound();
            }

            // Verificar que el memorandum pertenezca al usuario actual
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (memorandum.UsuarioId != userId)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    memorandum.FechaModificacion = DateTime.Now;
                    _context.Update(memorandum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MemorandumExists(memorandum.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(memorandum);
        }

        // GET: Memorandum/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var memorandum = await _context.Memorandums
                .Include(m => m.Usuario)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (memorandum == null)
            {
                return NotFound();
            }

            // Verificar que el memorandum pertenezca al usuario actual
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (memorandum.UsuarioId != userId)
            {
                return Forbid();
            }

            return View(memorandum);
        }

        // POST: Memorandum/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var memorandum = await _context.Memorandums.FindAsync(id);

            if (memorandum != null)
            {
                // Verificar que el memorandum pertenezca al usuario actual
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (memorandum.UsuarioId == userId)
                {
                    _context.Memorandums.Remove(memorandum);
                    await _context.SaveChangesAsync();
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private bool MemorandumExists(int id)
        {
            return _context.Memorandums.Any(e => e.Id == id);
        }

        private string GenerarFolioAutomatico()
        {
            try
            {
                // Obtener año actual
                var año = DateTime.Now.Year;

                // Contar cuántos memorandums hay este año
                // Incluir un Where para asegurar que no sea null
                var conteo = _context.Memorandums
                    .Where(m => m.FechaCreacion.Year == año)
                    .Count();

                // Incrementar contador
                conteo++;

                // Formatear: GER/001/2025
                return $"GER/{conteo.ToString("D3")}/{año}";
            }
            catch (Exception ex)
            {
                // Si hay error (por ejemplo, base de datos no disponible)
                // Usar un número basado en la fecha/hora actual
                var fallbackNumber = DateTime.Now.Ticks.ToString().Substring(12, 3);
                return $"GER/{fallbackNumber}/{DateTime.Now.Year}";
            }
        }
    }
}