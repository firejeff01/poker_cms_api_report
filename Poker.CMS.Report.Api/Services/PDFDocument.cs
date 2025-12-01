using Microsoft.Extensions.Localization;
using Poker.CMS.Common.Attributes;
using Poker.CMS.Common.Enums;
using Poker.CMS.Report.Api.Models.Api.Response;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Poker.CMS.Report.Api.Services
{
    public class PDFDocument<T1, T2> : IDocument where T1 : IPDFModel<T2>
    {
        public static Image LogoImage { get; } = Image.FromFile("wwwroot/image/logo1.png");

        public T1 Model { get; set; }

        private string documentName;
        private IStringLocalizer _localizer;

        public PDFDocument(T1 model, string documentName, IStringLocalizer localizer)
        {
            QuestPDF.Settings.License = LicenseType.Community;
            Model = model;
            this.documentName = documentName;
            _localizer = localizer;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            var chineseFontStyle = TextStyle.Default
             .FontFamily("Noto Sans CJK SC") // Specify the font family
             .FontSize(12);

            container
                .Page(page =>
                {
                    page.Margin(50);

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.CurrentPageNumber();
                        text.Span(" / ");
                        text.TotalPages();
                    });

                    page.DefaultTextStyle(chineseFontStyle);
                });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingVertical(10).Column(column =>
            {
                column.Spacing(10);

                column.Item().Element(ComposeTable);
            });
        }

        private void ComposeComments(IContainer container)
        {
            container.ShowEntire().Background(Colors.Grey.Lighten3).Padding(10).Column(column =>
            {
                column.Spacing(5);
            });
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column
                        .Item().Text($"{documentName} #{Model.Id}")
                        .FontSize(16).SemiBold().FontColor(Colors.Grey.Lighten1);

                    column.Item().Text(text =>
                    {
                        text.Span("Download Time: ").SemiBold();
                        text.Span($"{Model.DownloadDate:yyyy-MM:dd HH:mm:ss}");
                    });
                });

                row.ConstantItem(175).Image(LogoImage);
            });
        }

        private void ComposeTable(IContainer container)
        {
            var headerStyle = TextStyle.Default.SemiBold();

            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn();
                    columns.RelativeColumn();
                });

                Type type = Model.Content.GetType();
                var columns = type.GetProperties()
                                                   .SelectMany(prop => prop.GetCustomAttributes(typeof(PDFColumn), false)
                                                                           .Cast<PDFColumn>()
                                                                           .Select(attr => new { Property = prop, Column = attr }))
                                                   .OrderBy(x => x.Column.Sort)
                                                   .ToList();

                foreach (var attr in columns)
                {
                    if (attr.Column.IsHideForEmpty)
                    {
                        var value = attr.Property.GetValue(Model.Content);
                        if (value == null)
                        {
                            continue;
                        }
                    }

                    table.Cell().Element(CellStyle).AlignLeft().Text(_localizer[attr.Column.Name]);

                    if (attr.Column.Type == PDFColumType.Text)
                    {
                        var value = attr.Property.GetValue(Model.Content);
                        table.Cell().Element(CellStyle).AlignLeft().Text(value?.ToString() ?? string.Empty);
                    }
                    else
                    {
                        table.Cell().Element(CellStyle).Row(row =>
                        {
                            if (attr.Property.GetValue(Model.Content) is List<string> imageList)
                            {
                                foreach (var img in imageList)
                                {
                                    row.ConstantItem(20).Height(20).Image(img).FitArea();
                                }
                            }
                        });
                    }

                    static IContainer CellStyle(IContainer container) => container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                }
            });
        }
    }
}