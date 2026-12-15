using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebComplejoDeportivo_MCV.Data;
using WebComplejoDeportivo_MCV.Models;
using WebComplejoDeportivo_MCV.Models.Enum;

public class ReservasController : Controller
{
    private readonly ComplejoDbContext _context;
    private readonly UserManager<Usuario> _userManager;

    public ReservasController(ComplejoDbContext context, UserManager<Usuario> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // GET: RESERVAS
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var query = _context.Reservas
            .Include(r => r.Cancha)
            .Include(r => r.Reservante)
                .ThenInclude(res => res.Usuario)
            .Include(r => r.Pagos)
            .AsQueryable();

        // Si es un cliente normal, solo ve sus propias reservas
        if (!User.IsInRole("Administrador") && !User.IsInRole("Empleado"))
        {
            query = query.Where(r => r.Reservante.UsuarioId == user!.Id);
        }

        var reservas = await query
            .OrderByDescending(r => r.Fecha)
            .ThenBy(r => r.HoraInicio)
            .ToListAsync();

        return View(reservas);
    }

    // GET: RESERVAS/Details/5
    [Authorize]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas
            .Include(r => r.Cancha)
            .Include(r => r.Reservante)
                .ThenInclude(res => res.Usuario)
            .Include(r => r.Pagos)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (reserva == null)
        {
            return NotFound();
        }

        return View(reserva);
    }

    // GET: RESERVAS/Create
    public IActionResult Create()
    {
        ViewBag.Canchas = _context.Canchas.Where(c => c.Activa).ToList();
        return View();
    }

    // ENDPOINT AJAX: Devuelve horarios ocupados y franja activa de la cancha para ese día
    [HttpGet]
    public async Task<IActionResult> GetDisponibilidad(int canchaId, string fecha)
    {
        if (!DateOnly.TryParse(fecha, out DateOnly fechaConsulta))
        {
            return BadRequest("Fecha inválida");
        }

        var horasOcupadas = await _context.Reservas
            .Where(r => r.CanchaId == canchaId
                     && r.Fecha == fechaConsulta
                     && r.Estado != EstadoReserva.Cancelada)
            .Select(r => r.HoraInicio.ToString(@"hh\:mm"))
            .ToListAsync();

        var diaSemana = fechaConsulta.DayOfWeek;
        var franjaConfigurada = await _context.HorariosDisponibles
            .FirstOrDefaultAsync(h => h.CanchaId == canchaId && h.DiaSemana == diaSemana && h.Activo);

        int horaMin = franjaConfigurada != null ? franjaConfigurada.HoraDesde.Hours : 8;
        int horaMax = franjaConfigurada != null ? franjaConfigurada.HoraHasta.Hours : 23;

        return Json(new
        {
            ocupados = horasOcupadas,
            horaDesde = horaMin,
            horaHasta = horaMax
        });
    }

    // POST: RESERVAS/Create
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CanchaId,Fecha,HoraInicio,HoraFin,Observaciones")] Reserva reserva, int PorcentajePago, string MetodoPago)
    {
        // Validar que la fecha no sea anterior a hoy
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        if (reserva.Fecha < hoy)
        {
            ModelState.AddModelError("Fecha", "No podés realizar una reserva en una fecha anterior a hoy.");
            ViewBag.Canchas = _context.Canchas.Where(c => c.Activa).ToList();
            return View(reserva);
        }

        var cancha = await _context.Canchas.FindAsync(reserva.CanchaId);

        if (cancha == null)
        {
            return NotFound();
        }

        // Validar que no se haya ocupado ese turno en el interín
        bool turnoOcupado = await _context.Reservas.AnyAsync(r =>
            r.CanchaId == reserva.CanchaId &&
            r.Fecha == reserva.Fecha &&
            r.HoraInicio == reserva.HoraInicio &&
            r.Estado != EstadoReserva.Cancelada);

        if (turnoOcupado)
        {
            ModelState.AddModelError("", "Lo sentimos, ese horario acaba de ser reservado por otro usuario.");
            ViewBag.Canchas = _context.Canchas.Where(c => c.Activa).ToList();
            return View(reserva);
        }

        // Obtener el usuario logueado y buscar/crear su perfil de Reservante
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var reservante = await _context.Reservantes.FirstOrDefaultAsync(r => r.UsuarioId == user.Id);

        if (reservante == null)
        {
            reservante = new Reservante
            {
                UsuarioId = user.Id,
                Telefono = user.PhoneNumber ?? "Sin teléfono",
                Inasistencias = 0,
                Activo = true
            };
            _context.Reservantes.Add(reservante);
            await _context.SaveChangesAsync();
        }

        reserva.ReservanteId = reservante.Id;
        reserva.Precio = cancha.PrecioTurno;
        reserva.Estado = EstadoReserva.Pendiente;
        reserva.FechaCreacion = DateTime.Now;

        Pago pago = new PagoEfectivo();
        pago.Estado = EstadoPago.Pendiente;

        if (PorcentajePago == 50)
        {
            pago = new PagoTransferencia();
            pago.Importe = reserva.Precio / 2;
        }
        else if (PorcentajePago == 100)
        {
            pago = new PagoMercadoPago();
            pago.Importe = reserva.Precio;
        }

        try
        {
            pago.Estado = EstadoPago.Confirmado;
            reserva.Estado = EstadoReserva.Confirmada;
            reserva.Pagos.Add(pago);
        }
        catch (Exception)
        {
            throw;
        }

        ModelState.Remove("Reservante");
        ModelState.Remove("Cancha");
        ModelState.Remove("RowVersion");

        if (ModelState.IsValid)
        {
            _context.Add(reserva);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Canchas = _context.Canchas.Where(c => c.Activa).ToList();
        return View(reserva);
    }

    // GET: RESERVAS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva == null)
        {
            return NotFound();
        }
        return View(reserva);
    }

    // POST: RESERVAS/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,ReservanteId,CanchaId,Fecha,HoraInicio,HoraFin,Precio,Estado,FechaCreacion,Observaciones,RowVersion,Reservante,Cancha,Pagos")] Reserva reserva)
    {
        if (id != reserva.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(reserva);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReservaExists(reserva.Id))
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
        return View(reserva);
    }

    // GET: RESERVAS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var reserva = await _context.Reservas
            .FirstOrDefaultAsync(m => m.Id == id);
        if (reserva == null)
        {
            return NotFound();
        }

        return View(reserva);
    }

    // POST: RESERVAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var reserva = await _context.Reservas.FindAsync(id);
        if (reserva != null)
        {
            _context.Reservas.Remove(reserva);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ReservaExists(int? id)
    {
        return _context.Reservas.Any(e => e.Id == id);
    }
}
