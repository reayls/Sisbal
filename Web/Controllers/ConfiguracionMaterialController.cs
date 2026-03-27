using AutoMapper;
using Core.Dominio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Tareo.Aplicacion.Dto;
using Tareo.Dominio.Entidades;

namespace Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ConfiguracionMaterialController : ControllerBase
    {
        private readonly IService<ConfiguracionMaterial> ConfiguracionMaterialService;
        private readonly IMapper Mapper;

        public ConfiguracionMaterialController(IService<ConfiguracionMaterial> ConfiguracionMaterialService, IMapper mapper)
        {
            this.ConfiguracionMaterialService = ConfiguracionMaterialService ?? throw new ArgumentNullException(nameof(ConfiguracionMaterialService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var entity = ConfiguracionMaterialService.Get(id);
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<ConfiguracionMaterial, ConfiguracionMaterialDto>(entity));
        }

        [HttpGet("material/{materialId}")]
        public IActionResult GetByMaterial(Guid materialId)
        {
            var list = ConfiguracionMaterialService.FindAll(x => x.MaterialId == materialId).ToList();
            return Ok(Mapper.Map<IEnumerable<ConfiguracionMaterial>, IEnumerable<ConfiguracionMaterialDto>>(list));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = ConfiguracionMaterialService.GetAll().OrderByDescending(x => x.FECHA_CREACION).ToList();
            return Ok(Mapper.Map<IEnumerable<ConfiguracionMaterial>, IEnumerable<ConfiguracionMaterialDto>>(list));
        }

        [HttpPost]
        public IActionResult Insert([FromBody] ConfiguracionMaterialDto dto)
        {
            var entity = Mapper.Map<ConfiguracionMaterialDto, ConfiguracionMaterial>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<ConfiguracionMaterial, ConfiguracionMaterialDto>(ConfiguracionMaterialService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] ConfiguracionMaterialDto dto)
        {
            var entity = Mapper.Map<ConfiguracionMaterialDto, ConfiguracionMaterial>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<ConfiguracionMaterial, ConfiguracionMaterialDto>(ConfiguracionMaterialService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] ConfiguracionMaterialDto dto)
        {
            var entity = ConfiguracionMaterialService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<ConfiguracionMaterial, ConfiguracionMaterialDto>(ConfiguracionMaterialService.UpdateTracked(entity)));
        }
    }
}
