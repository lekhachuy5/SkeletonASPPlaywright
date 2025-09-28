using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
namespace TestProject1.tests.common_test.Utils
{
    public sealed class ExcelTestData : IDisposable
    {
        private readonly XLWorkbook _wb;
        private readonly IXLWorksheet _ws;
        private readonly int _colIdx;   
        private readonly int _lastRow;

        public string Path { get; }
        public string Sheet { get; }
        public string Tc { get; }

        public ExcelTestData(string excelPath, string sheetName, string tc)
        {
            if (!File.Exists(excelPath))
                throw new FileNotFoundException($"Excel not found: {excelPath}");

            Path = excelPath;
            Sheet = sheetName;
            Tc = tc;

            _wb = new XLWorkbook(excelPath);
            _ws = _wb.Worksheet(sheetName);
            _lastRow = _ws.LastRowUsed().RowNumber();

            // Define row header
            var headerRow = _ws.Row(1);
            var lastCol = headerRow.LastCellUsed().Address.ColumnNumber;
            var wanted = NormalizeTcHeader(tc);
            for (int col = 2; col <= lastCol; col++)
            {
                var h = headerRow.Cell(col).GetString().Trim();
                if (NormalizeTcHeader(h) == wanted)
                {
                    _colIdx = col;
                    return;
                }
            }
            throw new InvalidOperationException($"TC '{tc}' not found in header.");
        }

        public string GetValue(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("key is empty");

            for (int row = 2; row <= _lastRow; row++)
            {
                var k = _ws.Cell(row, 1).GetString().Trim();
                if (string.Equals(k, key, StringComparison.OrdinalIgnoreCase))
                    return _ws.Cell(row, _colIdx).GetString().Trim();
            }
            throw new InvalidOperationException($"Key '{key}' not found in first column.");
        }

        public Dictionary<string, string> GetAllForTc()
        {
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            for (int row = 2; row <= _lastRow; row++)
            {
                var k = _ws.Cell(row, 1).GetString().Trim();
                if (string.IsNullOrEmpty(k)) continue;
                map[k] = _ws.Cell(row, _colIdx).GetString().Trim();
            }
            return map;
        }

        private static string NormalizeTcHeader(string s)
        {
            var digits = new string(s.Where(char.IsDigit).ToArray());
            return string.IsNullOrWhiteSpace(digits) ? s.Trim() : digits.TrimStart('0');
        }

        public void Dispose() => _wb.Dispose();
    }
}
