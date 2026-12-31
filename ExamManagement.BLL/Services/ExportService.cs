using ClosedXML.Excel;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ExamManagement.BLL.Interfaces;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ExamManagement.BLL.Services;

public class ExportService : IExportService
{
    private readonly IExamSchedulingService _schedulingService;
    private readonly IGradingService _gradingService;
    private readonly IStatisticsService _statisticsService;
    private readonly IExamPaperService _examPaperService;

    static ExportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.UseSystemFonts = true;
    }

    public ExportService(
        IExamSchedulingService schedulingService,
        IGradingService gradingService,
        IStatisticsService statisticsService,
        IExamPaperService examPaperService)
    {
        _schedulingService = schedulingService;
        _gradingService = gradingService;
        _statisticsService = statisticsService;
        _examPaperService = examPaperService;
    }

    public async Task<OperationResult> ExportRoomRosterToExcelAsync(int sessionId, string filePath, CancellationToken ct = default)
    {
        var session = await _schedulingService.GetSessionByIdAsync(sessionId, ct);
        if (session is null) return OperationResult.Fail("Không tìm thấy ca thi.");

        var regs = await _schedulingService.GetSessionRegistrationsAsync(sessionId, ct);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("DanhSachPhongThi");

        ws.Cell("A1").Value = "DANH SÁCH THÍ SINH PHÒNG THI";
        ws.Range("A1:H1").Merge().Style.Font.SetBold().Font.SetFontSize(15).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        ws.Cell("A2").Value = $"Kỳ thi: {session.PeriodName} | Ca thi: {session.SessionCode} | Môn: {session.SubjectCode} - {session.SubjectName}";
        ws.Range("A2:H2").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        ws.Cell("A3").Value = $"Ngày thi: {session.ExamDate:dd/MM/yyyy} | Giờ: {session.TimeRange} | Phòng: {session.RoomCode} ({session.RoomName})";
        ws.Range("A3:H3").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        ws.Cell("A4").Value = $"Giám thị 1: {session.Proctor1Name} | Giám thị 2: {session.Proctor2Name ?? "Chưa phân công"} | Tổng thí sinh: {regs.Count}";
        ws.Range("A4:H4").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        string[] headers = { "STT", "Số báo danh", "Mã sinh viên", "Họ và tên", "Lớp", "Ngày sinh", "Ký nộp bài", "Ghi chú" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(6, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.SetBold();
            cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#1E3A8A"));
            cell.Style.Font.SetFontColor(XLColor.White);
            cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        }

        int row = 7;
        for (int i = 0; i < regs.Count; i++)
        {
            var r = regs[i];
            ws.Cell(row, 1).Value = i + 1;
            ws.Cell(row, 2).Value = r.SeatNumber;
            ws.Cell(row, 3).Value = r.StudentCode;
            ws.Cell(row, 4).Value = r.StudentName;
            ws.Cell(row, 5).Value = r.ClassCode;
            ws.Cell(row, 6).Value = r.DateOfBirth.ToString("dd/MM/yyyy");
            ws.Cell(row, 7).Value = string.Empty;
            ws.Cell(row, 8).Value = r.Note ?? string.Empty;
            row++;
        }

        var tableRange = ws.Range(6, 1, Math.Max(6, row - 1), 8);
        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        ws.Cell(row + 2, 2).Value = "Giám thị 1 (Ký, ghi rõ họ tên)";
        ws.Cell(row + 2, 6).Value = "Giám thị 2 (Ký, ghi rõ họ tên)";
        ws.Cell(row + 2, 2).Style.Font.SetBold();
        ws.Cell(row + 2, 6).Style.Font.SetBold();

        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
        return OperationResult.Ok($"Đã xuất danh sách phòng thi ra Excel: {filePath}");
    }

    public async Task<OperationResult> ExportGradesToExcelAsync(int sessionId, string filePath, CancellationToken ct = default)
    {
        var session = await _schedulingService.GetSessionByIdAsync(sessionId, ct);
        if (session is null) return OperationResult.Fail("Không tìm thấy ca thi.");

        var grades = await _gradingService.GetGradeEntriesAsync(sessionId, ct);

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("BangDiemCaThi");

        ws.Cell("A1").Value = "BẢNG ĐIỂM KẾT QUẢ THI";
        ws.Range("A1:I1").Merge().Style.Font.SetBold().Font.SetFontSize(15).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        ws.Cell("A2").Value = $"Kỳ thi: {session.PeriodName} | Ca thi: {session.SessionCode} | Môn: {session.SubjectCode} - {session.SubjectName}";
        ws.Range("A2:I2").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        ws.Cell("A3").Value = $"Ngày thi: {session.ExamDate:dd/MM/yyyy} | Phòng: {session.RoomCode} | Trạng thái bảng điểm: {session.LockStatusDisplay}";
        ws.Range("A3:I3").Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

        string[] headers = { "STT", "SBD", "Mã SV", "Họ và tên", "Lớp", "Trạng thái thi", "Điểm số", "Kết quả", "Xếp loại" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(5, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.SetBold();
            cell.Style.Fill.SetBackgroundColor(XLColor.FromHtml("#0F766E"));
            cell.Style.Font.SetFontColor(XLColor.White);
            cell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        }

        int row = 6;
        for (int i = 0; i < grades.Count; i++)
        {
            var g = grades[i];
            ws.Cell(row, 1).Value = i + 1;
            ws.Cell(row, 2).Value = g.SeatNumber;
            ws.Cell(row, 3).Value = g.StudentCode;
            ws.Cell(row, 4).Value = g.StudentName;
            ws.Cell(row, 5).Value = g.ClassCode;
            ws.Cell(row, 6).Value = g.AttendanceStatusDisplay;
            if (g.Score.HasValue)
            {
                ws.Cell(row, 7).Value = g.Score.Value;
                ws.Cell(row, 7).Style.NumberFormat.Format = "0.00";
            }
            ws.Cell(row, 8).Value = g.PassFail;
            ws.Cell(row, 9).Value = g.Classification;
            row++;
        }

        var tableRange = ws.Range(5, 1, Math.Max(5, row - 1), 9);
        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

        var graded = grades.Where(g => g.Score.HasValue).ToList();
        int passed = grades.Count(g => g.PassFail == "Đậu");
        ws.Cell(row + 1, 1).Value = $"Tổng số thí sinh: {grades.Count} | Đã chấm: {graded.Count} | Đậu: {passed} | Điểm TB: {(graded.Count == 0 ? 0 : Math.Round(graded.Average(x => x.Score!.Value), 2)):0.00}";
        ws.Range(row + 1, 1, row + 1, 9).Merge().Style.Font.SetBold();

        ws.Columns().AdjustToContents();
        wb.SaveAs(filePath);
        return OperationResult.Ok($"Đã xuất bảng điểm ra Excel: {filePath}");
    }

    public async Task<OperationResult> ExportStatisticsToExcelAsync(ReportFilterDto filter, string filePath, CancellationToken ct = default)
    {
        var stats = await _statisticsService.GetDashboardSummaryAsync(filter, ct);

        using var wb = new XLWorkbook();

        // Sheet 1: Tổng quan & Phổ điểm
        var ws1 = wb.Worksheets.Add("TongQuan_PhoDiem");
        ws1.Cell("A1").Value = "BÁO CÁO THỐNG KÊ TỔNG HỢP THI CỬ";
        ws1.Range("A1:D1").Merge().Style.Font.SetBold().Font.SetFontSize(14);

        ws1.Cell("A3").Value = "Chỉ tiêu";
        ws1.Cell("B3").Value = "Giá trị";
        ws1.Range("A3:B3").Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromHtml("#1E3A8A")).Font.SetFontColor(XLColor.White);

        var kpis = new (string Label, object Val)[]
        {
            ("Tổng số sinh viên", stats.TotalStudents),
            ("Tổng số giảng viên", stats.TotalLecturers),
            ("Tổng số môn học", stats.TotalSubjects),
            ("Tổng số ca thi (theo bộ lọc)", stats.TotalExamSessions),
            ("Tổng lượt đã chấm điểm", stats.TotalGradedEntries),
            ("Số lượt Đậu", stats.TotalPassedEntries),
            ("Số lượt Rớt", stats.TotalFailedEntries),
            ("Vắng thi / Đình chỉ", stats.TotalAbsentOrSuspended),
            ("Tỷ lệ Đậu (%)", stats.OverallPassRatePercent),
            ("Điểm trung bình chung", stats.OverallAverageScore)
        };
        for (int i = 0; i < kpis.Length; i++)
        {
            ws1.Cell(4 + i, 1).Value = kpis[i].Label;
            ws1.Cell(4 + i, 2).Value = XLCellValue.FromObject(kpis[i].Val);
        }

        int startDist = 16;
        ws1.Cell(startDist, 1).Value = "PHỔ ĐIỂM";
        ws1.Cell(startDist, 1).Style.Font.SetBold();
        ws1.Cell(startDist + 1, 1).Value = "Khoảng điểm";
        ws1.Cell(startDist + 1, 2).Value = "Số lượng";
        ws1.Range(startDist + 1, 1, startDist + 1, 2).Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromHtml("#0F766E")).Font.SetFontColor(XLColor.White);
        for (int i = 0; i < stats.ScoreDistribution.Count; i++)
        {
            ws1.Cell(startDist + 2 + i, 1).Value = stats.ScoreDistribution[i].RangeLabel;
            ws1.Cell(startDist + 2 + i, 2).Value = stats.ScoreDistribution[i].Count;
        }
        ws1.Columns().AdjustToContents();

        // Sheet 2: Tỷ lệ đậu/rớt theo môn
        var ws2 = wb.Worksheets.Add("TheoMonHoc");
        string[] h2 = { "Mã môn", "Tên môn học", "Tổng SV", "Đã chấm", "Đậu", "Rớt", "Vắng/Đình chỉ", "Điểm TB", "Tỷ lệ Đậu (%)" };
        for (int i = 0; i < h2.Length; i++)
        {
            var c = ws2.Cell(1, i + 1);
            c.Value = h2[i];
            c.Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromHtml("#1E3A8A")).Font.SetFontColor(XLColor.White);
        }
        for (int i = 0; i < stats.SubjectPassRates.Count; i++)
        {
            var s = stats.SubjectPassRates[i];
            int r = i + 2;
            ws2.Cell(r, 1).Value = s.SubjectCode;
            ws2.Cell(r, 2).Value = s.SubjectName;
            ws2.Cell(r, 3).Value = s.TotalStudents;
            ws2.Cell(r, 4).Value = s.GradedCount;
            ws2.Cell(r, 5).Value = s.PassedCount;
            ws2.Cell(r, 6).Value = s.FailedCount;
            ws2.Cell(r, 7).Value = s.AbsentOrSuspendedCount;
            ws2.Cell(r, 8).Value = s.AverageScore;
            ws2.Cell(r, 9).Value = s.PassRatePercent;
        }
        ws2.Columns().AdjustToContents();

        // Sheet 3: Giám thị coi thi
        var ws3 = wb.Worksheets.Add("KhoiLuongGiamThi");
        string[] h3 = { "Mã GV", "Họ và tên", "Khoa / Bộ môn", "Số ca Giám thị 1", "Số ca Giám thị 2", "Tổng số ca coi thi" };
        for (int i = 0; i < h3.Length; i++)
        {
            var c = ws3.Cell(1, i + 1);
            c.Value = h3[i];
            c.Style.Font.SetBold().Fill.SetBackgroundColor(XLColor.FromHtml("#1E3A8A")).Font.SetFontColor(XLColor.White);
        }
        for (int i = 0; i < stats.ProctorWorkloads.Count; i++)
        {
            var p = stats.ProctorWorkloads[i];
            int r = i + 2;
            ws3.Cell(r, 1).Value = p.LecturerCode;
            ws3.Cell(r, 2).Value = p.FullName;
            ws3.Cell(r, 3).Value = p.Department;
            ws3.Cell(r, 4).Value = p.Proctor1Count;
            ws3.Cell(r, 5).Value = p.Proctor2Count;
            ws3.Cell(r, 6).Value = p.TotalSessions;
        }
        ws3.Columns().AdjustToContents();

        wb.SaveAs(filePath);
        return OperationResult.Ok($"Đã xuất báo cáo thống kê ra Excel: {filePath}");
    }

    public async Task<OperationResult> ExportExamPaperToDocxAsync(int paperId, string filePath, bool includeAnswerKey, CancellationToken ct = default)
    {
        var paper = await _examPaperService.GetDetailAsync(paperId, ct);
        if (paper is null) return OperationResult.Fail("Không tìm thấy đề thi.");

        using (var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document))
        {
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new DocumentFormat.OpenXml.Wordprocessing.Document();
            var body = mainPart.Document.AppendChild(new Body());

            body.AppendChild(CreateParagraph($"ĐỀ THI KẾT THÚC HỌC PHẦN - {paper.Semester.ToUpperInvariant()} ({paper.AcademicYear})", bold: true, fontSizeHalfPt: "28", center: true));
            body.AppendChild(CreateParagraph($"Môn thi: {paper.SubjectName} ({paper.SubjectCode})", bold: true, fontSizeHalfPt: "24", center: true));
            body.AppendChild(CreateParagraph($"Tiêu đề: {paper.Title}", bold: false, fontSizeHalfPt: "22", center: true));
            body.AppendChild(CreateParagraph($"Mã đề: {paper.PaperCode}   |   Thời gian làm bài: {paper.DurationMinutes} phút   |   Tổng điểm: {paper.TotalScore:0.##}", bold: true, fontSizeHalfPt: "22", center: true));
            body.AppendChild(CreateParagraph("Họ và tên thí sinh: ....................................................   Số báo danh: .......................", bold: false, fontSizeHalfPt: "22", center: false));
            body.AppendChild(CreateParagraph("----------------------------------------------------------------------------------------------------", bold: false, fontSizeHalfPt: "20", center: true));

            var answerSummary = new List<string>();
            int idx = 1;
            foreach (var q in paper.Questions.OrderBy(x => x.OrderIndex))
            {
                body.AppendChild(CreateParagraph($"Câu {idx} ({q.Point:0.##} điểm - {q.QuestionTypeDisplay} / {q.DifficultyDisplay}): {q.Content}", bold: true, fontSizeHalfPt: "22", center: false));

                if (q.QuestionType == QuestionType.MultipleChoice)
                {
                    var (opts, mappedCorrect) = q.GetRenderedOptions();
                    foreach (var (label, text) in opts)
                    {
                        body.AppendChild(CreateParagraph($"    {label}. {text}", bold: false, fontSizeHalfPt: "22", center: false));
                    }
                    answerSummary.Add($"Câu {idx}: {mappedCorrect}");
                }
                else
                {
                    body.AppendChild(CreateParagraph("    (Thí sinh trình bày bài làm tự luận vào giấy thi)", bold: false, fontSizeHalfPt: "20", center: false));
                    answerSummary.Add($"Câu {idx} (Tự luận): {q.EssayAnswerGuide ?? "Theo thang điểm chấm"}");
                }
                idx++;
            }

            body.AppendChild(CreateParagraph("--- HẾT ---", bold: true, fontSizeHalfPt: "22", center: true));

            if (includeAnswerKey)
            {
                body.AppendChild(new Paragraph(new Run(new Break { Type = BreakValues.Page })));
                body.AppendChild(CreateParagraph($"BẢNG ĐÁP ÁN & HƯỚNG DẪN CHẤM - MÃ ĐỀ {paper.PaperCode}", bold: true, fontSizeHalfPt: "26", center: true));
                foreach (var ans in answerSummary)
                {
                    body.AppendChild(CreateParagraph(ans, bold: false, fontSizeHalfPt: "22", center: false));
                }
            }

            mainPart.Document.Save();
        }

        return OperationResult.Ok($"Đã xuất đề thi ra Word (.docx): {filePath}");
    }

    public async Task<OperationResult> ExportExamPaperToPdfAsync(int paperId, string filePath, bool includeAnswerKey, CancellationToken ct = default)
    {
        var paper = await _examPaperService.GetDetailAsync(paperId, ct);
        if (paper is null) return OperationResult.Fail("Không tìm thấy đề thi.");

        var orderedQuestions = paper.Questions.OrderBy(x => x.OrderIndex).ToList();
        var answerSummary = new List<string>();

        QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.8f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(11));

                page.Header().Column(col =>
                {
                    col.Item().AlignCenter().Text($"ĐỀ THI KẾT THÚC HỌC PHẦN - {paper.Semester.ToUpperInvariant()} ({paper.AcademicYear})").Bold().FontSize(13);
                    col.Item().AlignCenter().Text($"Môn thi: {paper.SubjectName} ({paper.SubjectCode})").Bold().FontSize(12);
                    col.Item().AlignCenter().Text($"Mã đề: {paper.PaperCode}   |   Thời gian: {paper.DurationMinutes} phút   |   Tổng điểm: {paper.TotalScore:0.##}").SemiBold();
                    col.Item().PaddingTop(6).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                });

                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Spacing(6);
                    col.Item().Text("Họ và tên thí sinh: ................................................................   SBD: ...........................");

                    int idx = 1;
                    foreach (var q in orderedQuestions)
                    {
                        col.Item().PaddingTop(4).Text(text =>
                        {
                            text.Span($"Câu {idx} ({q.Point:0.##} điểm): ").Bold();
                            text.Span(q.Content);
                        });

                        if (q.QuestionType == QuestionType.MultipleChoice)
                        {
                            var (opts, mappedCorrect) = q.GetRenderedOptions();
                            foreach (var (label, optText) in opts)
                            {
                                col.Item().PaddingLeft(18).Text($"{label}. {optText}");
                            }
                            answerSummary.Add($"Câu {idx}: {mappedCorrect}");
                        }
                        else
                        {
                            col.Item().PaddingLeft(18).Text("(Câu hỏi tự luận - Thí sinh trình bày vào giấy thi)").Italic().FontColor(Colors.Grey.Darken1);
                            answerSummary.Add($"Câu {idx} (Tự luận): {q.EssayAnswerGuide ?? "Theo hướng dẫn chấm"}");
                        }
                        idx++;
                    }

                    col.Item().PaddingTop(14).AlignCenter().Text("--- HẾT ---").Bold();

                    if (includeAnswerKey)
                    {
                        col.Item().PageBreak();
                        col.Item().AlignCenter().Text($"BẢNG ĐÁP ÁN & HƯỚNG DẪN CHẤM - MÃ ĐỀ {paper.PaperCode}").Bold().FontSize(13);
                        col.Item().PaddingBottom(6).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                        foreach (var ans in answerSummary)
                        {
                            col.Item().Text(ans);
                        }
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span($"Mã đề {paper.PaperCode} - Trang ");
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf(filePath);

        return OperationResult.Ok($"Đã xuất đề thi ra PDF: {filePath}");
    }

    private static Paragraph CreateParagraph(string text, bool bold, string fontSizeHalfPt, bool center)
    {
        var pPr = new ParagraphProperties(
            new SpacingBetweenLines { After = "100", Line = "260", LineRule = LineSpacingRuleValues.Auto });
        if (center)
        {
            pPr.Append(new Justification { Val = JustificationValues.Center });
        }

        var rPr = new RunProperties(
            new RunFonts { Ascii = "Times New Roman", HighAnsi = "Times New Roman", ComplexScript = "Times New Roman" },
            new FontSize { Val = fontSizeHalfPt });
        if (bold)
        {
            rPr.Append(new Bold());
        }

        var run = new Run(rPr, new Text(text) { Space = SpaceProcessingModeValues.Preserve });
        return new Paragraph(pPr, run);
    }
}
