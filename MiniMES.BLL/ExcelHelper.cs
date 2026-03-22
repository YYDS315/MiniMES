using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;
using System.IO;

namespace MiniMES.BLL
{
    /// <summary>
    /// Excel导出工具类（基于NPOI）
    /// </summary>
    public static class ExcelHelper
    {
        /// <summary>
        /// 导出DataTable到Excel文件
        /// </summary>
        /// <param name="dt">要导出的数据表</param>
        /// <param name="filePath">保存的文件路径</param>
        /// <param name="sheetName">工作表名称，默认Sheet1</param>
        public static void Export(DataTable dt, string filePath, string sheetName = "Sheet1")
        {
            if (dt == null || dt.Rows.Count == 0)
                throw new ArgumentException("导出的数据不能为空");

            using var workbook = new XSSFWorkbook();
            var sheet = workbook.CreateSheet(sheetName);

            // 创建标题行样式：浅蓝色背景+加粗
            var headerStyle = workbook.CreateCellStyle();
            headerStyle.FillForegroundColor = IndexedColors.LightBlue.Index;
            headerStyle.FillPattern = FillPattern.SolidForeground;
            var headerFont = workbook.CreateFont();
            headerFont.IsBold = true;
            headerStyle.SetFont(headerFont);

            // 写入标题行
            var headerRow = sheet.CreateRow(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                var cell = headerRow.CreateCell(i);
                cell.SetCellValue(dt.Columns[i].ColumnName);
                cell.CellStyle = headerStyle;
            }

            // 写入数据行
            for (int rowIdx = 0; rowIdx < dt.Rows.Count; rowIdx++)
            {
                var dataRow = sheet.CreateRow(rowIdx + 1);
                for (int colIdx = 0; colIdx < dt.Columns.Count; colIdx++)
                {
                    var cell = dataRow.CreateCell(colIdx);
                    var value = dt.Rows[rowIdx][colIdx];
                    cell.SetCellValue(value?.ToString() ?? string.Empty);
                }
            }

            // 自适应列宽
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sheet.AutoSizeColumn(i);
                // 额外增加500宽度，避免内容被截断
                sheet.SetColumnWidth(i, sheet.GetColumnWidth(i) + 500);
            }

            // 保存到文件
            using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write);
            workbook.Write(fs);
        }
    }
}