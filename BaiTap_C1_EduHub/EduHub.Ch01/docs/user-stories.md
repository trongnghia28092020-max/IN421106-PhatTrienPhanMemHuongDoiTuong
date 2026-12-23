# User Stories - Hệ thống EduHub

## 1. Nhóm Actor: Sinh viên (Student)

### US-01: Đăng ký tham gia Câu lạc bộ
* **Story:** As a Sinh viên, I want to đăng ký tham gia một CLB mà tôi yêu thích, so that tôi có thể trở thành thành viên và tham gia các hoạt động của CLB đó.
* **Acceptance Criteria:**
  * **Given** sinh viên đã có thông tin hợp lệ (họ tên, email, MSSV), **When** gửi yêu cầu tham gia CLB, **Then** hệ thống ghi nhận sinh viên vào danh sách thành viên của CLB.
  * Hệ thống từ chối đăng ký nếu email không hợp lệ hoặc sinh viên đã tồn tại trong CLB đó.

### US-02: Đăng ký tham dự Sự kiện
* **Story:** As a Sinh viên, I want to đăng ký tham gia các sự kiện do CLB tổ chức, so that tôi có thể giữ chỗ và cập nhật lịch trình tham dự.
* **Acceptance Criteria:**
  * **Given** sự kiện vẫn còn chỗ trống (chưa đạt mức Capacity), **When** sinh viên đăng ký sự kiện, **Then** hệ thống tạo một phiếu đăng ký với trạng thái mặc định là `Pending`.
  * Nếu sự kiện đã đủ số lượng người tối đa (`Capacity`), hệ thống không cho phép đăng ký thêm.

### US-03: Điểm danh (Check-in) tại Sự kiện
* **Story:** As a Sinh viên, I want to thực hiện check-in khi đến tham gia sự kiện, so that sự có mặt của tôi được ghi nhận chính thức.
* **Acceptance Criteria:**
  * **Given** sinh viên có phiếu đăng ký ở trạng thái `Confirmed`, **When** thực hiện check-in (qua QR hoặc thủ công), **Then** hệ thống tạo bản ghi CheckIn kèm thời gian thực tế.
  * Không cho phép check-in nếu phiếu đăng ký đang ở trạng thái `Pending` hoặc `Cancelled`.

---

## 2. Nhóm Actor: Ban chủ nhiệm CLB (Club Manager)

### US-04: Tạo sự kiện mới cho CLB
* **Story:** As a thành viên Ban CLB, I want to tạo mới một sự kiện cho CLB của mình, so that tôi có thể thu hút sinh viên đăng ký tham gia.
* **Acceptance Criteria:**
  * Ban CLB phải nhập đầy đủ tên sự kiện, thời gian tổ chức, sức chứa tối đa (`Capacity > 0`) và hình thức (Online/Offline).
  * Sự kiện tạo thành công phải được liên kết với mã định danh (`ClubId`) của CLB tổ chức.

### US-05: Xuất báo cáo tham dự sự kiện
* **Story:** As a thành viên Ban CLB, I want to xem danh sách và xuất báo cáo số lượng người đăng ký cũng như đã check-in, so that tôi có thể đánh giá mức độ thành công của sự kiện.
* **Acceptance Criteria:**
  * Báo cáo hiển thị chính xác tổng số lượt đăng ký, tổng số lượt đã check-in.
  * Hiển thị danh sách họ tên chi tiết của các thành viên đã tham gia.

---

## 3. Nhóm Actor: Quản trị viên hệ thống (Admin)

### US-06: Tạo và quản lý Câu lạc bộ
* **Story:** As an Admin, I want to khởi tạo thông tin các CLB mới trên hệ thống, so that các CLB có không gian hoạt động chính thức.
* **Acceptance Criteria:**
  * Tên CLB không được để trống và phải có mô tả đi kèm.
  * Hệ thống tự động lưu lại thời điểm khởi tạo (`CreatedAt`).