// Services/GameDataService.cs
using ClosedXML.Excel;
using System.Text.Json;

namespace _02AAIExcelRazor.Services
{
    public class GameDataService
    {
        // NY: läs från godtycklig filväg (den uppladdade filen)
        public string GetJsonData(string filePath)
        {
            using var workbook = new XLWorkbook(filePath);
            var ws = workbook.Worksheet(1);

            var rows = ws.RowsUsed().Skip(1)
                .Select(r => new
                {
                    OrderId = r.Cell(1).GetValue<int>(),
                    OrderDate = r.Cell(2).GetDateTime(),
                    CustomerName = r.Cell(3).GetString(),
                    CustomerCity = r.Cell(4).GetString(),
                    CustomerCountry = r.Cell(5).GetString(),
                    GameTitle = r.Cell(6).GetString(),
                    GameGenre = r.Cell(7).GetString(),
                    GameCost = r.Cell(8).GetValue<decimal>(),
                    Quantity = r.Cell(9).GetValue<int>()
                }).ToList();

            return JsonSerializer.Serialize(rows);
        }
    }
}
