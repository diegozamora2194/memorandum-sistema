using MemorandumSistema.Data;
using MemorandumSistema.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace MemorandumSistema.Controllers.Api
{
    /// <summary>
    /// Controlador de API para operaciones CRUD de Memorandums.
    /// Expone endpoints RESTful para gestionar memorandums.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Proteger la API con autenticación
    public class MemorandumApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Constructor que inyecta el contexto de base de datos.
        /// </summary>
        /// <param name="context">Contexto de base de datos ApplicationDbContext</param>
        public MemorandumApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene todos los memorandums del sistema.
        /// </summary>
        /// <returns>Lista de todos los memorandums</returns>
        /// <response code="200">Retorna la lista de memorandums</response>
        // GET: api/MemorandumApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Memorandum>>> GetMemorandums()
        {
            return await _context.Memorandums
                .Include(m => m.Usuario)
                .Include(m => m.Departamento)
                .ToListAsync();
        }

        /// <summary>
        /// Obtiene un memorandum específico por su ID.
        /// </summary>
        /// <param name="id">ID del memorandum a buscar</param>
        /// <returns>El memorandum encontrado</returns>
        /// <response code="200">Retorna el memorandum solicitado</response>
        /// <response code="404">Si el memorandum no existe</response>
        // GET: api/MemorandumApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Memorandum>> GetMemorandum(int id)
        {
            var memorandum = await _context.Memorandums
                .Include(m => m.Usuario)
                .Include(m => m.Departamento)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (memorandum == null)
            {
                return NotFound();
            }

            return memorandum;
        }

        /// <summary>
        /// Crea un nuevo memorandum.
        /// </summary>
        /// <param name="memorandum">Datos del memorandum a crear</param>
        /// <returns>El memorandum creado</returns>
        /// <response code="201">Retorna el memorandum creado</response>
        /// <response code="400">Si los datos del memorandum son inválidos</response>
        // POST: api/MemorandumApi
        [HttpPost]
        public async Task<ActionResult<Memorandum>> PostMemorandum(Memorandum memorandum)
        {
            // Validar modelo
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Generar folio automático
            memorandum.Folio = GenerarFolioAutomatico();
            memorandum.FechaCreacion = DateTime.Now;

            _context.Memorandums.Add(memorandum);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetMemorandum", new { id = memorandum.Id }, memorandum);
        }

        /// <summary>
        /// Actualiza un memorandum existente.
        /// </summary>
        /// <param name="id">ID del memorandum a actualizar</param>
        /// <param name="memorandum">Nuevos datos del memorandum</param>
        /// <returns>Respuesta sin contenido</returns>
        /// <response code="204">Si la actualización fue exitosa</response>
        /// <response code="400">Si el ID no coincide</response>
        /// <response code="404">Si el memorandum no existe</response>
        // PUT: api/MemorandumApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMemorandum(int id, Memorandum memorandum)
        {
            if (id != memorandum.Id)
            {
                return BadRequest();
            }

            memorandum.FechaModificacion = DateTime.Now;
            _context.Entry(memorandum).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MemorandumExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        /// <summary>
        /// Elimina un memorandum específico.
        /// </summary>
        /// <param name="id">ID del memorandum a eliminar</param>
        /// <returns>Respuesta sin contenido</returns>
        /// <response code="204">Si la eliminación fue exitosa</response>
        /// <response code="404">Si el memorandum no existe</response>
        // DELETE: api/MemorandumApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMemorandum(int id)
        {
            var memorandum = await _context.Memorandums.FindAsync(id);
            if (memorandum == null)
            {
                return NotFound();
            }

            _context.Memorandums.Remove(memorandum);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        /// <summary>
        /// Verifica si un memorandum existe por su ID.
        /// </summary>
        /// <param name="id">ID del memorandum a verificar</param>
        /// <returns>True si existe, False si no</returns>
        private bool MemorandumExists(int id)
        {
            return _context.Memorandums.Any(e => e.Id == id);
        }

        /// <summary>
        /// Genera un folio automático en formato GER/001/2025.
        /// </summary>
        /// <returns>Folio generado automáticamente</returns>
        private string GenerarFolioAutomatico()
        {
            var año = DateTime.Now.Year;
            var conteo = _context.Memorandums.Count(m => m.FechaCreacion.Year == año);
            conteo++;
            return $"GER/{conteo.ToString("D3")}/{año}";
        }

        /// <summary>
        /// Exporta todos los memorandums a formato Excel (.xlsx)
        /// </summary>
        /// <returns>Archivo Excel descargable</returns>
        // GET: api/MemorandumApi/exportar/excel
        [HttpGet("exportar/excel")]
        public async Task<IActionResult> ExportarExcel()
        {
            // Obtener todos los memorandums con sus relaciones
            var memorandums = await _context.Memorandums
                .Include(m => m.Usuario)
                .Include(m => m.Departamento)
                .OrderByDescending(m => m.FechaCreacion)
                .ToListAsync();

            // Configurar licencia de EPPlus (gratuita para uso no comercial)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Crear nuevo paquete de Excel
            using var package = new ExcelPackage();

            // Crear hoja de trabajo
            var worksheet = package.Workbook.Worksheets.Add("Memorandums");

            // ENCABEZADOS
            worksheet.Cells[1, 1].Value = "Folio";
            worksheet.Cells[1, 2].Value = "Asunto";
            worksheet.Cells[1, 3].Value = "De";
            worksheet.Cells[1, 4].Value = "Para";
            worksheet.Cells[1, 5].Value = "Fecha";
            worksheet.Cells[1, 6].Value = "Estatus";
            worksheet.Cells[1, 7].Value = "Departamento";
            worksheet.Cells[1, 8].Value = "Creado por";
            worksheet.Cells[1, 9].Value = "Fecha Creación";
            worksheet.Cells[1, 10].Value = "Contenido";

            // ESTILO PARA ENCABEZADOS
            using (var range = worksheet.Cells[1, 1, 1, 10])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                range.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            }

            // LLENAR DATOS
            for (int i = 0; i < memorandums.Count; i++)
            {
                var row = i + 2; // Empezar en fila 2 (fila 1 son encabezados)
                var m = memorandums[i];

                worksheet.Cells[row, 1].Value = m.Folio;
                worksheet.Cells[row, 2].Value = m.Asunto;
                worksheet.Cells[row, 3].Value = m.De;
                worksheet.Cells[row, 4].Value = m.Para;
                worksheet.Cells[row, 5].Value = m.Fecha.ToString("dd/MM/yyyy");
                worksheet.Cells[row, 6].Value = m.Estatus;
                worksheet.Cells[row, 7].Value = m.Departamento?.Nombre ?? "Sin departamento";
                worksheet.Cells[row, 8].Value = m.Usuario?.NombreCompleto ?? m.Usuario?.Email;
                worksheet.Cells[row, 9].Value = m.FechaCreacion.ToString("dd/MM/yyyy HH:mm");
                worksheet.Cells[row, 10].Value = m.Contenido;

                // COLOREAR CELDA DE ESTATUS
                var statusCell = worksheet.Cells[row, 6];
                if (m.Estatus == "Activo")
                {
                    statusCell.Style.Font.Color.SetColor(System.Drawing.Color.Green);
                    statusCell.Style.Font.Bold = true;
                }
                else if (m.Estatus == "Cancelado")
                {
                    statusCell.Style.Font.Color.SetColor(System.Drawing.Color.Red);
                    statusCell.Style.Font.Bold = true;
                }
                else if (m.Estatus == "Pendiente")
                {
                    statusCell.Style.Font.Color.SetColor(System.Drawing.Color.Orange);
                    statusCell.Style.Font.Bold = true;
                }

                // BORDES PARA TODAS LAS CELDAS DE LA FILA
                using (var rowRange = worksheet.Cells[row, 1, row, 10])
                {
                    rowRange.Style.Border.BorderAround(OfficeOpenXml.Style.ExcelBorderStyle.Thin);
                }
            }

            // AUTO-AJUSTAR ANCHO DE COLUMNAS
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

            // AGREGAR FILTROS
            worksheet.Cells[1, 1, 1, 10].AutoFilter = true;

            // AGREGAR TÍTULO
            worksheet.InsertRow(1, 1);
            worksheet.Cells[1, 1].Value = "REPORTE DE MEMORANDUMS";
            worksheet.Cells[1, 1, 1, 10].Merge = true;
            worksheet.Cells[1, 1].Style.Font.Bold = true;
            worksheet.Cells[1, 1].Style.Font.Size = 14;
            worksheet.Cells[1, 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            worksheet.Cells[1, 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            worksheet.Cells[1, 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);

            // CONGELAR PANEL (encabezados visibles al desplazar)
            worksheet.View.FreezePanes(3, 1);

            // NOMBRE DEL ARCHIVO
            var fileName = $"Memorandums_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

            // DEVOLVER ARCHIVO EXCEL
            return File(package.GetAsByteArray(), contentType, fileName);
        }

    }
}