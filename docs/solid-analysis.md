# Phân tích vi phạm SOLID trong `ClubManager`

Trước khi refactor, class `ClubManager` trong `Ch02.Refactor/ClubManager.cs` là một *God class* ôm đồm toàn bộ nghiệp vụ, lưu trữ, ghi log và gửi thông báo. Dưới đây là 5 vi phạm chính:

| # | Vị trí trong `ClubManager.cs` | Nguyên tắc vi phạm | Hậu quả | Hướng refactor |
|---|---|---|---|---|
| 1 | `CreateClub` (dòng 35–64) | **SRP** (Single Responsibility) | Một hàm vừa kiểm tra tên CLB, lưu vào list, ghi file log, vừa gửi thông báo; thay đổi bất kỳ phần nào cũng phải sửa `ClubManager`. | Đưa luật tên về `Club.Create`, tách lưu trữ sang `IClubRepository`, log sang `IAppLogger`, điều phối trong `ClubService`. |
| 2 | `AddMemberToClub` (dòng 67–84) | **SRP** & **OCP** | Trộn luật sĩ số tối đa (`50`), lưu thành viên, ghi log file và in cứng 2 kênh Email + Slack; thêm kênh mới phải sửa thẳng hàm. | Tách kiểm tra sức chứa vào `Club.HasRoom`, gửi thông báo qua `INotificationService` và `INotificationServiceFactory`. |
| 3 | `CreateClub` nhánh `if/else` Gmail/Yahoo (dòng 52–63) | **OCP** (Open/Closed) | Muốn thêm SMS, Slack hoặc nhà cung cấp mới phải sửa chuỗi `if/else` đang chạy ổn định. | Dùng `INotificationService` + `NotificationServiceFactory` chọn kênh theo `NotificationChannel`. |
| 4 | `CreateEvent` (dòng 88–99) & `PrintClubReport` (dòng 103–113) | **OCP** & **SRP** | `CreateEvent` tự lặp danh sách để gửi email; `PrintClubReport` gắn chặt với `Console.WriteLine` nên muốn xuất CSV/JSON phải sửa code nghiệp vụ. | Tách thông báo sự kiện sang **Observer** (`IEventObserver`); tách định dạng báo cáo sang **Strategy** (`IReportStrategy`). |
| 5 | Toàn class (`_clubs`, `_members`, `File.AppendAllText`, `Console.WriteLine`) | **DIP** & **ISP** | Logic nghiệp vụ phụ thuộc trực tiếp vào danh sách nội bộ và I/O cụ thể (`File`, `Console`), rất khó viết unit test cô lập. | Phụ thuộc vào interface nhỏ (`IClubRepository`, `IMemberRepository`, `IEventRepository`, `IAppLogger`, `INotificationService`) và inject qua constructor; bọc log repo bằng **Decorator** `LoggingClubRepository`. |
