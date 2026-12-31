using ExamManagement.DAL.Context;
using ExamManagement.Models.Entities;
using ExamManagement.Models.Enums;
using ExamManagement.Models.Security;
using Microsoft.EntityFrameworkCore;

namespace ExamManagement.DAL.Seed;

public static class DbInitializer
{
    public static async Task InitializeAsync(ExamDbContext context, bool useEnsureCreatedFallback = false, CancellationToken ct = default)
    {
        if (useEnsureCreatedFallback)
        {
            await context.Database.EnsureCreatedAsync(ct);
        }
        else
        {
            await context.Database.MigrateAsync(ct);
        }

        if (await context.Users.AnyAsync(ct))
        {
            return;
        }

        // 1. Users (Admin, Giáo vụ, 5 Giảng viên, 15 Sinh viên)
        var adminUser = new User
        {
            Username = "admin",
            PasswordHash = PasswordHasher.Hash("Admin@123"),
            FullName = "Nguyễn Quản Trị",
            Email = "admin@exam.edu.vn",
            Phone = "0901000001",
            Role = UserRole.Admin,
            IsActive = true
        };

        var academicUser = new User
        {
            Username = "giaovu",
            PasswordHash = PasswordHasher.Hash("Giaovu@123"),
            FullName = "Trần Thị Minh Châu",
            Email = "giaovu@exam.edu.vn",
            Phone = "0901000002",
            Role = UserRole.AcademicAffairs,
            IsActive = true
        };

        var lecturerUsers = new List<User>
        {
            new() { Username = "gv001", PasswordHash = PasswordHasher.Hash("Gv@123456"), FullName = "TS. Lê Hoàng Nam", Email = "nam.lh@exam.edu.vn", Phone = "0902000001", Role = UserRole.Lecturer },
            new() { Username = "gv002", PasswordHash = PasswordHasher.Hash("Gv@123456"), FullName = "ThS. Phạm Thu Hà", Email = "ha.pt@exam.edu.vn", Phone = "0902000002", Role = UserRole.Lecturer },
            new() { Username = "gv003", PasswordHash = PasswordHasher.Hash("Gv@123456"), FullName = "ThS. Vũ Quốc Bảo", Email = "bao.vq@exam.edu.vn", Phone = "0902000003", Role = UserRole.Lecturer },
            new() { Username = "gv004", PasswordHash = PasswordHasher.Hash("Gv@123456"), FullName = "TS. Đặng Ngọc Lan", Email = "lan.dn@exam.edu.vn", Phone = "0902000004", Role = UserRole.Lecturer },
            new() { Username = "gv005", PasswordHash = PasswordHasher.Hash("Gv@123456"), FullName = "ThS. Bùi Văn Hùng", Email = "hung.bv@exam.edu.vn", Phone = "0902000005", Role = UserRole.Lecturer }
        };

        var studentNames = new (string Code, string Name, string Gender, DateTime Dob)[]
        {
            ("SV001", "Nguyễn Minh Khôi", "Nam", new DateTime(2005, 3, 12)),
            ("SV002", "Trần Bảo Ngọc", "Nữ", new DateTime(2005, 7, 24)),
            ("SV003", "Lê Tuấn Anh", "Nam", new DateTime(2005, 1, 18)),
            ("SV004", "Phạm Thảo Vy", "Nữ", new DateTime(2005, 11, 5)),
            ("SV005", "Hoàng Đức Mạnh", "Nam", new DateTime(2005, 5, 30)),
            ("SV006", "Võ Thị Kim Ngân", "Nữ", new DateTime(2005, 9, 14)),
            ("SV007", "Đỗ Gia Huy", "Nam", new DateTime(2005, 2, 22)),
            ("SV008", "Bùi Khánh Linh", "Nữ", new DateTime(2005, 8, 9)),
            ("SV009", "Ngô Quang Vinh", "Nam", new DateTime(2005, 4, 17)),
            ("SV010", "Dương Phương Anh", "Nữ", new DateTime(2005, 12, 2)),
            ("SV011", "Trịnh Thành Đạt", "Nam", new DateTime(2004, 6, 11)),
            ("SV012", "Lý Hồng Nhung", "Nữ", new DateTime(2004, 10, 27)),
            ("SV013", "Phan Quốc Trung", "Nam", new DateTime(2004, 3, 19)),
            ("SV014", "Mai Thanh Trúc", "Nữ", new DateTime(2004, 7, 8)),
            ("SV015", "Huỳnh Nhật Hào", "Nam", new DateTime(2004, 1, 29))
        };

        var studentUsers = studentNames.Select((s, i) => new User
        {
            Username = s.Code.ToLowerInvariant(),
            PasswordHash = PasswordHasher.Hash("Sv@123456"),
            FullName = s.Name,
            Email = $"{s.Code.ToLowerInvariant()}@student.exam.edu.vn",
            Phone = $"0913000{(i + 1):000}",
            Role = UserRole.Student
        }).ToList();

        context.Users.Add(adminUser);
        context.Users.Add(academicUser);
        context.Users.AddRange(lecturerUsers);
        context.Users.AddRange(studentUsers);
        await context.SaveChangesAsync(ct);

        // 2. Classes
        var classes = new List<StudentClass>
        {
            new() { ClassCode = "CNTT-K20A", ClassName = "Công nghệ thông tin K20A", Department = "Công nghệ thông tin", AcademicYear = "2024-2028" },
            new() { ClassCode = "CNTT-K20B", ClassName = "Công nghệ thông tin K20B", Department = "Công nghệ thông tin", AcademicYear = "2024-2028" },
            new() { ClassCode = "KTPM-K19A", ClassName = "Kỹ thuật phần mềm K19A", Department = "Công nghệ phần mềm", AcademicYear = "2023-2027" }
        };
        context.StudentClasses.AddRange(classes);
        await context.SaveChangesAsync(ct);

        // 3. Students
        var students = new List<Student>();
        for (int i = 0; i < studentNames.Length; i++)
        {
            var info = studentNames[i];
            int classIdx = i < 5 ? 0 : (i < 10 ? 1 : 2);
            students.Add(new Student
            {
                StudentCode = info.Code,
                FullName = info.Name,
                Gender = info.Gender,
                DateOfBirth = info.Dob,
                Email = studentUsers[i].Email,
                Phone = studentUsers[i].Phone,
                ClassId = classes[classIdx].Id,
                UserId = studentUsers[i].Id
            });
        }
        context.Students.AddRange(students);

        // 4. Lecturers
        var lecturerInfos = new (string Code, string Dept, string Degree)[]
        {
            ("GV001", "Công nghệ phần mềm", "Tiến sĩ"),
            ("GV002", "Hệ thống thông tin", "Thạc sĩ"),
            ("GV003", "Khoa học máy tính", "Thạc sĩ"),
            ("GV004", "Mạng máy tính", "Tiến sĩ"),
            ("GV005", "Công nghệ phần mềm", "Thạc sĩ")
        };

        var lecturers = lecturerInfos.Select((info, i) => new Lecturer
        {
            LecturerCode = info.Code,
            FullName = lecturerUsers[i].FullName,
            Department = info.Dept,
            Degree = info.Degree,
            Email = lecturerUsers[i].Email,
            Phone = lecturerUsers[i].Phone,
            UserId = lecturerUsers[i].Id
        }).ToList();
        context.Lecturers.AddRange(lecturers);

        // 5. Subjects & Chapters
        var subjects = new List<Subject>
        {
            new() { SubjectCode = "CS101", SubjectName = "Lập trình C# & WinForms", Credits = 3, PassScore = 5.0m, Description = "Xây dựng ứng dụng Desktop C# .NET và Windows Forms." },
            new() { SubjectCode = "DB201", SubjectName = "Cơ sở dữ liệu SQL Server", Credits = 3, PassScore = 5.0m, Description = "Thiết kế CSDL quan hệ, T-SQL, tối ưu truy vấn và giao dịch." },
            new() { SubjectCode = "SE301", SubjectName = "Phân tích thiết kế hướng đối tượng", Credits = 3, PassScore = 5.0m, Description = "UML, Design Patterns, kiến trúc 3 lớp và SOLID." },
            new() { SubjectCode = "NW202", SubjectName = "Mạng máy tính căn bản", Credits = 3, PassScore = 5.0m, Description = "Mô hình OSI, TCP/IP, định tuyến và bảo mật mạng." }
        };
        context.Subjects.AddRange(subjects);

        // 6. Exam Rooms
        var rooms = new List<ExamRoom>
        {
            new() { RoomCode = "P101", RoomName = "Phòng thi A101", Building = "Tòa nhà A", Capacity = 10, IsActive = true },
            new() { RoomCode = "P102", RoomName = "Phòng thi A102", Building = "Tòa nhà A", Capacity = 12, IsActive = true },
            new() { RoomCode = "P201", RoomName = "Phòng máy B201", Building = "Tòa nhà B", Capacity = 20, IsActive = true },
            new() { RoomCode = "P202", RoomName = "Phòng máy B202", Building = "Tòa nhà B", Capacity = 25, IsActive = true },
            new() { RoomCode = "P305", RoomName = "Hội trường C305", Building = "Tòa nhà C", Capacity = 40, IsActive = true }
        };
        context.ExamRooms.AddRange(rooms);
        await context.SaveChangesAsync(ct);

        // Chapters
        var chapters = new List<Chapter>
        {
            new() { SubjectId = subjects[0].Id, ChapterNumber = 1, Title = "Tổng quan .NET và cú pháp C#" },
            new() { SubjectId = subjects[0].Id, ChapterNumber = 2, Title = "Lập trình hướng đối tượng & LINQ" },
            new() { SubjectId = subjects[0].Id, ChapterNumber = 3, Title = "WinForms, EF Core & Mô hình 3 lớp" },
            new() { SubjectId = subjects[1].Id, ChapterNumber = 1, Title = "Mô hình ER và Chuẩn hóa dữ liệu" },
            new() { SubjectId = subjects[1].Id, ChapterNumber = 2, Title = "Truy vấn SQL, Index và Transaction" },
            new() { SubjectId = subjects[2].Id, ChapterNumber = 1, Title = "Biểu đồ UML và Nguyên lý SOLID" },
            new() { SubjectId = subjects[2].Id, ChapterNumber = 2, Title = "Repository, Unit of Work và Design Patterns" },
            new() { SubjectId = subjects[3].Id, ChapterNumber = 1, Title = "Mô hình OSI và Bộ giao thức TCP/IP" }
        };
        context.Chapters.AddRange(chapters);
        await context.SaveChangesAsync(ct);

        // 7. Question Bank (36 questions across 4 subjects, Easy/Medium/Hard, MC & Essay)
        var questions = new List<Question>
        {
            // CS101 - Multiple Choice (12) + Essay (3)
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[0].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Từ khóa nào trong C# dùng để khai báo hằng số tại thời điểm biên dịch?", OptionA = "readonly", OptionB = "const", OptionC = "static", OptionD = "sealed", CorrectOption = "B", DefaultPoint = 0.5m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[0].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Kiểu dữ liệu nào sau đây là kiểu tham chiếu (Reference Type) trong C#?", OptionA = "int", OptionB = "struct", OptionC = "string", OptionD = "bool", CorrectOption = "C", DefaultPoint = 0.5m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[0].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Trong .NET 10, phương thức khởi chạy đầu tiên của ứng dụng WinForms thường nằm trong lớp nào?", OptionA = "Startup", OptionB = "Program", OptionC = "AppContext", OptionD = "MainWindow", CorrectOption = "B", DefaultPoint = 0.5m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[0].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Toán tử ?? trong C# có ý nghĩa gì?", OptionA = "So sánh bằng tuyệt đối", OptionB = "Trả về giá trị bên phải nếu bên trái null", OptionC = "Ép kiểu an toàn", OptionD = "Kiểm tra kiểu dữ liệu", CorrectOption = "B", DefaultPoint = 0.5m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[1].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Phương thức LINQ nào trả về phần tử đầu tiên thỏa điều kiện hoặc giá trị mặc định nếu không tìm thấy?", OptionA = "First()", OptionB = "Single()", OptionC = "FirstOrDefault()", OptionD = "FindAll()", CorrectOption = "C", DefaultPoint = 0.75m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[1].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Trong C#, từ khóa nào cho phép lớp con ghi đè một phương thức của lớp cha?", OptionA = "virtual ở cha và override ở con", OptionB = "static ở cha và new ở con", OptionC = "sealed ở cha và override ở con", OptionD = "private ở cha và public ở con", CorrectOption = "A", DefaultPoint = 0.75m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[2].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Trong Entity Framework Core, phương thức AsNoTracking() dùng để làm gì?", OptionA = "Xóa dữ liệu không cần xác nhận", OptionB = "Tắt theo dõi thay đổi để tăng tốc truy vấn chỉ đọc", OptionC = "Bỏ qua khóa ngoại khi truy vấn", OptionD = "Tắt migration tự động", CorrectOption = "B", DefaultPoint = 0.75m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[2].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Trong WinForms, file *.Designer.cs chứa thành phần quan trọng nào?", OptionA = "Chuỗi kết nối CSDL", OptionB = "Phương thức InitializeComponent() mô tả giao diện", OptionC = "Danh sách gói NuGet", OptionD = "Mã nguồn Migration", CorrectOption = "B", DefaultPoint = 0.75m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[2].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Lợi ích cốt lõi của việc kết hợp Repository Pattern và Unit of Work với EF Core là gì?", OptionA = "Loại bỏ hoàn toàn SQL Server", OptionB = "Tách biệt truy cập dữ liệu và gom nhiều thay đổi vào một giao dịch nguyên tử", OptionC = "Tự động thiết kế giao diện WinForms", OptionD = "Thay thế hoàn toàn Dependency Injection", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[2].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Vì sao trong WinForms không nên dùng chung một DbContext sống suốt vòng đời ứng dụng?", OptionA = "Vì WinForms không hỗ trợ async/await", OptionB = "Vì dễ gây bộ nhớ cache Change Tracker cũ và lỗi truy vấn đồng thời trên cùng DbContext", OptionC = "Vì EF Core chỉ cho phép 1 câu SELECT mỗi DbContext", OptionD = "Vì SQL Server tự ngắt sau 5 giây", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[1].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Khi sử dụng async/await trong sự kiện Click của Button WinForms, hậu quả của việc gọi .Result trực tiếp trên UI Thread là gì?", OptionA = "Tăng gấp đôi hiệu năng", OptionB = "Nguy cơ Deadlock do SynchronizationContext của UI Thread bị chặn", OptionC = "Tự động chạy trên ThreadPool an toàn", OptionD = "Không có ảnh hưởng gì", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[2].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Để nạp dữ liệu bảng liên quan (Eager Loading) trong EF Core, ta dùng cặp phương thức nào?", OptionA = "Join / GroupJoin", OptionB = "Include / ThenInclude", OptionC = "Attach / Entry", OptionD = "Track / LoadAll", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[2].Id, QuestionType = QuestionType.Essay, Difficulty = DifficultyLevel.Medium, Content = "Trình bày vai trò của từng tầng (GUI, BLL, DAL) trong mô hình 3 lớp và giải thích lý do GUI không nên gọi trực tiếp DbContext.", EssayAnswerGuide = "Nêu rõ trách nhiệm GUI (hiển thị, bắt sự kiện), BLL (nghiệp vụ, kiểm tra hợp lệ, phân quyền), DAL (truy xuất CSDL qua EF Core/Repo/UoW); lợi ích tách rời phụ thuộc, dễ bảo trì và kiểm thử.", DefaultPoint = 2.0m, CreatedByLecturerId = lecturers[0].Id },
            new() { SubjectId = subjects[0].Id, ChapterId = chapters[1].Id, QuestionType = QuestionType.Essay, Difficulty = DifficultyLevel.Hard, Content = "Phân biệt sự khác nhau giữa IEnumerable<T> và IQueryable<T> khi truy vấn dữ liệu trong EF Core, cho ví dụ minh họa ảnh hưởng hiệu năng.", EssayAnswerGuide = "IQueryable dịch biểu thức sang SQL chạy phía SQL Server (Where/Take ở DB); IEnumerable lọc trên RAM client sau khi tải toàn bộ bảng.", DefaultPoint = 2.0m, CreatedByLecturerId = lecturers[0].Id },

            // DB201 - Multiple Choice (8) + Essay (2)
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[3].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Khóa chính (Primary Key) trong bảng SQL Server có đặc điểm gì?", OptionA = "Cho phép nhiều giá trị NULL", OptionB = "Duy nhất và không được NULL", OptionC = "Chỉ được tạo trên cột kiểu int", OptionD = "Một bảng có thể có nhiều Primary Key", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[1].Id },
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[3].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Dạng chuẩn 3NF (Third Normal Form) loại bỏ loại phụ thuộc hàm nào?", OptionA = "Phụ thuộc bắc cầu giữa các thuộc tính không khóa", OptionB = "Mọi khóa ngoại", OptionC = "Mọi chỉ mục Clustered", OptionD = "Các cột kiểu ngày tháng", CorrectOption = "A", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[1].Id },
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[4].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Mệnh đề nào dùng để lọc kết quả sau khi đã gom nhóm với GROUP BY?", OptionA = "WHERE", OptionB = "HAVING", OptionC = "ORDER BY", OptionD = "DISTINCT", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[1].Id },
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[4].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Trong 4 tính chất ACID của Transaction, chữ 'A' viết tắt của khái niệm nào?", OptionA = "Availability", OptionB = "Atomicity (Tính nguyên tử)", OptionC = "Authentication", OptionD = "Aggregation", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[1].Id },
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[4].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Loại JOIN nào trả về tất cả các dòng từ bảng bên trái và các dòng khớp từ bảng bên phải?", OptionA = "INNER JOIN", OptionB = "RIGHT JOIN", OptionC = "LEFT OUTER JOIN", OptionD = "CROSS JOIN", CorrectOption = "C", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[1].Id },
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[4].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Mỗi bảng trong SQL Server có tối đa bao nhiêu Clustered Index?", OptionA = "1", OptionB = "2", OptionC = "16", OptionD = "Không giới hạn", CorrectOption = "A", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[1].Id },
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[3].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Lỗi 'multiple cascade paths' trong SQL Server xảy ra khi nào?", OptionA = "Khi bảng thiếu cột Identity", OptionB = "Khi có từ hai đường dẫn ON DELETE CASCADE trở lên trỏ đến cùng một bảng con", OptionC = "Khi dùng nvarchar(max)", OptionD = "Khi truy vấn có quá 3 bảng JOIN", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[1].Id },
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[4].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Hàm tổng hợp nào đếm số dòng trong SQL?", OptionA = "SUM()", OptionB = "TOTAL()", OptionC = "COUNT()", OptionD = "AVG()", CorrectOption = "C", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[1].Id },
            new() { SubjectId = subjects[1].Id, ChapterId = chapters[4].Id, QuestionType = QuestionType.Essay, Difficulty = DifficultyLevel.Hard, Content = "Giải thích sự khác nhau giữa Clustered Index và Non-Clustered Index trong SQL Server; khi nào nên tạo Non-Clustered Index?", EssayAnswerGuide = "Clustered quyết định thứ tự lưu trữ vật lý của dữ liệu (tối đa 1/bảng); Non-Clustered lưu cấu trúc B-Tree riêng chứa khóa và con trỏ, phù hợp cho cột hay lọc WHERE/JOIN/ORDER BY.", DefaultPoint = 2.0m, CreatedByLecturerId = lecturers[1].Id },

            // SE301 - Multiple Choice (6) + Essay (2)
            new() { SubjectId = subjects[2].Id, ChapterId = chapters[5].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Trong nguyên lý SOLID, chữ 'S' là viết tắt của nguyên lý nào?", OptionA = "Single Responsibility Principle", OptionB = "Simple Structure Principle", OptionC = "Static Binding Principle", OptionD = "Shared State Principle", CorrectOption = "A", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[2].Id },
            new() { SubjectId = subjects[2].Id, ChapterId = chapters[5].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Biểu đồ UML nào mô tả sự tương tác giữa các đối tượng theo trình tự thời gian?", OptionA = "Use Case Diagram", OptionB = "Sequence Diagram", OptionC = "Deployment Diagram", OptionD = "Package Diagram", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[2].Id },
            new() { SubjectId = subjects[2].Id, ChapterId = chapters[6].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Mẫu thiết kế nào đảm bảo một lớp chỉ có duy nhất một thể hiện trong toàn ứng dụng?", OptionA = "Factory Method", OptionB = "Observer", OptionC = "Singleton", OptionD = "Decorator", CorrectOption = "C", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[2].Id },
            new() { SubjectId = subjects[2].Id, ChapterId = chapters[6].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Nguyên lý Dependency Inversion (D trong SOLID) khuyến nghị điều gì?", OptionA = "Tầng cao phụ thuộc trực tiếp tầng thấp", OptionB = "Cả tầng cao và tầng thấp nên phụ thuộc vào Abstraction (Interface)", OptionC = "Mọi phương thức đều phải là static", OptionD = "Không nên dùng Interface", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[2].Id },
            new() { SubjectId = subjects[2].Id, ChapterId = chapters[6].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Trong kiến trúc phần mềm, DTO (Data Transfer Object) có mục đích chính là gì?", OptionA = "Thay thế bảng trong SQL Server", OptionB = "Vận chuyển dữ liệu định hình riêng giữa các tầng mà không lộ trực tiếp Entity nội bộ", OptionC = "Mã hóa mật khẩu người dùng", OptionD = "Tạo Migration tự động", CorrectOption = "B", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[2].Id },
            new() { SubjectId = subjects[2].Id, ChapterId = chapters[5].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Quan hệ Composition (Hợp thành - hình thoi đặc) khác Aggregation (Tập hợp - hình thoi rỗng) ở điểm nào?", OptionA = "Composition gắn chặt vòng đời đối tượng thành phần với đối tượng chứa", OptionB = "Aggregation không thể có nhiều phần tử", OptionC = "Composition chỉ áp dụng cho Interface", OptionD = "Hai quan hệ hoàn toàn giống nhau", CorrectOption = "A", DefaultPoint = 1.0m, CreatedByLecturerId = lecturers[2].Id },
            new() { SubjectId = subjects[2].Id, ChapterId = chapters[6].Id, QuestionType = QuestionType.Essay, Difficulty = DifficultyLevel.Medium, Content = "Vẽ mô tả luồng xử lý của chức năng 'Xếp lịch ca thi kiểm tra trùng lịch' theo kiến trúc 3 lớp kết hợp Repository và Unit of Work.", EssayAnswerGuide = "GUI gửi SaveExamSessionRequest -> BLL ExamSessionService kiểm tra nghiệp vụ và gọi ExamSessionRepository.GetOverlappingSessionsAsync -> kiểm tra trùng Phòng/Giám thị -> lưu qua UnitOfWork.SaveChangesAsync.", DefaultPoint = 2.0m, CreatedByLecturerId = lecturers[2].Id },

            // NW202 - Multiple Choice (5) + Essay (1)
            new() { SubjectId = subjects[3].Id, ChapterId = chapters[7].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Mô hình OSI gồm bao nhiêu tầng?", OptionA = "4 tầng", OptionB = "5 tầng", OptionC = "7 tầng", OptionD = "6 tầng", CorrectOption = "C", DefaultPoint = 1.5m, CreatedByLecturerId = lecturers[3].Id },
            new() { SubjectId = subjects[3].Id, ChapterId = chapters[7].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Easy, Content = "Giao thức nào sau đây hoạt động hướng kết nối và đảm bảo độ tin cậy truyền dữ liệu?", OptionA = "UDP", OptionB = "TCP", OptionC = "ICMP", OptionD = "ARP", CorrectOption = "B", DefaultPoint = 1.5m, CreatedByLecturerId = lecturers[3].Id },
            new() { SubjectId = subjects[3].Id, ChapterId = chapters[7].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Cổng (Port) mặc định của giao thức HTTPS là gì?", OptionA = "80", OptionB = "21", OptionC = "443", OptionD = "1433", CorrectOption = "C", DefaultPoint = 1.5m, CreatedByLecturerId = lecturers[3].Id },
            new() { SubjectId = subjects[3].Id, ChapterId = chapters[7].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Medium, Content = "Thiết bị Router hoạt động chủ yếu ở tầng nào trong mô hình OSI?", OptionA = "Tầng vật lý (Layer 1)", OptionB = "Tầng liên kết dữ liệu (Layer 2)", OptionC = "Tầng mạng (Layer 3)", OptionD = "Tầng ứng dụng (Layer 7)", CorrectOption = "C", DefaultPoint = 1.5m, CreatedByLecturerId = lecturers[3].Id },
            new() { SubjectId = subjects[3].Id, ChapterId = chapters[7].Id, QuestionType = QuestionType.MultipleChoice, Difficulty = DifficultyLevel.Hard, Content = "Dịch vụ DNS sử dụng để thực hiện nhiệm vụ chính nào?", OptionA = "Cấp phát địa chỉ IP động", OptionB = "Phân giải tên miền sang địa chỉ IP", OptionC = "Mã hóa đường truyền VPN", OptionD = "Định tuyến gói tin giữa các AS", CorrectOption = "B", DefaultPoint = 2.0m, CreatedByLecturerId = lecturers[3].Id },
            new() { SubjectId = subjects[3].Id, ChapterId = chapters[7].Id, QuestionType = QuestionType.Essay, Difficulty = DifficultyLevel.Medium, Content = "So sánh giao thức TCP và UDP về cơ chế truyền tin, độ tin cậy, tốc độ và ví dụ ứng dụng thực tế.", EssayAnswerGuide = "TCP: bắt tay 3 bước, kiểm soát lỗi/luồng, tin cậy (HTTP, Email); UDP: phi kết nối, nhanh, ít overhead (Streaming, VoIP, DNS).", DefaultPoint = 2.0m, CreatedByLecturerId = lecturers[3].Id }
        };

        context.Questions.AddRange(questions);
        await context.SaveChangesAsync(ct);

        // 8. Exam Papers (Original + Shuffled Variant + DB201 Paper + SE301 Paper)
        var csQuestions = questions.Where(q => q.SubjectId == subjects[0].Id).ToList();
        var dbQuestions = questions.Where(q => q.SubjectId == subjects[1].Id).ToList();
        var seQuestions = questions.Where(q => q.SubjectId == subjects[2].Id).ToList();

        var paperCs101 = new ExamPaper
        {
            PaperCode = "CS101-101",
            Title = "Đề thi cuối kỳ Lập trình C# & WinForms - Mã đề 101",
            SubjectId = subjects[0].Id,
            DurationMinutes = 60,
            TotalScore = 10.0m,
            AcademicYear = "2026-2027",
            Semester = "Học kỳ 1",
            CreatedByLecturerId = lecturers[0].Id,
            Status = ExamPaperStatus.Approved
        };

        var paperDb101 = new ExamPaper
        {
            PaperCode = "DB201-101",
            Title = "Đề thi cuối kỳ Cơ sở dữ liệu SQL Server - Mã đề 101",
            SubjectId = subjects[1].Id,
            DurationMinutes = 60,
            TotalScore = 10.0m,
            AcademicYear = "2026-2027",
            Semester = "Học kỳ 1",
            CreatedByLecturerId = lecturers[1].Id,
            Status = ExamPaperStatus.Approved
        };

        var paperSe101 = new ExamPaper
        {
            PaperCode = "SE301-101",
            Title = "Đề thi cuối kỳ Phân tích thiết kế hướng đối tượng - Mã đề 101",
            SubjectId = subjects[2].Id,
            DurationMinutes = 75,
            TotalScore = 8.0m,
            AcademicYear = "2026-2027",
            Semester = "Học kỳ 1",
            CreatedByLecturerId = lecturers[2].Id,
            Status = ExamPaperStatus.Approved
        };

        context.ExamPapers.AddRange(paperCs101, paperDb101, paperSe101);
        await context.SaveChangesAsync(ct);

        // Child shuffled variant of CS101-101
        var paperCs102 = new ExamPaper
        {
            PaperCode = "CS101-102",
            Title = "Đề thi cuối kỳ Lập trình C# & WinForms - Mã đề 102 (Trộn)",
            SubjectId = subjects[0].Id,
            DurationMinutes = 60,
            TotalScore = 10.0m,
            AcademicYear = "2026-2027",
            Semester = "Học kỳ 1",
            ParentPaperId = paperCs101.Id,
            CreatedByLecturerId = lecturers[0].Id,
            Status = ExamPaperStatus.Approved
        };
        context.ExamPapers.Add(paperCs102);
        await context.SaveChangesAsync(ct);

        // Attach questions to CS101-101 (8 MC * 0.75 + 2 Essay * 2.0 = 10.0)
        var selectedCs = csQuestions.Take(8).Concat(csQuestions.Where(q => q.QuestionType == QuestionType.Essay).Take(2)).ToList();
        for (int i = 0; i < selectedCs.Count; i++)
        {
            var pt = selectedCs[i].QuestionType == QuestionType.Essay ? 2.0m : 0.75m;
            context.ExamPaperQuestions.Add(new ExamPaperQuestion
            {
                ExamPaperId = paperCs101.Id,
                QuestionId = selectedCs[i].Id,
                OrderIndex = i + 1,
                Point = pt,
                ShuffledOptionOrder = "A,B,C,D"
            });
        }

        // Attach shuffled order for CS101-102
        var shuffledCs = selectedCs.AsEnumerable().Reverse().ToList();
        string[] optionOrders = { "B,A,D,C", "C,D,A,B", "D,B,C,A", "A,C,B,D" };
        for (int i = 0; i < shuffledCs.Count; i++)
        {
            var pt = shuffledCs[i].QuestionType == QuestionType.Essay ? 2.0m : 0.75m;
            context.ExamPaperQuestions.Add(new ExamPaperQuestion
            {
                ExamPaperId = paperCs102.Id,
                QuestionId = shuffledCs[i].Id,
                OrderIndex = i + 1,
                Point = pt,
                ShuffledOptionOrder = shuffledCs[i].QuestionType == QuestionType.MultipleChoice ? optionOrders[i % optionOrders.Length] : "A,B,C,D"
            });
        }

        // Attach questions to DB201-101 (8 MC * 1.0 + 1 Essay * 2.0 = 10.0)
        for (int i = 0; i < dbQuestions.Count; i++)
        {
            context.ExamPaperQuestions.Add(new ExamPaperQuestion
            {
                ExamPaperId = paperDb101.Id,
                QuestionId = dbQuestions[i].Id,
                OrderIndex = i + 1,
                Point = dbQuestions[i].DefaultPoint,
                ShuffledOptionOrder = "A,B,C,D"
            });
        }

        // Attach questions to SE301-101
        for (int i = 0; i < seQuestions.Count; i++)
        {
            context.ExamPaperQuestions.Add(new ExamPaperQuestion
            {
                ExamPaperId = paperSe101.Id,
                QuestionId = seQuestions[i].Id,
                OrderIndex = i + 1,
                Point = seQuestions[i].DefaultPoint,
                ShuffledOptionOrder = "A,B,C,D"
            });
        }

        // 9. Exam Periods
        var today = DateTime.Today;
        var period1 = new ExamPeriod
        {
            PeriodCode = "HK1-2627",
            PeriodName = "Kỳ thi kết thúc Học kỳ 1",
            AcademicYear = "2026-2027",
            Semester = "Học kỳ 1",
            StartDate = today.AddDays(-20),
            EndDate = today.AddDays(20),
            IsActive = true
        };
        var period2 = new ExamPeriod
        {
            PeriodCode = "HK2-2627",
            PeriodName = "Kỳ thi kết thúc Học kỳ 2 (Dự kiến)",
            AcademicYear = "2026-2027",
            Semester = "Học kỳ 2",
            StartDate = today.AddDays(90),
            EndDate = today.AddDays(130),
            IsActive = true
        };
        context.ExamPeriods.AddRange(period1, period2);
        await context.SaveChangesAsync(ct);

        // 10. Exam Sessions (4 past/graded sessions + 2 upcoming sessions)
        var s1 = new ExamSession
        {
            SessionCode = "CA-CS101-01",
            ExamPeriodId = period1.Id,
            SubjectId = subjects[0].Id,
            ExamRoomId = rooms[0].Id,
            ExamPaperId = paperCs101.Id,
            ExamDate = today.AddDays(-10),
            StartTime = new TimeSpan(7, 30, 0),
            EndTime = new TimeSpan(9, 0, 0),
            Proctor1Id = lecturers[0].Id,
            Proctor2Id = lecturers[1].Id,
            IsScoreLocked = true,
            LockedAt = today.AddDays(-7),
            LockedByUserId = academicUser.Id,
            Note = "Ca thi lớp CNTT-K20A - Đã chốt bảng điểm"
        };

        var s2 = new ExamSession
        {
            SessionCode = "CA-CS101-02",
            ExamPeriodId = period1.Id,
            SubjectId = subjects[0].Id,
            ExamRoomId = rooms[1].Id,
            ExamPaperId = paperCs102.Id,
            ExamDate = today.AddDays(-10),
            StartTime = new TimeSpan(9, 30, 0),
            EndTime = new TimeSpan(11, 0, 0),
            Proctor1Id = lecturers[2].Id,
            Proctor2Id = lecturers[3].Id,
            IsScoreLocked = false,
            Note = "Ca thi lớp CNTT-K20B - Đang mở nhập/sửa điểm"
        };

        var s3 = new ExamSession
        {
            SessionCode = "CA-DB201-01",
            ExamPeriodId = period1.Id,
            SubjectId = subjects[1].Id,
            ExamRoomId = rooms[2].Id,
            ExamPaperId = paperDb101.Id,
            ExamDate = today.AddDays(-6),
            StartTime = new TimeSpan(13, 30, 0),
            EndTime = new TimeSpan(15, 0, 0),
            Proctor1Id = lecturers[1].Id,
            Proctor2Id = lecturers[4].Id,
            IsScoreLocked = false,
            Note = "Ca thi CSDL tổng hợp K20A & K20B"
        };

        var s4 = new ExamSession
        {
            SessionCode = "CA-SE301-01",
            ExamPeriodId = period1.Id,
            SubjectId = subjects[2].Id,
            ExamRoomId = rooms[3].Id,
            ExamPaperId = paperSe101.Id,
            ExamDate = today.AddDays(-4),
            StartTime = new TimeSpan(7, 30, 0),
            EndTime = new TimeSpan(9, 0, 0),
            Proctor1Id = lecturers[2].Id,
            Proctor2Id = lecturers[0].Id,
            IsScoreLocked = false,
            Note = "Ca thi PTTK hướng đối tượng K19A"
        };

        var s5 = new ExamSession
        {
            SessionCode = "CA-NW202-01",
            ExamPeriodId = period1.Id,
            SubjectId = subjects[3].Id,
            ExamRoomId = rooms[0].Id,
            ExamDate = today.AddDays(5),
            StartTime = new TimeSpan(7, 30, 0),
            EndTime = new TimeSpan(9, 0, 0),
            Proctor1Id = lecturers[3].Id,
            Proctor2Id = lecturers[0].Id,
            IsScoreLocked = false,
            Note = "Ca thi sắp tới - Mạng máy tính K20A"
        };

        var s6 = new ExamSession
        {
            SessionCode = "CA-SE301-02",
            ExamPeriodId = period1.Id,
            SubjectId = subjects[2].Id,
            ExamRoomId = rooms[2].Id,
            ExamPaperId = paperSe101.Id,
            ExamDate = today.AddDays(7),
            StartTime = new TimeSpan(13, 30, 0),
            EndTime = new TimeSpan(15, 0, 0),
            Proctor1Id = lecturers[4].Id,
            Proctor2Id = lecturers[1].Id,
            IsScoreLocked = false,
            Note = "Ca thi sắp tới - PTTK hướng đối tượng K20A"
        };

        context.ExamSessions.AddRange(s1, s2, s3, s4, s5, s6);
        await context.SaveChangesAsync(ct);

        // 11. Exam Registrations & Sample Scores
        var registrations = new List<ExamRegistration>();

        // s1: students 0..4 (K20A) - graded & locked
        decimal?[] s1Scores = { 9.25m, 8.50m, 7.25m, 6.00m, 4.25m };
        for (int i = 0; i < 5; i++)
        {
            registrations.Add(new ExamRegistration
            {
                ExamSessionId = s1.Id,
                StudentId = students[i].Id,
                SeatNumber = $"SBD{(i + 1):000}",
                AttendanceStatus = AttendanceStatus.Attended,
                Score = s1Scores[i],
                Note = i == 0 ? "Bài làm xuất sắc" : null
            });
        }

        // s2: students 5..9 (K20B) - graded (1 absent)
        decimal?[] s2Scores = { 8.00m, 7.50m, 0.00m, 5.50m, 3.75m };
        AttendanceStatus[] s2Statuses = { AttendanceStatus.Attended, AttendanceStatus.Attended, AttendanceStatus.Absent, AttendanceStatus.Attended, AttendanceStatus.Attended };
        for (int i = 0; i < 5; i++)
        {
            registrations.Add(new ExamRegistration
            {
                ExamSessionId = s2.Id,
                StudentId = students[5 + i].Id,
                SeatNumber = $"SBD{(i + 1):000}",
                AttendanceStatus = s2Statuses[i],
                Score = s2Scores[i],
                Note = s2Statuses[i] == AttendanceStatus.Absent ? "Vắng không phép" : null
            });
        }

        // s3: students 0..9 (K20A + K20B) - DB201 graded
        decimal?[] s3Scores = { 8.75m, 9.00m, 6.50m, 5.25m, 4.50m, 7.75m, 6.75m, 8.25m, 0.00m, 5.75m };
        for (int i = 0; i < 10; i++)
        {
            var status = i == 8 ? AttendanceStatus.Suspended : AttendanceStatus.Attended;
            registrations.Add(new ExamRegistration
            {
                ExamSessionId = s3.Id,
                StudentId = students[i].Id,
                SeatNumber = $"SBD{(i + 1):000}",
                AttendanceStatus = status,
                Score = s3Scores[i],
                Note = status == AttendanceStatus.Suspended ? "Đình chỉ do sử dụng tài liệu" : null
            });
        }

        // s4: students 10..14 (K19A) - SE301 graded
        decimal?[] s4Scores = { 9.50m, 8.25m, 6.00m, 7.00m, 4.00m };
        for (int i = 0; i < 5; i++)
        {
            registrations.Add(new ExamRegistration
            {
                ExamSessionId = s4.Id,
                StudentId = students[10 + i].Id,
                SeatNumber = $"SBD{(i + 1):000}",
                AttendanceStatus = AttendanceStatus.Attended,
                Score = s4Scores[i]
            });
        }

        // s5 (upcoming): students 0..4 (K20A)
        for (int i = 0; i < 5; i++)
        {
            registrations.Add(new ExamRegistration
            {
                ExamSessionId = s5.Id,
                StudentId = students[i].Id,
                SeatNumber = $"SBD{(i + 1):000}",
                AttendanceStatus = AttendanceStatus.Registered,
                Score = null
            });
        }

        // s6 (upcoming): students 0..4 (K20A)
        for (int i = 0; i < 5; i++)
        {
            registrations.Add(new ExamRegistration
            {
                ExamSessionId = s6.Id,
                StudentId = students[i].Id,
                SeatNumber = $"SBD{(i + 1):000}",
                AttendanceStatus = AttendanceStatus.Registered,
                Score = null
            });
        }

        context.ExamRegistrations.AddRange(registrations);
        await context.SaveChangesAsync(ct);

        // 12. Sample Score Audit Log
        context.ScoreAuditLogs.Add(new ScoreAuditLog
        {
            ExamRegistrationId = registrations[0].Id,
            OldScore = 8.75m,
            NewScore = 9.25m,
            OldStatus = AttendanceStatus.Attended,
            NewStatus = AttendanceStatus.Attended,
            Reason = "Cập nhật sau phúc khảo cộng thêm 0.5 điểm câu tự luận số 10",
            ChangedByUserId = lecturerUsers[0].Id,
            ChangedAt = today.AddDays(-8)
        });
        await context.SaveChangesAsync(ct);
    }
}
