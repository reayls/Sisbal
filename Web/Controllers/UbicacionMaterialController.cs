using AutoMapper;
using Core.Dominio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Aplicacion.Dto;
using Tareo.Dominio.Entidades;

namespace Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UbicacionMaterialController : ControllerBase
    {
        private readonly IService<UbicacionMaterial> UbicacionMaterialService;
        private readonly IMapper Mapper;

        public UbicacionMaterialController(
            IService<UbicacionMaterial> UbicacionMaterialService,
            IMapper mapper)
        {
            this.UbicacionMaterialService = UbicacionMaterialService ?? throw new ArgumentNullException(nameof(UbicacionMaterialService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        // ── GET por ID (projection) ──
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var dto = await UbicacionMaterialService.Query()
                .Where(x => x.Id == id)
                .Select(x => new UbicacionMaterialDto
                {
                    Id = x.Id.ToString(),
                    UbicacionBalanzaId = x.UbicacionBalanzaId.ToString().ToLower(),
                    MaterialId = x.MaterialId.ToString().ToLower(),
                    Visible = x.Visible,
                    Orden = x.Orden,
                    ModosPermitidos = x.ModosPermitidos,
                    ColorAcento = x.ColorAcento,
                    Descripcion = x.Descripcion,
                    NombreMaterial = x.Material.Nombre,
                    CodigoMaterial = x.Material.Codigo,
                    IconoMaterial = x.Material.Icono,
                    NombreUbicacion = x.UbicacionBalanza.Nombre
                })
                .FirstOrDefaultAsync();

            if (dto == null) return NotFound();
            return Ok(dto);
        }

        // ── GET todos (projection) ──
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await UbicacionMaterialService.Query()
                .OrderBy(x => x.Orden)
                .Select(x => new UbicacionMaterialDto
                {
                    Id = x.Id.ToString(),
                    UbicacionBalanzaId = x.UbicacionBalanzaId.ToString().ToLower(),
                    MaterialId = x.MaterialId.ToString().ToLower(),
                    Visible = x.Visible,
                    Orden = x.Orden,
                    ModosPermitidos = x.ModosPermitidos,
                    ColorAcento = x.ColorAcento,
                    Descripcion = x.Descripcion,
                    NombreMaterial = x.Material.Nombre,
                    CodigoMaterial = x.Material.Codigo,
                    IconoMaterial = x.Material.Icono,
                    NombreUbicacion = x.UbicacionBalanza.Nombre
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpGet("ubicacion/{ubicacionBalanzaId}")]
        public async Task<IActionResult> GetByUbicacion(Guid ubicacionBalanzaId)
        {
            var list = await UbicacionMaterialService.Query()
                .Where(x => x.UbicacionBalanzaId == ubicacionBalanzaId)
                .OrderBy(x => x.Orden)
                .Select(x => new UbicacionMaterialDto
                {
                    Id = x.Id.ToString().ToLower(),
                    UbicacionBalanzaId = x.UbicacionBalanzaId.ToString().ToLower(),
                    MaterialId = x.MaterialId.ToString().ToLower(),
                    Visible = x.Visible,
                    Orden = x.Orden,
                    ModosPermitidos = x.ModosPermitidos,
                    ColorAcento = x.ColorAcento,
                    Descripcion = x.Descripcion,
                    NombreMaterial = x.Material.Nombre,
                    CodigoMaterial = x.Material.Codigo,
                    IconoMaterial = x.Material.Icono,
                    NombreUbicacion = x.UbicacionBalanza.Nombre
                })
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public IActionResult Insert([FromBody] UbicacionMaterialDto dto)
        {
            var entity = Mapper.Map<UbicacionMaterialDto, UbicacionMaterial>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<UbicacionMaterial, UbicacionMaterialDto>(UbicacionMaterialService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] UbicacionMaterialDto dto)
        {
            var entity = Mapper.Map<UbicacionMaterialDto, UbicacionMaterial>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<UbicacionMaterial, UbicacionMaterialDto>(UbicacionMaterialService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] UbicacionMaterialDto dto)
        {
            var entity = UbicacionMaterialService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<UbicacionMaterial, UbicacionMaterialDto>(UbicacionMaterialService.UpdateTracked(entity)));
        }
    }
}
