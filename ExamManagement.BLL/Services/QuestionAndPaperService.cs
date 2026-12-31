using ExamManagement.BLL.Interfaces;
using ExamManagement.DAL.Interfaces;
using ExamManagement.Models.DTOs;
using ExamManagement.Models.Entities;
using ExamManagement.Models.Enums;

namespace ExamManagement.BLL.Services;

public class QuestionService : IQuestionService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public QuestionService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<List<QuestionDto>> SearchAsync(QuestionFilterDto filter, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Questions.SearchAsync(
            filter.SubjectId,
            filter.ChapterId,
            filter.QuestionType,
            filter.Difficulty,
            filter.Keyword,
            filter.OnlyActive,
            ct);

        return list.Select(MapToDto).ToList();
    }

    public async Task<QuestionDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.Questions.SearchAsync(null, null, null, null, null, false, ct);
        var entity = list.FirstOrDefault(q => q.Id == id);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<OperationResult<int>> SaveAsync(QuestionDto dto, CancellationToken ct = default)
    {
        if (dto.SubjectId <= 0)
        {
            return OperationResult<int>.Fail("Vui lòng chọn Môn học.");
        }
        if (string.IsNullOrWhiteSpace(dto.Content))
        {
            return OperationResult<int>.Fail("Nội dung câu hỏi không được để trống.");
        }
        if (dto.DefaultPoint <= 0 || dto.DefaultPoint > 10)
        {
            return OperationResult<int>.Fail("Điểm mặc định phải nằm trong khoảng (0, 10].");
        }

        if (dto.QuestionType == QuestionType.MultipleChoice)
        {
            if (string.IsNullOrWhiteSpace(dto.OptionA) || string.IsNullOrWhiteSpace(dto.OptionB) ||
                string.IsNullOrWhiteSpace(dto.OptionC) || string.IsNullOrWhiteSpace(dto.OptionD))
            {
                return OperationResult<int>.Fail("Câu hỏi trắc nghiệm phải nhập đủ 4 phương án A, B, C, D.");
            }

            var correct = (dto.CorrectOption ?? string.Empty).Trim().ToUpperInvariant();
            if (correct is not ("A" or "B" or "C" or "D"))
            {
                return OperationResult<int>.Fail("Đáp án đúng của câu trắc nghiệm phải là A, B, C hoặc D.");
            }
            dto.CorrectOption = correct;
        }
        else
        {
            dto.OptionA = dto.OptionB = dto.OptionC = dto.OptionD = dto.CorrectOption = null;
        }

        await using var uow = _uowFactory.Create();
        if (dto.Id == 0)
        {
            var entity = new Question
            {
                SubjectId = dto.SubjectId,
                ChapterId = dto.ChapterId > 0 ? dto.ChapterId : null,
                QuestionType = dto.QuestionType,
                Difficulty = dto.Difficulty,
                Content = dto.Content.Trim(),
                OptionA = dto.OptionA?.Trim(),
                OptionB = dto.OptionB?.Trim(),
                OptionC = dto.OptionC?.Trim(),
                OptionD = dto.OptionD?.Trim(),
                CorrectOption = dto.CorrectOption,
                EssayAnswerGuide = dto.EssayAnswerGuide?.Trim(),
                DefaultPoint = dto.DefaultPoint,
                CreatedByLecturerId = dto.CreatedByLecturerId > 0 ? dto.CreatedByLecturerId : null,
                CreatedAt = DateTime.Now,
                IsActive = dto.IsActive
            };
            await uow.Questions.AddAsync(entity, ct);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Thêm câu hỏi vào ngân hàng thành công.");
        }
        else
        {
            var entity = await uow.Questions.GetByIdAsync(dto.Id, ct);
            if (entity is null) return OperationResult<int>.Fail("Không tìm thấy câu hỏi.");

            entity.SubjectId = dto.SubjectId;
            entity.ChapterId = dto.ChapterId > 0 ? dto.ChapterId : null;
            entity.QuestionType = dto.QuestionType;
            entity.Difficulty = dto.Difficulty;
            entity.Content = dto.Content.Trim();
            entity.OptionA = dto.OptionA?.Trim();
            entity.OptionB = dto.OptionB?.Trim();
            entity.OptionC = dto.OptionC?.Trim();
            entity.OptionD = dto.OptionD?.Trim();
            entity.CorrectOption = dto.CorrectOption;
            entity.EssayAnswerGuide = dto.EssayAnswerGuide?.Trim();
            entity.DefaultPoint = dto.DefaultPoint;
            entity.IsActive = dto.IsActive;

            uow.Questions.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult<int>.Ok(entity.Id, "Cập nhật câu hỏi thành công.");
        }
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var entity = await uow.Questions.GetByIdAsync(id, ct);
        if (entity is null) return OperationResult.Fail("Không tìm thấy câu hỏi.");

        var usedInPapers = await uow.ExamPaperQuestions.AnyAsync(pq => pq.QuestionId == id, ct);
        if (usedInPapers)
        {
            // Soft-disable if already used in an existing exam paper
            entity.IsActive = false;
            uow.Questions.Update(entity);
            await uow.SaveChangesAsync(ct);
            return OperationResult.Ok("Câu hỏi đã nằm trong đề thi nên hệ thống chuyển sang trạng thái Ngưng sử dụng để bảo toàn dữ liệu đề thi.");
        }

        uow.Questions.Remove(entity);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa câu hỏi khỏi ngân hàng.");
    }

    internal static QuestionDto MapToDto(Question q) => new()
    {
        Id = q.Id,
        SubjectId = q.SubjectId,
        SubjectName = q.Subject?.SubjectName ?? string.Empty,
        ChapterId = q.ChapterId,
        ChapterDisplay = q.Chapter is null ? "Chung" : $"Chương {q.Chapter.ChapterNumber}: {q.Chapter.Title}",
        QuestionType = q.QuestionType,
        Difficulty = q.Difficulty,
        Content = q.Content,
        OptionA = q.OptionA,
        OptionB = q.OptionB,
        OptionC = q.OptionC,
        OptionD = q.OptionD,
        CorrectOption = q.CorrectOption,
        EssayAnswerGuide = q.EssayAnswerGuide,
        DefaultPoint = q.DefaultPoint,
        CreatedByLecturerId = q.CreatedByLecturerId,
        CreatedByName = q.CreatedByLecturer?.FullName ?? "Hệ thống",
        CreatedAt = q.CreatedAt,
        IsActive = q.IsActive
    };
}

public class ExamPaperService : IExamPaperService
{
    private readonly IUnitOfWorkFactory _uowFactory;

    public ExamPaperService(IUnitOfWorkFactory uowFactory)
    {
        _uowFactory = uowFactory;
    }

    public async Task<List<ExamPaperDto>> GetAllAsync(int? subjectId = null, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var list = await uow.ExamPapers.GetAllWithMetadataAsync(subjectId, ct);
        return list.Select(MapSummary).ToList();
    }

    public async Task<ExamPaperDetailDto?> GetDetailAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var paper = await uow.ExamPapers.GetFullPaperAsync(id, ct);
        if (paper is null) return null;

        return new ExamPaperDetailDto
        {
            Id = paper.Id,
            PaperCode = paper.PaperCode,
            Title = paper.Title,
            SubjectId = paper.SubjectId,
            SubjectCode = paper.Subject?.SubjectCode ?? string.Empty,
            SubjectName = paper.Subject?.SubjectName ?? string.Empty,
            DurationMinutes = paper.DurationMinutes,
            TotalScore = paper.TotalScore,
            AcademicYear = paper.AcademicYear,
            Semester = paper.Semester,
            ParentPaperId = paper.ParentPaperId,
            ParentPaperCode = paper.ParentPaper?.PaperCode,
            CreatedByLecturerId = paper.CreatedByLecturerId,
            CreatedByName = paper.CreatedByLecturer?.FullName ?? "Hệ thống",
            CreatedAt = paper.CreatedAt,
            Status = paper.Status,
            QuestionCount = paper.ExamPaperQuestions.Count,
            Questions = paper.ExamPaperQuestions
                .OrderBy(pq => pq.OrderIndex)
                .Select(pq => new ExamPaperQuestionItemDto
                {
                    QuestionId = pq.QuestionId,
                    OrderIndex = pq.OrderIndex,
                    Point = pq.Point,
                    QuestionType = pq.Question!.QuestionType,
                    Difficulty = pq.Question.Difficulty,
                    ChapterDisplay = pq.Question.Chapter is null ? "Chung" : $"Chương {pq.Question.Chapter.ChapterNumber}",
                    Content = pq.Question.Content,
                    OptionA = pq.Question.OptionA,
                    OptionB = pq.Question.OptionB,
                    OptionC = pq.Question.OptionC,
                    OptionD = pq.Question.OptionD,
                    CorrectOption = pq.Question.CorrectOption,
                    EssayAnswerGuide = pq.Question.EssayAnswerGuide,
                    ShuffledOptionOrder = pq.ShuffledOptionOrder
                }).ToList()
        };
    }

    public async Task<OperationResult<int>> SaveAsync(SaveExamPaperRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.PaperCode) || string.IsNullOrWhiteSpace(request.Title))
        {
            return OperationResult<int>.Fail("Mã đề thi và Tiêu đề không được để trống.");
        }
        if (request.SubjectId <= 0)
        {
            return OperationResult<int>.Fail("Vui lòng chọn Môn học.");
        }
        if (request.DurationMinutes <= 0 || request.DurationMinutes > 300)
        {
            return OperationResult<int>.Fail("Thời lượng thi phải từ 1 đến 300 phút.");
        }
        if (request.Questions.Count == 0)
        {
            return OperationResult<int>.Fail("Đề thi phải có ít nhất 1 câu hỏi.");
        }
        if (request.Questions.Select(q => q.QuestionId).Distinct().Count() != request.Questions.Count)
        {
            return OperationResult<int>.Fail("Danh sách câu hỏi trong đề bị trùng lặp.");
        }

        var code = request.PaperCode.Trim().ToUpperInvariant();
        var totalScore = Math.Round(request.Questions.Sum(q => q.Point), 2);

        await using var uow = _uowFactory.Create();
        if (await uow.ExamPapers.AnyAsync(p => p.PaperCode == code && p.Id != request.Id, ct))
        {
            return OperationResult<int>.Fail($"Mã đề thi '{code}' đã tồn tại.");
        }

        await uow.BeginTransactionAsync(ct);
        try
        {
            if (request.Id == 0)
            {
                var paper = new ExamPaper
                {
                    PaperCode = code,
                    Title = request.Title.Trim(),
                    SubjectId = request.SubjectId,
                    DurationMinutes = request.DurationMinutes,
                    TotalScore = totalScore,
                    AcademicYear = request.AcademicYear.Trim(),
                    Semester = request.Semester.Trim(),
                    CreatedByLecturerId = request.CreatedByLecturerId > 0 ? request.CreatedByLecturerId : null,
                    CreatedAt = DateTime.Now,
                    Status = request.Status
                };
                await uow.ExamPapers.AddAsync(paper, ct);
                await uow.SaveChangesAsync(ct);

                int order = 1;
                foreach (var item in request.Questions.OrderBy(q => q.OrderIndex))
                {
                    await uow.ExamPaperQuestions.AddAsync(new ExamPaperQuestion
                    {
                        ExamPaperId = paper.Id,
                        QuestionId = item.QuestionId,
                        OrderIndex = order++,
                        Point = item.Point,
                        ShuffledOptionOrder = string.IsNullOrWhiteSpace(item.ShuffledOptionOrder) ? "A,B,C,D" : item.ShuffledOptionOrder
                    }, ct);
                }

                await uow.SaveChangesAsync(ct);
                await uow.CommitTransactionAsync(ct);
                return OperationResult<int>.Ok(paper.Id, $"Tạo đề thi '{code}' thành công ({request.Questions.Count} câu, tổng {totalScore:0.##} điểm).");
            }
            else
            {
                var paper = await uow.ExamPapers.GetFullPaperAsync(request.Id, ct);
                if (paper is null)
                {
                    await uow.RollbackTransactionAsync(ct);
                    return OperationResult<int>.Fail("Không tìm thấy đề thi.");
                }

                paper.PaperCode = code;
                paper.Title = request.Title.Trim();
                paper.SubjectId = request.SubjectId;
                paper.DurationMinutes = request.DurationMinutes;
                paper.TotalScore = totalScore;
                paper.AcademicYear = request.AcademicYear.Trim();
                paper.Semester = request.Semester.Trim();
                paper.Status = request.Status;

                // Replace question mappings cleanly
                var existingMappings = paper.ExamPaperQuestions.ToList();
                uow.ExamPaperQuestions.RemoveRange(existingMappings);
                await uow.SaveChangesAsync(ct);

                int order = 1;
                foreach (var item in request.Questions.OrderBy(q => q.OrderIndex))
                {
                    await uow.ExamPaperQuestions.AddAsync(new ExamPaperQuestion
                    {
                        ExamPaperId = paper.Id,
                        QuestionId = item.QuestionId,
                        OrderIndex = order++,
                        Point = item.Point,
                        ShuffledOptionOrder = string.IsNullOrWhiteSpace(item.ShuffledOptionOrder) ? "A,B,C,D" : item.ShuffledOptionOrder
                    }, ct);
                }

                uow.ExamPapers.Update(paper);
                await uow.SaveChangesAsync(ct);
                await uow.CommitTransactionAsync(ct);
                return OperationResult<int>.Ok(paper.Id, $"Cập nhật đề thi '{code}' thành công.");
            }
        }
        catch
        {
            await uow.RollbackTransactionAsync(ct);
            throw;
        }
    }

    public async Task<OperationResult> UpdateStatusAsync(int paperId, ExamPaperStatus status, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var paper = await uow.ExamPapers.GetByIdAsync(paperId, ct);
        if (paper is null) return OperationResult.Fail("Không tìm thấy đề thi.");

        paper.Status = status;
        uow.ExamPapers.Update(paper);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok($"Đã cập nhật trạng thái đề thi sang '{status.ToVietnamese()}'.");
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken ct = default)
    {
        await using var uow = _uowFactory.Create();
        var paper = await uow.ExamPapers.GetByIdAsync(id, ct);
        if (paper is null) return OperationResult.Fail("Không tìm thấy đề thi.");

        if (await uow.ExamSessions.AnyAsync(s => s.ExamPaperId == id, ct))
        {
            return OperationResult.Fail("Không thể xóa đề thi đã được gán cho ca thi.");
        }
        if (await uow.ExamPapers.AnyAsync(p => p.ParentPaperId == id, ct))
        {
            return OperationResult.Fail("Không thể xóa đề gốc đang có các mã đề con được trộn từ nó. Hãy xóa mã đề con trước.");
        }

        uow.ExamPapers.Remove(paper);
        await uow.SaveChangesAsync(ct);
        return OperationResult.Ok("Đã xóa đề thi.");
    }

    public async Task<OperationResult<List<ExamPaperQuestionItemDto>>> AutoGenerateQuestionsAsync(
        AutoGeneratePaperRequest request,
        CancellationToken ct = default)
    {
        if (request.SubjectId <= 0)
        {
            return OperationResult<List<ExamPaperQuestionItemDto>>.Fail("Vui lòng chọn Môn học.");
        }
        int totalRequested = request.EasyCount + request.MediumCount + request.HardCount;
        if (totalRequested <= 0)
        {
            return OperationResult<List<ExamPaperQuestionItemDto>>.Fail("Tổng số câu hỏi cần sinh phải lớn hơn 0.");
        }

        await using var uow = _uowFactory.Create();
        var pool = await uow.Questions.SearchAsync(
            request.SubjectId,
            request.ChapterId,
            request.QuestionType,
            null,
            null,
            onlyActive: true,
            ct);

        var easyPool = pool.Where(q => q.Difficulty == DifficultyLevel.Easy).ToList();
        var mediumPool = pool.Where(q => q.Difficulty == DifficultyLevel.Medium).ToList();
        var hardPool = pool.Where(q => q.Difficulty == DifficultyLevel.Hard).ToList();

        var errors = new List<string>();
        if (request.EasyCount > easyPool.Count)
            errors.Add($"Không đủ câu Dễ (cần {request.EasyCount}, hiện có {easyPool.Count}).");
        if (request.MediumCount > mediumPool.Count)
            errors.Add($"Không đủ câu Trung bình (cần {request.MediumCount}, hiện có {mediumPool.Count}).");
        if (request.HardCount > hardPool.Count)
            errors.Add($"Không đủ câu Khó (cần {request.HardCount}, hiện có {hardPool.Count}).");

        if (errors.Count > 0)
        {
            return OperationResult<List<ExamPaperQuestionItemDto>>.Fail(string.Join("\n", errors), errors);
        }

        var rng = Random.Shared;
        var selected = new List<Question>();
        selected.AddRange(easyPool.OrderBy(_ => rng.Next()).Take(request.EasyCount));
        selected.AddRange(mediumPool.OrderBy(_ => rng.Next()).Take(request.MediumCount));
        selected.AddRange(hardPool.OrderBy(_ => rng.Next()).Take(request.HardCount));

        // Phân bổ điểm đều theo TargetTotalScore (nếu > 0) hoặc dùng DefaultPoint
        decimal basePoint = request.TargetTotalScore > 0
            ? Math.Round(request.TargetTotalScore / selected.Count, 2)
            : 0;

        var items = new List<ExamPaperQuestionItemDto>();
        decimal accumulated = 0;
        for (int i = 0; i < selected.Count; i++)
        {
            var q = selected[i];
            decimal pt;
            if (request.TargetTotalScore > 0)
            {
                pt = (i == selected.Count - 1)
                    ? Math.Round(request.TargetTotalScore - accumulated, 2)
                    : basePoint;
                if (pt <= 0) pt = basePoint;
                accumulated += pt;
            }
            else
            {
                pt = q.DefaultPoint;
            }

            items.Add(new ExamPaperQuestionItemDto
            {
                QuestionId = q.Id,
                OrderIndex = i + 1,
                Point = pt,
                QuestionType = q.QuestionType,
                Difficulty = q.Difficulty,
                ChapterDisplay = q.Chapter is null ? "Chung" : $"Chương {q.Chapter.ChapterNumber}",
                Content = q.Content,
                OptionA = q.OptionA,
                OptionB = q.OptionB,
                OptionC = q.OptionC,
                OptionD = q.OptionD,
                CorrectOption = q.CorrectOption,
                EssayAnswerGuide = q.EssayAnswerGuide,
                ShuffledOptionOrder = "A,B,C,D"
            });
        }

        return OperationResult<List<ExamPaperQuestionItemDto>>.Ok(items, $"Đã chọn ngẫu nhiên {items.Count} câu hỏi theo ma trận.");
    }

    public async Task<OperationResult<List<ExamPaperDto>>> ShuffleAndCreateVariantsAsync(
        ShufflePaperRequest request,
        CancellationToken ct = default)
    {
        if (request.VariantCount < 1 || request.VariantCount > 20)
        {
            return OperationResult<List<ExamPaperDto>>.Fail("Số mã đề cần trộn phải từ 1 đến 20.");
        }

        await using var uow = _uowFactory.Create();
        var source = await uow.ExamPapers.GetFullPaperAsync(request.SourcePaperId, ct);
        if (source is null)
        {
            return OperationResult<List<ExamPaperDto>>.Fail("Không tìm thấy đề thi gốc.");
        }
        if (source.ExamPaperQuestions.Count == 0)
        {
            return OperationResult<List<ExamPaperDto>>.Fail("Đề gốc chưa có câu hỏi nào để trộn.");
        }

        var existingCodes = (await uow.ExamPapers.GetAllAsync(ct))
            .Select(p => p.PaperCode)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var createdVariants = new List<ExamPaper>();
        var rng = Random.Shared;

        await uow.BeginTransactionAsync(ct);
        try
        {
            int suffix = 1;
            for (int v = 0; v < request.VariantCount; v++)
            {
                string newCode;
                do
                {
                    newCode = $"{source.PaperCode}-V{suffix:00}";
                    suffix++;
                } while (existingCodes.Contains(newCode));
                existingCodes.Add(newCode);

                var variant = new ExamPaper
                {
                    PaperCode = newCode,
                    Title = $"{source.Title} (Mã trộn {v + 1})",
                    SubjectId = source.SubjectId,
                    DurationMinutes = source.DurationMinutes,
                    TotalScore = source.TotalScore,
                    AcademicYear = source.AcademicYear,
                    Semester = source.Semester,
                    ParentPaperId = source.Id,
                    CreatedByLecturerId = request.CreatedByLecturerId > 0 ? request.CreatedByLecturerId : source.CreatedByLecturerId,
                    CreatedAt = DateTime.Now,
                    Status = ExamPaperStatus.Draft
                };

                await uow.ExamPapers.AddAsync(variant, ct);
                await uow.SaveChangesAsync(ct);

                // Giữ phần Trắc nghiệm trước, Tự luận sau nếu trộn câu hỏi để đề thi đẹp mắt
                var mcItems = source.ExamPaperQuestions
                    .Where(pq => pq.Question!.QuestionType == QuestionType.MultipleChoice)
                    .OrderBy(pq => pq.OrderIndex)
                    .ToList();
                var essayItems = source.ExamPaperQuestions
                    .Where(pq => pq.Question!.QuestionType == QuestionType.Essay)
                    .OrderBy(pq => pq.OrderIndex)
                    .ToList();

                if (request.ShuffleQuestions)
                {
                    mcItems = mcItems.OrderBy(_ => rng.Next()).ToList();
                    essayItems = essayItems.OrderBy(_ => rng.Next()).ToList();
                }

                var combined = mcItems.Concat(essayItems).ToList();
                int order = 1;
                foreach (var srcItem in combined)
                {
                    string optOrder = "A,B,C,D";
                    if (request.ShuffleOptions && srcItem.Question!.QuestionType == QuestionType.MultipleChoice)
                    {
                        var keys = new[] { "A", "B", "C", "D" }.OrderBy(_ => rng.Next()).ToArray();
                        optOrder = string.Join(",", keys);
                    }

                    await uow.ExamPaperQuestions.AddAsync(new ExamPaperQuestion
                    {
                        ExamPaperId = variant.Id,
                        QuestionId = srcItem.QuestionId,
                        OrderIndex = order++,
                        Point = srcItem.Point,
                        ShuffledOptionOrder = optOrder
                    }, ct);
                }

                await uow.SaveChangesAsync(ct);
                createdVariants.Add(variant);
            }

            await uow.CommitTransactionAsync(ct);
            var dtos = createdVariants.Select(v => new ExamPaperDto
            {
                Id = v.Id,
                PaperCode = v.PaperCode,
                Title = v.Title,
                SubjectId = v.SubjectId,
                SubjectName = source.Subject?.SubjectName ?? string.Empty,
                DurationMinutes = v.DurationMinutes,
                TotalScore = v.TotalScore,
                AcademicYear = v.AcademicYear,
                Semester = v.Semester,
                ParentPaperId = v.ParentPaperId,
                ParentPaperCode = source.PaperCode,
                CreatedAt = v.CreatedAt,
                Status = v.Status,
                QuestionCount = source.ExamPaperQuestions.Count
            }).ToList();

            return OperationResult<List<ExamPaperDto>>.Ok(dtos, $"Đã sinh thành công {dtos.Count} mã đề trộn mới.");
        }
        catch
        {
            await uow.RollbackTransactionAsync(ct);
            throw;
        }
    }

    private static ExamPaperDto MapSummary(ExamPaper p) => new()
    {
        Id = p.Id,
        PaperCode = p.PaperCode,
        Title = p.Title,
        SubjectId = p.SubjectId,
        SubjectCode = p.Subject?.SubjectCode ?? string.Empty,
        SubjectName = p.Subject?.SubjectName ?? string.Empty,
        DurationMinutes = p.DurationMinutes,
        TotalScore = p.TotalScore,
        AcademicYear = p.AcademicYear,
        Semester = p.Semester,
        ParentPaperId = p.ParentPaperId,
        ParentPaperCode = p.ParentPaper?.PaperCode,
        CreatedByLecturerId = p.CreatedByLecturerId,
        CreatedByName = p.CreatedByLecturer?.FullName ?? "Hệ thống",
        CreatedAt = p.CreatedAt,
        Status = p.Status,
        QuestionCount = p.ExamPaperQuestions.Count
    };
}
