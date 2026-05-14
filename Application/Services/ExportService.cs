using ClosedXML.Excel;
using Microsoft.Win32;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using Application.Models;

namespace Application.Services
{
    public class ExportService
    {
        public void ExportToTxt(List<Animal> animals, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Список животных");
            sb.AppendLine("========================================");
            sb.AppendLine($"{"Кличка",-15} {"Вид",-12} {"Возраст",-8} {"Статус",-15}");
            sb.AppendLine("========================================");

            foreach (var animal in animals)
            {
                sb.AppendLine($"{animal.name,-15} {animal.species,-12} {animal.age,-8} {animal.status,-15}");
            }

            sb.AppendLine("========================================");
            sb.AppendLine($"Всего животных: {animals.Count}");
            sb.AppendLine($"Дата выгрузки: {DateTime.Now:dd.MM.yyyy HH:mm}");

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }

        public void ExportToExcel(List<Animal> animals, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Животные");

            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Кличка";
            worksheet.Cell(1, 3).Value = "Вид";
            worksheet.Cell(1, 4).Value = "Возраст";
            worksheet.Cell(1, 5).Value = "Статус";

            var headerRow = worksheet.Row(1);
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

            for (int i = 0; i < animals.Count; i++)
            {
                worksheet.Cell(i + 2, 1).Value = animals[i].id;
                worksheet.Cell(i + 2, 2).Value = animals[i].name;
                worksheet.Cell(i + 2, 3).Value = animals[i].species;
                worksheet.Cell(i + 2, 4).Value = animals[i].age;
                worksheet.Cell(i + 2, 5).Value = animals[i].status;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }

        public void ExportToPdf(List<Animal> animals, string filePath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);
                    page.Header().Text("Список животных").FontSize(20).Bold().AlignCenter();

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(1);
                            columns.RelativeColumn(3);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("ID").Bold();
                            header.Cell().Text("Кличка").Bold();
                            header.Cell().Text("Вид").Bold();
                            header.Cell().Text("Возраст").Bold();
                            header.Cell().Text("Статус").Bold();
                        });

                        foreach (var animal in animals)
                        {
                            table.Cell().Text(animal.id.ToString());
                            table.Cell().Text(animal.name);
                            table.Cell().Text(animal.species);
                            table.Cell().Text(animal.age.ToString());
                            table.Cell().Text(animal.status);
                        }
                    });

                    page.Footer().Text(text =>
                    {
                        text.Span("Дата выгрузки: ").FontSize(10);
                        text.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm")).FontSize(10);
                        text.Span($" | Всего животных: {animals.Count}").FontSize(10);
                    });
                });
            }).GeneratePdf(filePath);
        }
    }
}