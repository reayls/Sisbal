using AutoMapper;
using Core.Dominio;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Tareo.Aplicacion.Dto;
using Tareo.Dominio.Entidades;
using Web.Extensions;

namespace Web.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MaterialController : ControllerBase
    {
        private readonly IService<Material> MaterialService;
        private readonly IMapper Mapper;

        public MaterialController(IService<Material> MaterialService, IMapper mapper)
        {
            this.MaterialService = MaterialService ?? throw new ArgumentNullException(nameof(MaterialService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var entity = MaterialService.Get(id);
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<Material, MaterialDto>(entity));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = MaterialService.GetAll().OrderByDescending(x => x.FECHA_CREACION).ToList();
            return Ok(Mapper.Map<IEnumerable<Material>, IEnumerable<MaterialDto>>(list));
        }

        [HttpPost]
        public IActionResult Insert([FromBody] MaterialDto dto)
        {
            var entity = Mapper.Map<MaterialDto, Material>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<Material, MaterialDto>(MaterialService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] MaterialDto dto)
        {
            var entity = Mapper.Map<MaterialDto, Material>(dto);
            var idu = User.GetUserId();
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<Material, MaterialDto>(MaterialService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] MaterialDto dto)
        {
            var entity = MaterialService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<Material, MaterialDto>(MaterialService.UpdateTracked(entity)));
        }
    }
}
