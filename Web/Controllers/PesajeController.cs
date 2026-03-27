using AutoMapper;
using Core.Dominio;
using Core.Dominio.Util;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Aplicacion.Dto;
using Tareo.Dominio.Entidades;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PesajeController : ControllerBase
    {
        private readonly IService<Pesaje> PesajeService;
        private readonly IService<ConfiguracionSistema> ConfiguracionSistemaService;
        private readonly IMapper Mapper;

        public PesajeController(
            IService<Pesaje> PesajeService,
            IService<ConfiguracionSistema> configuracionSistemaService,
            IMapper mapper)
        {
            this.PesajeService = PesajeService ?? throw new ArgumentNullException(nameof(PesajeService));
            this.ConfiguracionSistemaService = configuracionSistemaService ?? throw new ArgumentNullException(nameof(configuracionSistemaService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        // GET /api/Pesaje/{id}
        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var entity = PesajeService.Get(id);
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<Pesaje, PesajeDto>(entity));
        }

        // GET /api/Pesaje/GetList/?estacionId=&materialId=&estado=
        [AllowAnonymous]
        [HttpGet("list")]
        public async Task<IActionResult> GetList([FromQuery] Guid? estacionId, [FromQuery] Guid? materialId, [FromQuery] string? estado)
        {
            var query = PesajeService.Query();

            if (estacionId.HasValue)
                query = query.Where(x => x.UbicacionBalanzaId == estacionId.Value);

            if (materialId.HasValue)
                query = query.Where(x => x.MaterialId == materialId.Value);

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(x => x.EstadoPesaje == estado);

            var list = await query
                .OrderByDescending(x => x.FECHA_CREACION)
                .Select(x => new PesajeDto
                {
                    Id = x.Id.ToString(),
                    CodigoPesaje = x.CodigoPesaje,
                    UbicacionBalanzaId = x.UbicacionBalanzaId.ToString().ToLower(),
                    MaterialId = x.MaterialId.ToString().ToLower(),
                    ConductorId = x.ConductorId.HasValue ? x.ConductorId.Value.ToString().ToLower() : null,
                    VehiculoId = x.VehiculoId.HasValue ? x.VehiculoId.Value.ToString().ToLower() : null,
                    Modo = x.Modo,
                    TipoPesaje = x.TipoPesaje,
                    Peso1 = x.Peso1,
                    FechaPeso1 = x.FechaPeso1,
                    UsuarioPeso1 = x.UsuarioPeso1,
                    Peso2 = x.Peso2,
                    FechaPeso2 = x.FechaPeso2,
                    UsuarioPeso2 = x.UsuarioPeso2,
                    PesoNeto = x.PesoNeto,
                    EstadoPesaje = x.EstadoPesaje,
                    PesajeDespachoId = x.PesajeDespachoId.HasValue ? x.PesajeDespachoId.Value.ToString().ToLower() : null,
                    QRCode = x.QRCode,
                    GuiaRemision = x.GuiaRemision,
                    RUCRemitente = x.RUCRemitente,
                    RazonSocial = x.RazonSocial,
                    NumeroTicketImpreso = x.NumeroTicketImpreso,
                    PlacaCarreta = x.PlacaCarreta,
                    // Campos de navegación (JOINs automáticos)
                    Placa = x.Vehiculo != null ? x.Vehiculo.Placa : null,
                    DNI = x.Conductor != null ? x.Conductor.DNI : null,
                    NombreConductor = x.Conductor != null ? x.Conductor.Nombre : null
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET /api/Pesaje/count?estacionId=&materialId=&estado=
        [AllowAnonymous]
        [HttpGet("count")]
        public async Task<IActionResult> GetCount([FromQuery] Guid? estacionId, [FromQuery] Guid? materialId, [FromQuery] string? estado)
        {
            var query = PesajeService.Query();

            if (estacionId.HasValue)
                query = query.Where(x => x.UbicacionBalanzaId == estacionId.Value);

            if (materialId.HasValue)
                query = query.Where(x => x.MaterialId == materialId.Value);

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(x => x.EstadoPesaje == estado);

            var count = await query.CountAsync();
            return Ok(new { count });
        }

        // GET /api/Pesaje/pendientes?dni=&placa=&materialId=
        [AllowAnonymous]
        [HttpGet("pendientes")]
        public async Task<IActionResult> GetPendientes([FromQuery] string dni, [FromQuery] string? placa, [FromQuery] Guid? materialId)
        {
            var query = PesajeService.Query().Where(x => x.EstadoPesaje == "PENDIENTE");

            if (!string.IsNullOrEmpty(dni))
                query = query.Where(x => x.Conductor.DNI == dni);

            if (materialId.HasValue)
                query = query.Where(x => x.MaterialId == materialId.Value);

            if (!string.IsNullOrEmpty(placa))
                query = query.Where(x => x.Vehiculo.Placa == placa);

            var list = await query
                .OrderByDescending(x => x.FECHA_CREACION)
                .Select(x => new PesajeDto
                {
                    Id = x.Id.ToString(),
                    CodigoPesaje = x.CodigoPesaje,
                    UbicacionBalanzaId = x.UbicacionBalanzaId.ToString(),
                    MaterialId = x.MaterialId.ToString(),
                    ConductorId = x.ConductorId.HasValue ? x.ConductorId.Value.ToString().ToLower() : null,
                    VehiculoId = x.VehiculoId.HasValue ? x.VehiculoId.Value.ToString().ToLower() : null,
                    Modo = x.Modo,
                    TipoPesaje = x.TipoPesaje,
                    Peso1 = x.Peso1,
                    FechaPeso1 = x.FechaPeso1,
                    UsuarioPeso1 = x.UsuarioPeso1,
                    Peso2 = x.Peso2,
                    FechaPeso2 = x.FechaPeso2,
                    UsuarioPeso2 = x.UsuarioPeso2,
                    PesoNeto = x.PesoNeto,
                    EstadoPesaje = x.EstadoPesaje,
                    PesajeDespachoId = x.PesajeDespachoId.HasValue ? x.PesajeDespachoId.Value.ToString().ToLower() : null,
                    QRCode = x.QRCode,
                    GuiaRemision = x.GuiaRemision,
                    RUCRemitente = x.RUCRemitente,
                    RazonSocial = x.RazonSocial,
                    NumeroTicketImpreso = x.NumeroTicketImpreso,
                    PlacaCarreta = x.PlacaCarreta,
                    // Campos de navegación (JOINs automáticos)
                    Placa = x.Vehiculo != null ? x.Vehiculo.Placa : null,
                    DNI = x.Conductor != null ? x.Conductor.DNI : null,
                    NombreConductor = x.Conductor != null ? x.Conductor.Nombre : null
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET /api/Pesaje/ticket/{codigoPesaje}
        [AllowAnonymous]
        [HttpGet("ticket/{codigoPesaje}")]
        public async Task<IActionResult> GetByTicket(int codigoPesaje)
        {
            var pesajeTicket = await PesajeService.Query().Where(x => x.CodigoPesaje == codigoPesaje && x.EstadoPesaje == "COMPLETADO" && x.Modo == "despacho")
                .Select(x => new PesajeDto
                {
                    Id = x.Id.ToString(),
                    CodigoPesaje = x.CodigoPesaje,
                    UbicacionBalanzaId = x.UbicacionBalanzaId.ToString(),
                    MaterialId = x.MaterialId.ToString(),
                    ConductorId = x.ConductorId.HasValue ? x.ConductorId.Value.ToString().ToLower() : null,
                    VehiculoId = x.VehiculoId.HasValue ? x.VehiculoId.Value.ToString().ToLower() : null,
                    Modo = x.Modo,
                    TipoPesaje = x.TipoPesaje,
                    Peso1 = x.Peso1,
                    FechaPeso1 = x.FechaPeso1,
                    UsuarioPeso1 = x.UsuarioPeso1,
                    Peso2 = x.Peso2,
                    FechaPeso2 = x.FechaPeso2,
                    UsuarioPeso2 = x.UsuarioPeso2,
                    PesoNeto = x.PesoNeto,
                    EstadoPesaje = x.EstadoPesaje,
                    PesajeDespachoId = x.PesajeDespachoId.HasValue ? x.PesajeDespachoId.Value.ToString().ToLower() : null,
                    QRCode = x.QRCode,
                    GuiaRemision = x.GuiaRemision,
                    RUCRemitente = x.RUCRemitente,
                    RazonSocial = x.RazonSocial,
                    NumeroTicketImpreso = x.NumeroTicketImpreso,
                    // Campos de navegación (JOINs automáticos)
                    Placa = x.Vehiculo != null ? x.Vehiculo.Placa : null,
                    DNI = x.Conductor != null ? x.Conductor.DNI : null,
                    NombreConductor = x.Conductor != null ? x.Conductor.Nombre : null
                }).FirstOrDefaultAsync();


            if (pesajeTicket == null) return NotFound();

            // Verificar si ya fue recepcionado
            var yaRecepcionado = PesajeService.Find(x =>
                x.PesajeDespachoId == new Guid(pesajeTicket.Id) &&
                x.Modo == "recepcion");

            return Ok(new { pesaje = pesajeTicket, yaRecepcionado = yaRecepcionado != null });
        }

        // POST /api/Pesaje — Crear Pesaje 1 o Pesaje Único
        [AllowAnonymous]
        [HttpPost]
        public IActionResult Insert([FromBody] PesajeDto dto)
        {
            var entity = Mapper.Map<PesajeDto, Pesaje>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            // Calcular peso neto si es pesaje único
            if (entity.TipoPesaje == "single" && entity.Peso1.HasValue)
            {
                entity.PesoNeto = entity.Peso1;
                entity.EstadoPesaje = "COMPLETADO";
            }
            else
            {
                entity.EstadoPesaje = "PENDIENTE";
            }

            entity.FechaPeso1 = Fecha.getFechaActualMilliseconds();
            entity.UsuarioPeso1 = identityName;

            return Ok(Mapper.Map<Pesaje, PesajeDto>(PesajeService.Insert(entity)));
        }

        // PUT /api/Pesaje/{id}/peso2 — Completar Pesaje 2
        [AllowAnonymous]
        [HttpPut("{id}/peso2")]
        public IActionResult CompletarPeso2(Guid id, [FromBody] PesajeDto dto)
        {
            var entity = PesajeService.Get(id);
            if (entity == null) return NotFound();

            if (entity.EstadoPesaje != "PENDIENTE")
                return BadRequest("El pesaje no está en estado PENDIENTE.");

            var identityName = User?.Identity?.Name ?? "system";
            entity.Peso2 = dto.Peso2;
            entity.FechaPeso2 = Fecha.getFechaActualMilliseconds();
            entity.UsuarioPeso2 = identityName;
            entity.PesoNeto = Math.Abs((entity.Peso2 ?? 0) - (entity.Peso1 ?? 0));
            entity.EstadoPesaje = "COMPLETADO";
            entity.AsUpdate(identityName);

            PesajeService.UpdateTracked(entity);
            return Ok(Mapper.Map<Pesaje, PesajeDto>(entity));
        }

        // POST /api/Pesaje/recepcion-ticket
        [AllowAnonymous]
        [HttpPost("recepcion-ticket")]
        public IActionResult RecepcionTicket([FromBody] PesajeDto dto)
        {
            if (string.IsNullOrEmpty(dto.PesajeDespachoId))
                return BadRequest("PesajeDespachoId es requerido.");

            var despachoId = Guid.Parse(dto.PesajeDespachoId);

            // Verificar que no esté ya recepcionado
            var yaRecepcionado = PesajeService.Find(x =>
                x.PesajeDespachoId == despachoId &&
                x.Modo == "recepcion");

            if (yaRecepcionado != null)
                return BadRequest("Este despacho ya fue recepcionado.");

            var entity = Mapper.Map<PesajeDto, Pesaje>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);
            entity.Modo = "recepcion";
            entity.EstadoPesaje = "RECEPCIONADO";
            entity.FechaPeso1 = Fecha.getFechaActualMilliseconds();
            entity.UsuarioPeso1 = identityName;

            return Ok(Mapper.Map<Pesaje, PesajeDto>(PesajeService.Insert(entity)));
        }

        // POST /api/Pesaje/recepcion-qr
        [AllowAnonymous]
        [HttpPost("recepcion-qr")]
        public IActionResult RecepcionQR([FromBody] PesajeDto dto)
        {
            if (string.IsNullOrEmpty(dto.QRCode))
                return BadRequest("QRCode es requerido.");

            // Verificar QR duplicado
            var yaRegistrado = PesajeService.Find(x => x.QRCode == dto.QRCode);
            if (yaRegistrado != null)
                return BadRequest("Este QR ya fue registrado.");

            var entity = Mapper.Map<PesajeDto, Pesaje>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);
            entity.Modo = "recepcion";
            entity.TipoPesaje = "qr-sunat";
            entity.EstadoPesaje = "RECEPCIONADO";
            entity.FechaPeso1 = Fecha.getFechaActualMilliseconds();
            entity.UsuarioPeso1 = identityName;

            if (entity.Peso1.HasValue)
                entity.PesoNeto = entity.Peso1;

            return Ok(Mapper.Map<Pesaje, PesajeDto>(PesajeService.Insert(entity)));
        }

        // PUT /api/Pesaje — Update general
        [HttpPut]
        public IActionResult Update([FromBody] PesajeDto dto)
        {
            var entity = Mapper.Map<PesajeDto, Pesaje>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<Pesaje, PesajeDto>(PesajeService.UpdateAttach(entity)));
        }

        // DELETE /api/Pesaje
        [HttpDelete]
        public IActionResult Delete([FromBody] PesajeDto dto)
        {
            var entity = PesajeService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<Pesaje, PesajeDto>(PesajeService.UpdateTracked(entity)));
        }

        // POST /api/Pesaje/{id}/registrar-impresion
        [AllowAnonymous]
        [HttpPost("{id}/registrar-impresion")]
        public IActionResult RegistrarImpresion(Guid id)
        {
            var entity = PesajeService.Get(id);
            if (entity == null) return NotFound(new { message = "Pesaje no encontrado." });

            // Obtener límite de reimpresiones desde ConfiguracionSistema
            var maxConfig = ConfiguracionSistemaService.GetAll()
                .FirstOrDefault(c => c.Categoria == "impresora" && c.Clave == "maxReimpresiones");

            int maxReimpresiones = 5; // valor por defecto
            if (maxConfig != null && int.TryParse(maxConfig.Valor, out var parsed))
                maxReimpresiones = parsed;

            if (entity.NumeroTicketImpreso >= maxReimpresiones)
            {
                return BadRequest(new
                {
                    message = $"Se alcanzó el límite máximo de impresiones ({maxReimpresiones}).",
                    impresiones = entity.NumeroTicketImpreso,
                    limite = maxReimpresiones
                });
            }

            entity.NumeroTicketImpreso++;
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);
            PesajeService.UpdateTracked(entity);

            return Ok(new
            {
                impresiones = entity.NumeroTicketImpreso,
                limite = maxReimpresiones
            });
        }
    }
}
