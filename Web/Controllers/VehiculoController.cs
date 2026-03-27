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
    public class VehiculoController : ControllerBase
    {
        private readonly IService<Vehiculo> VehiculoService;
        private readonly IMapper Mapper;

        public VehiculoController(IService<Vehiculo> VehiculoService, IMapper mapper)
        {
            this.VehiculoService = VehiculoService ?? throw new ArgumentNullException(nameof(VehiculoService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var entity = VehiculoService.Get(id);
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<Vehiculo, VehiculoDto>(entity));
        }

        [AllowAnonymous]
        [HttpGet("placa/{placa}")]
        public IActionResult GetByPlaca(string placa)
        {
            var entity = VehiculoService.Find(x => x.Placa == placa.ToUpper());
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<Vehiculo, VehiculoDto>(entity));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = VehiculoService.GetAll().OrderByDescending(x => x.FECHA_CREACION).ToList();
            return Ok(Mapper.Map<IEnumerable<Vehiculo>, IEnumerable<VehiculoDto>>(list));
        }

        [HttpPost]
        public IActionResult Insert([FromBody] VehiculoDto dto)
        {
            var entity = Mapper.Map<VehiculoDto, Vehiculo>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<Vehiculo, VehiculoDto>(VehiculoService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] VehiculoDto dto)
        {
            var entity = Mapper.Map<VehiculoDto, Vehiculo>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<Vehiculo, VehiculoDto>(VehiculoService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] VehiculoDto dto)
        {
            var entity = VehiculoService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<Vehiculo, VehiculoDto>(VehiculoService.UpdateTracked(entity)));
        }
    }
}
