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
    public class ConductorController : ControllerBase
    {
        private readonly IService<Conductor> ConductorService;
        private readonly IMapper Mapper;

        public ConductorController(IService<Conductor> ConductorService, IMapper mapper)
        {
            this.ConductorService = ConductorService ?? throw new ArgumentNullException(nameof(ConductorService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var entity = ConductorService.Get(id);
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<Conductor, ConductorDto>(entity));
        }

        [AllowAnonymous]
        [HttpGet("dni/{dni}")]
        public IActionResult GetByDni(string dni)
        {
            var entity = ConductorService.Find(x => x.DNI == dni);
            if (entity == null) return NotFound("DNI no Encontrado");
            return Ok(Mapper.Map<Conductor, ConductorDto>(entity));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = ConductorService.GetAll().OrderByDescending(x => x.FECHA_CREACION).ToList();
            return Ok(Mapper.Map<IEnumerable<Conductor>, IEnumerable<ConductorDto>>(list));
        }

        [HttpPost]
        public IActionResult Insert([FromBody] ConductorDto dto)
        {
            var entity = Mapper.Map<ConductorDto, Conductor>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<Conductor, ConductorDto>(ConductorService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] ConductorDto dto)
        {
            var entity = Mapper.Map<ConductorDto, Conductor>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<Conductor, ConductorDto>(ConductorService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] ConductorDto dto)
        {
            var entity = ConductorService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<Conductor, ConductorDto>(ConductorService.UpdateTracked(entity)));
        }
    }
}
