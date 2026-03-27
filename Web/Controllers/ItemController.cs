namespace WebMain.Controllers
{
    using AutoMapper;
    using FluentValidation;
    using System;
    using System.Collections.Generic;
    using Core.Dominio;
    using Core.Dominio.Entidades;
    using System.Security.Claims;
    using Tareo.Aplicacion.Dto;
    using Tareo.Dominio.Entidades;
    using Tareo.Dominio.Entidades.SCode.EntidadesReporte;
    using Tareo.Persistencia.Mapeadores;
    using Core.Dominio.Util;
    using System.Linq;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Authorization;

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly IService<Item> ItemService;
        private readonly IService<ProyectoReporte> ProcedureService;
        private readonly IMapper Mapper;

        public ItemController(
            IService<Item> ItemService,
            IService<ProyectoReporte> ProcedureService,
            IMapper mapper)
        {
            this.ItemService = ItemService ?? throw new ArgumentNullException(nameof(ItemService));
            this.ProcedureService = ProcedureService ?? throw new ArgumentNullException(nameof(ProcedureService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            return Ok(Mapper.Map<Item, ItemDto>(ItemService.Get(id)));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = ItemService.GetAll().OrderByDescending(x => x.FECHA_CREACION).ToList();
            var rpta = Mapper.Map<IEnumerable<Item>, IEnumerable<ItemDto>>(list);
            return Ok(rpta);
        }

        [HttpPost("GetPaged")]
        public IActionResult GetPaged([FromBody] PagedItem pagedItem)
        {
            var lista = ItemService.GetPaged(pagedItem.filtros, pagedItem.orden, pagedItem.startIndex, pagedItem.length);
            return Ok(Mapper.Map<IEnumerable<Item>, IEnumerable<ItemDto>>(lista));
        }

        [HttpPost("CountAll")]
        public IActionResult CountAll([FromBody] IList<FilterInfo> filters)
        {
            return Ok(ItemService.CountAll(filters));
        }

        [HttpPost]
        public IActionResult Insert(ItemDto entityDto)
        {

            var entity = Mapper.Map<ItemDto, Item>(entityDto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<Item, ItemDto>(ItemService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] ItemDto entityDto)
        {

            var entity = Mapper.Map<ItemDto, Item>(entityDto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<Item, ItemDto>(ItemService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] ItemDto entityDto)
        {
            var entity = Mapper.Map<ItemDto, Item>(entityDto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);
            return Ok(Mapper.Map<Item, ItemDto>(ItemService.UpdateAttach(entity)));
        }

        [HttpPost("GetItemsByFilter")]
        public IActionResult GetItemsByFilter([FromBody] FilterInfo filtro)
        {
            var list = ItemService.GetAllByFilter(filtro);
            var rpta = Mapper.Map<IEnumerable<Item>, IEnumerable<ItemDto>>(list);
            return Ok(rpta);
        }

        [HttpPost("GetListaItemByFiltro")]
        public IActionResult GetListaItemByFiltro([FromBody] FilterListaEntidad filtro)
        {
            filtro.tabla = Global.TItem();
            filtro.consulta = "PAGED";
            var lista = ProcedureService.GetAllStoreProcedure<Item, FilterListaEntidad>(
                "str_GetListaEntidadByFiltro @tipo, @valor, @tabla, @consulta, @p_inicio, @p_intervalo", filtro);

            var rpta = Mapper.Map<IEnumerable<Item>, IEnumerable<ItemDto>>(lista);
            return Ok(rpta);
        }

        [HttpPost("GetTotalItemByFiltro")]
        public IActionResult GetTotalItemByFiltro([FromBody] FilterListaEntidad filtro)
        {
            filtro.tabla = Global.TItem();
            filtro.consulta = "TOTAL";
            var ltotal = ProcedureService.GetAllStoreProcedure<Total, FilterListaEntidad>(
                "str_GetListaEntidadByFiltro @tipo, @valor, @tabla, @consulta, @p_inicio, @p_intervalo", filtro);

            return Ok(ltotal.FirstOrDefault()?.total);
        }
    }
}