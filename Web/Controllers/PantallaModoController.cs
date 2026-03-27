using AutoMapper;
using Core.Dominio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Tareo.Aplicacion.Dto;
using Tareo.Dominio.Entidades;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PantallaModoController : ControllerBase
    {
        private readonly IService<PantallaModo> PantallaModoService;
        private readonly IMapper Mapper;

        public PantallaModoController(IService<PantallaModo> PantallaModoService, IMapper mapper)
        {
            this.PantallaModoService = PantallaModoService ?? throw new ArgumentNullException(nameof(PantallaModoService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var entity = PantallaModoService.Get(id);
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<PantallaModo, PantallaModoDto>(entity));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = PantallaModoService.GetAll().OrderBy(x => x.Orden).ToList();
            return Ok(Mapper.Map<IEnumerable<PantallaModo>, IEnumerable<PantallaModoDto>>(list));
        }

        [HttpGet("ubicacion-material")]
        public async Task<IActionResult> GetByUbicacionMaterial([FromQuery] Guid? ubicacionId, [FromQuery] Guid?  ubicacionMaterialId)
        {

            var queryList = PantallaModoService.Query();
            if (ubicacionId.HasValue)
                queryList = queryList.Where(x => x.UbicacionMaterial.UbicacionBalanzaId == ubicacionId.Value);

            if (ubicacionMaterialId.HasValue)
                queryList = queryList.Where(x => x.UbicacionMaterialId == ubicacionMaterialId.Value);
            
            var lista = await queryList.OrderBy(x => x.Orden).Select(x => new PantallaModoDto
            {
                Id = x.Id.ToString(),
                UbicacionMaterialId = x.UbicacionMaterialId.ToString().ToLower(),
                Modo = x.Modo,
                Orden = x.Orden,
                Label = x.Label,
                Sublabel = x.Sublabel,
                Icono = x.Icono,
                Color = x.Color,
                TipoPesaje = x.TipoPesaje,
                RequierePlaca = x.RequierePlaca,
                RequiereDNI = x.RequiereDNI,
                MostrarLED = x.MostrarLED,
                NumeroPesaje = x.NumeroPesaje,
                Pesaje1Label = x.Pesaje1Label,
                Pesaje2Label = x.Pesaje2Label,
                MetodoRecepcion = x.MetodoRecepcion,
                MostrarNota = x.MostrarNota,
                Nota = x.Nota,
                PaginaTitulo = x.PaginaTitulo,
                PaginaSubtitulo = x.PaginaSubtitulo,
                MaterialId = x.UbicacionMaterial.Material.Id.ToString().ToLower(),
                NombreMaterial = x.UbicacionMaterial.Material.Nombre,
                UbicacionBalanzaId = x.UbicacionMaterial.UbicacionBalanzaId.ToString().ToLower(),
                NombreUbicacion = x.UbicacionMaterial.Descripcion,

            }).ToListAsync();

            return Ok(lista);
        }


        [HttpPost]
        public IActionResult Insert([FromBody] PantallaModoDto dto)
        {
            var entity = Mapper.Map<PantallaModoDto, PantallaModo>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<PantallaModo, PantallaModoDto>(PantallaModoService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] PantallaModoDto dto)
        {
            var entity = Mapper.Map<PantallaModoDto, PantallaModo>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<PantallaModo, PantallaModoDto>(PantallaModoService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] PantallaModoDto dto)
        {
            var entity = PantallaModoService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<PantallaModo, PantallaModoDto>(PantallaModoService.UpdateTracked(entity)));
        }
    }
}
