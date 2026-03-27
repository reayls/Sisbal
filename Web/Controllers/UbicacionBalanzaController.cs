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
    public class UbicacionBalanzaController : ControllerBase
    {
        private readonly IService<UbicacionBalanza> UbicacionBalanzaService;
        private readonly IService<UbicacionMaterial> UbicacionMaterialService;
        private readonly IService<PantallaModo> PantallaModoService;
        private readonly IMapper Mapper;

        public UbicacionBalanzaController(
            IService<UbicacionBalanza> UbicacionBalanzaService,
            IService<UbicacionMaterial> ubicacionMaterialService,
            IService<PantallaModo> pantallaModoService,
            IMapper mapper)
        {
            this.UbicacionBalanzaService = UbicacionBalanzaService ?? throw new ArgumentNullException(nameof(UbicacionBalanzaService));
            this.UbicacionMaterialService = ubicacionMaterialService ?? throw new ArgumentNullException(nameof(ubicacionMaterialService));
            this.PantallaModoService = pantallaModoService ?? throw new ArgumentNullException(nameof(pantallaModoService));
            this.Mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        [HttpGet("{id:Guid}")]
        public IActionResult Get(Guid id)
        {
            var entity = UbicacionBalanzaService.Get(id);
            if (entity == null) return NotFound();
            return Ok(Mapper.Map<UbicacionBalanza, UbicacionBalanzaDto>(entity));
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var list = UbicacionBalanzaService.GetAll().OrderByDescending(x => x.FECHA_CREACION).ToList();
            return Ok(Mapper.Map<IEnumerable<UbicacionBalanza>, IEnumerable<UbicacionBalanzaDto>>(list));
        }

        /// <summary>
        /// Endpoint compuesto: Retorna la configuracion completa de una estacion
        /// en el mismo formato que los archivos garita.json estaticos.
        /// </summary>
        [AllowAnonymous]
        [HttpGet("{codigo}/config")]
        public IActionResult GetConfig(string codigo)
        {
            var estacion = UbicacionBalanzaService.GetAll().FirstOrDefault(x => x.Codigo == codigo);
            if (estacion == null) return NotFound(new { message = $"Estacion '{codigo}' no encontrada" });

            // Usar proyecciones (IQueryable) para minimizar carga en BD y memoria
            var query = UbicacionMaterialService.Query()
                .Where(um => um.UbicacionBalanzaId == estacion.Id)
                .Select(um => new
                {
                    um.Visible,
                    um.Orden,
                    um.ColorAcento,
                    um.Descripcion,
                    Material = new
                    {
                        um.Material.Id,
                        um.Material.Codigo,
                        um.Material.Nombre,
                        um.Material.Descripcion,
                        um.Material.Icono,
                        Configuraciones = um.Material.Configuraciones.Select(c => new 
                        { 
                            c.Id, 
                            c.Clave, 
                            c.Valor, 
                            c.Tipo, 
                            c.Descripcion, 
                            c.MensajeAlerta 
                        }).ToList()
                    },
                    Modos = PantallaModoService.Query()
                        .Where(pm => pm.UbicacionMaterialId == um.Id)
                        .OrderBy(pm => pm.Orden)
                        .Select(m => new
                        {
                            configkey = $"{um.Material.Codigo}-{m.Modo}-{m.NumeroPesaje}",
                            label = m.Label,
                            sublabel = m.Sublabel,
                            icon = m.Icono,
                            color = m.Color,
                            screenConfig = new
                            {
                                estacionId = estacion.Id,
                                materialId = um.Material.Id,
                                material = um.Material.Codigo,
                                materialLabel = um.Material.Nombre,
                                mode = m.Modo,
                                pesaje = m.NumeroPesaje,
                                weighing = new
                                {
                                    type = m.TipoPesaje ?? "none",
                                    requiresPlate = m.RequierePlaca,
                                    requiresDNI = m.RequiereDNI,
                                    showLED = m.MostrarLED,
                                    pesaje1Label = m.Pesaje1Label,
                                    pesaje2Label = m.Pesaje2Label
                                },
                                reception = new
                                {
                                    method = m.MetodoRecepcion ?? "none",
                                    showNote = m.MostrarNota,
                                    nota = m.Nota
                                },
                                ui = new
                                {
                                    accentColor = um.ColorAcento ?? "blue",
                                    accentShade = "700",
                                    pageTitle = m.PaginaTitulo ?? um.Material.Nombre,
                                    pageSubtitle = m.PaginaSubtitulo ?? ""
                                }
                                // configMaterial is populated from um.Material.Configuraciones at the material level
                            }
                        }).ToList()
                })
                .OrderBy(um => um.Orden)
                .ToList();

            // Construir el JSON en el formato esperado por el frontend
            var materials = new Dictionary<string, object>();

            foreach (var um in query)
            {
                if (um.Material == null) continue;

                // Copiamos la configuracion del material dentro de cada mode.screenConfig para mantener retrocompatibilidad
                var modesArray = um.Modos.Select(m => {
                    // Usamos un diccionario anonimo para poder inyectar la config Material
                    var sConf = m.screenConfig;
                    return new {
                        m.configkey,
                        m.label,
                        m.sublabel,
                        m.icon,
                        m.color,
                        screenConfig = new {
                            sConf.estacionId,
                            sConf.materialId,
                            sConf.material,
                            sConf.materialLabel,
                            sConf.mode,
                            sConf.pesaje,
                            sConf.weighing,
                            sConf.reception,
                            sConf.ui,
                            configMaterial = um.Material.Configuraciones
                        }
                    };
                }).ToList();

                materials[um.Material.Codigo] = new
                {
                    visible = um.Visible,
                    label = um.Material.Nombre,
                    description = um.Descripcion ?? um.Material.Descripcion,
                    icon = um.Material.Icono,
                    accentColor = um.ColorAcento ?? "blue",
                    modes = modesArray
                };
            }

            var result = new
            {
                stationId = estacion.Id,
                stationCode = estacion.Codigo,
                stationName = estacion.Nombre,
                materials = materials
            };

            return Ok(result);
        }

        [HttpPost]
        public IActionResult Insert([FromBody] UbicacionBalanzaDto dto)
        {
            var entity = Mapper.Map<UbicacionBalanzaDto, UbicacionBalanza>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsNew(identityName);

            return Ok(Mapper.Map<UbicacionBalanza, UbicacionBalanzaDto>(UbicacionBalanzaService.Insert(entity)));
        }

        [HttpPut]
        public IActionResult Update([FromBody] UbicacionBalanzaDto dto)
        {
            var entity = Mapper.Map<UbicacionBalanzaDto, UbicacionBalanza>(dto);
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsUpdate(identityName);

            return Ok(Mapper.Map<UbicacionBalanza, UbicacionBalanzaDto>(UbicacionBalanzaService.UpdateAttach(entity)));
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] UbicacionBalanzaDto dto)
        {
            var entity = UbicacionBalanzaService.Get(new Guid(dto.Id));
            var identityName = User?.Identity?.Name ?? "system";
            entity.AsDelete(identityName);

            return Ok(Mapper.Map<UbicacionBalanza, UbicacionBalanzaDto>(UbicacionBalanzaService.UpdateTracked(entity)));
        }
    }
}
