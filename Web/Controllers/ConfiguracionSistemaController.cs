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
    public class ConfiguracionSistemaController : ControllerBase
    {
        private readonly IService<ConfiguracionSistema> ConfiguracionSistemaService;
        private readonly IMapper Mapper;

        public ConfiguracionSistemaController(IService<ConfiguracionSistema> ConfiguracionSistemaService, IMapper mapper)
        {
            this.ConfiguracionSistemaService = ConfiguracionSistemaService ?? throw new ArgumentNullException(nameof(ConfiguracionSistemaService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var entity = ConfiguracionSistemaService.Get(id);
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<ConfiguracionSistema, ConfiguracionSistemaDto>(entity));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = ConfiguracionSistemaService.GetAll().OrderByDescending(x => x.FECHA_CREACION).ToList();
            return Ok(Mapper.Map<IEnumerable<ConfiguracionSistema>, IEnumerable<ConfiguracionSistemaDto>>(list));
        }

        // GET /api/ConfiguracionSistema/categoria/{categoria}
        [AllowAnonymous]
        [HttpGet("categoria/{categoria}")]
        public IActionResult GetByCategoria(string categoria)
        {
            var list = ConfiguracionSistemaService.GetAll()
                .Where(c => c.Categoria == categoria)
                .ToDictionary(c => c.Clave, c => c.Valor);

            return Ok(list);
        }

        [HttpPost]
        public IActionResult Insert([FromBody] ConfiguracionSistemaDto dto)
        {
            var entity = Mapper.Map<ConfiguracionSistemaDto, ConfiguracionSistema>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<ConfiguracionSistema, ConfiguracionSistemaDto>(ConfiguracionSistemaService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] ConfiguracionSistemaDto dto)
        {
            var entity = Mapper.Map<ConfiguracionSistemaDto, ConfiguracionSistema>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<ConfiguracionSistema, ConfiguracionSistemaDto>(ConfiguracionSistemaService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] ConfiguracionSistemaDto dto)
        {
            var entity = ConfiguracionSistemaService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<ConfiguracionSistema, ConfiguracionSistemaDto>(ConfiguracionSistemaService.UpdateTracked(entity)));
        }
    }
}
