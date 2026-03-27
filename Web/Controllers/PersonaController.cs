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
    public class PersonaController : ControllerBase
    {
        private readonly IService<Persona> PersonaService;
        private readonly IMapper Mapper;

        public PersonaController(IService<Persona> personaService, IMapper mapper)
        {
            this.PersonaService = personaService ?? throw new ArgumentNullException(nameof(personaService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var persona = PersonaService.Get(id);
            if (persona == null) return NotFound();
            return Ok(Mapper.Map<Persona, PersonaDto>(persona));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = PersonaService.GetAll().OrderByDescending(x => x.FECHA_CREACION).ToList();
            return Ok(Mapper.Map<IEnumerable<Persona>, IEnumerable<PersonaDto>>(list));
        }

        [HttpPost]
        public IActionResult Insert([FromBody] PersonaDto dto)
        {
            var entity = Mapper.Map<PersonaDto, Persona>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<Persona, PersonaDto>(PersonaService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] PersonaDto dto)
        {
            var entity = Mapper.Map<PersonaDto, Persona>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<Persona, PersonaDto>(PersonaService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] PersonaDto dto)
        {
            var entity = Mapper.Map<PersonaDto, Persona>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<Persona, PersonaDto>(PersonaService.UpdateAttach(entity)));
        }
    }
}
