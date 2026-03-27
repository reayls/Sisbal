using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Tareo.Dominio.Entidades.SCode.EntidadesReporte;
using Tareo.Aplicacion.SCode.IServicios;
using Core.Dominio;
using Tareo.Dominio.Entidades;
using OfficeOpenXml;
using OfficeOpenXml.DataValidation;
using Tareo.Aplicacion.Dto;
using OfficeOpenXml.Style;
using OfficeOpenXml.Drawing.Chart;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using System.Globalization;

namespace Tareo.Aplicacion.SCode.Servicios
{
    public class GenerateExcelService : ServiceAbstract<Item>, IGenerateExcelService
    {
        private readonly IRepository<Item> _repository_Item;

        public GenerateExcelService(IRepository<Item> Item_Repository) : base(Item_Repository)
        {
            this._repository_Item = Item_Repository;
        }

        public static ExcelWorksheet CreateSheet(ExcelPackage excel, string sheetName, int sheetId)
        {

            excel.Workbook.Properties.Author = "INNNOVACIS CONSULTING S.R.L.";
            excel.Workbook.Worksheets.Add(sheetName);
            ExcelWorksheet ws = excel.Workbook.Worksheets[sheetId];
            ws.Name = sheetName;
            ws.Cells.Style.Font.Size = 9;
            ws.Cells.Style.Font.Name = "Arial";
            return ws;
        }

        public void setBordeColorCell(ExcelWorksheet sheet, string color, int f1, int c1, int f2, int c2)
        {
            sheet.Cells[f1, c1, f2, c2].Style.Border.Top.Style = ExcelBorderStyle.Thin;
            sheet.Cells[f1, c1, f2, c2].Style.Border.Top.Color.SetColor(System.Drawing.ColorTranslator.FromHtml(color));
            sheet.Cells[f1, c1, f2, c2].Style.Border.Left.Style = ExcelBorderStyle.Thin;
            sheet.Cells[f1, c1, f2, c2].Style.Border.Left.Color.SetColor(System.Drawing.ColorTranslator.FromHtml(color));
            sheet.Cells[f1, c1, f2, c2].Style.Border.Right.Style = ExcelBorderStyle.Thin;
            sheet.Cells[f1, c1, f2, c2].Style.Border.Right.Color.SetColor(System.Drawing.ColorTranslator.FromHtml(color));
            sheet.Cells[f1, c1, f2, c2].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            sheet.Cells[f1, c1, f2, c2].Style.Border.Bottom.Color.SetColor(System.Drawing.ColorTranslator.FromHtml(color));
        }
        public byte[] GenerateExcelReporte(IEnumerable<Item> lista)
        {
            throw new NotImplementedException();
        }
     
    }
}
