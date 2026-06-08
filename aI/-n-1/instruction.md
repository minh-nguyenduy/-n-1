# Hướng dẫn Dự án: Hệ thống Giám sát & Nhận diện Real-time Kích hoạt qua UART & YOLOv11 Segment

Tài liệu này cung cấp mô tả chi tiết, cấu trúc mã nguồn, quy trình hoạt động (workflow) và hướng dẫn sử dụng toàn diện cho hệ thống giám sát và nhận dạng sản phẩm tự động.

---

## 1. Mô tả dự án
Hệ thống là sự kết hợp đồng bộ giữa **giao tiếp phần cứng (UART)**, **điều khiển camera thông minh (Autofocus)** và **trí tuệ nhân tạo (YOLOv11 Instance Segmentation)**:
* **Luồng hoạt động chính:** Hệ thống duy trì camera mở liên tục để hiển thị live stream giám sát, đồng thời kích hoạt tính năng **tự động lấy nét tự động phần cứng (Hardware Auto-focus) ngay từ lúc khởi động**. Khi nhận tín hiệu kích hoạt số `'1'` từ vi điều khiển (UART), hệ thống chỉ thực hiện **kiểm tra độ nét (phân tích điểm Laplacian)** để bắt lấy bức ảnh có tiêu cự hoàn hảo nhất từ luồng live stream sẵn có, sau đó truyền vào AI YOLOv11.
* **Xử lý AI:** Bức ảnh sắc nét sau đó được đưa vào mô hình YOLOv11 để dự đoán và phân vùng sản phẩm. Kết quả nhận diện (gồm mặt nạ phân vùng màu sắc và nhãn nhận dạng) được hiển thị song song ngay bên cạnh luồng video trực tiếp trên một bảng điều khiển (**Dashboard**) duy nhất và tự động lưu lại làm minh chứng.

---

## 2. Cấu trúc thư mục dự án
Dự án được xây dựng theo kiến trúc hướng đối tượng (OOP) phân rã module rõ ràng để đảm bảo tính sạch sẽ, dễ bảo trì và nâng cấp giao diện sau này:

```text
d:\Inference_model\
│
├── main.py                   # Luồng điều phối chính (Orchestrator)
├── requirements.txt          # Khai báo các thư viện phụ thuộc của hệ thống
├── instruction.md            # Tài liệu hướng dẫn này
│
├── weights/
│   └── model1.pt             # File trọng số mô hình YOLOv11 Segment đã train
│
└── src/
    ├── __init__.py
    ├── serial_comm.py        # Module UART lắng nghe tín hiệu vi điều khiển
    ├── camera.py             # Module quản lý webcam và thuật toán lấy nét tự động
    ├── model_yolo1.py        # Module xử lý AI YOLOv11 & vẽ đè bằng supervision
    └── dashboard.py          # Module quản lý giao diện ghép đôi Side-by-Side
```

### Chi tiết nhiệm vụ từng Module trong `src/`:
1. **`serial_comm.py` (`SerialListener`):** Mở cổng COM và lắng nghe luồng dữ liệu UART. Lọc bỏ các ký tự trống/ký tự nhiễu, chỉ trả về đúng tín hiệu kích hoạt `'0'` hoặc `'1'`.
2. **`camera.py` (`CameraHandler`):** Thiết lập camera ở chế độ luôn bật (Always-On). Bật tính năng Autofocus phần cứng. Cung cấp hàm quét lấy nét tự động bằng thuật toán **Laplacian Variance** để lọc ra frame ảnh có độ nét vượt ngưỡng mong muốn nhanh nhất.
3. **`model_yolo1.py` (`YoloModel1`):** Load mô hình YOLOv11 vào bộ nhớ khi bật ứng dụng để triệt tiêu độ trễ tải. Thực hiện nhận diện phân vùng và dùng thư viện `supervision` để vẽ đè kết quả lên ảnh, lưu lại dưới thư mục `detected_images/`.
4. **`dashboard.py` (`Dashboard`):** Quản lý toàn bộ giao diện OpenCV. Ghép luồng trực tiếp (bên trái) và luồng kết quả mới nhất (bên phải) thành giao diện ghép ngang, quản lý hiển thị chữ trạng thái và sự kiện đóng app bằng phím `'q'`.

---

## 3. Cấu trúc Workflow (Quy trình hoạt động)

Sơ đồ dưới đây mô tả luồng hoạt động xuyên suốt của hệ thống khi chạy thực tế:

```mermaid
graph TD
    Start[Khởi động main.py] --> InitUART[Khởi tạo SerialListener]
    InitUART --> InitCam[Khởi tạo CameraHandler Always-On]
    InitCam --> InitYOLO[Tải trước mô hình YOLOv11 Segment]
    InitYOLO --> InitUI[Khởi tạo Dashboard Side-by-Side]
    
    InitUI --> Loop[Vòng lặp chính]
    
    Loop --> ReadCam[1. Đọc frame trực tiếp từ camera]
    Loop --> ReadUART[2. Đọc tín hiệu từ UART]
    
    ReadUART -->|Không có tín hiệu hoặc tín hiệu = '0'| Render[3. Ghép song song Live Stream & Kết quả cũ]
    Render --> ShowWindow[4. Hiển thị lên Dashboard]
    ShowWindow --> KeyCheck{Người dùng nhấn 'q'?}
    KeyCheck -->|Không| Loop
    KeyCheck -->|Có| Close[5. Giải phóng tài nguyên & Đóng ứng dụng]
    
    ReadUART -->|Tín hiệu = '1' Kích hoạt| ClearBuf[Giải phóng bộ đệm camera cache]
    ClearBuf --> ScanFocus[Đọc các frame và đánh giá độ sắc nét Laplacian]
    ScanFocus -->|Đạt độ nét hoặc hết 5s timeout| GetFrame[Lấy frame ảnh sắc nét nhất]
    GetFrame --> YOLO[Đưa ảnh vào YOLOv11 Inference]
    YOLO --> Draw[Vẽ mặt nạ & nhãn bằng Supervision]
    Draw --> SaveImage[Lưu ảnh kết quả vào detected_images/]
    SaveImage --> UpdateUI[Cập nhật ảnh nhận diện lên nửa phải Dashboard]
    UpdateUI --> Render
```

---

## 4. Hướng dẫn thiết lập và sử dụng

### Bước 1: Cài đặt môi trường Python
Khuyến khích sử dụng môi trường ảo (Virtual Environment). Mở Terminal tại thư mục dự án và chạy lệnh sau để tự động cài đặt các thư viện bắt buộc:
```bash
pip install -r requirements.txt
```

### Bước 2: Cấu hình phần cứng trong file `main.py`
Mở file [main.py](file:///d:/Inference_model/main.py), điều chỉnh lại các tham số ở đầu hàm `main()` sao cho tương thích với máy tính của bạn:
* **`PORT = "COM3"`**: Đổi sang cổng COM thực tế của vi điều khiển (VD: `COM4`, `COM5`... xem tại Device Manager trên Windows).
* **`CAMERA_INDEX = 1`**: Đổi sang ID webcam của bạn. Nếu bạn dùng camera mặc định trên máy tính, hãy đổi thành `0`.
* **`SHARPNESS_THRESHOLD = 1500.0`**: Ngưỡng độ nét tối thiểu để chụp tự động. Nếu camera của bạn có độ nét kém hoặc phòng tối, hãy hạ thấp xuống `1000.0` - `1200.0`. Nếu camera cực kỳ sắc nét, bạn có thể tăng lên `1800.0`.
* **`TIMEOUT_SEC = 5.0`**: Thời gian tối đa để camera quét tìm ảnh nét. Nếu quá 5 giây mà chưa đạt ngưỡng, hệ thống sẽ tự chọn ảnh nét nhất thu được trong 5 giây đó.

### Bước 3: Khởi chạy và điều khiển
1. Chạy chương trình từ Terminal:
   ```bash
   python main.py
   ```
2. Giao diện dashboard ghép đôi song song sẽ hiển thị trên màn hình máy tính của bạn.
3. Khi vi điều khiển gửi ký tự `'1'` qua cổng UART, bạn sẽ thấy màn hình bên trái hiển thị dòng chữ `Focusing... Sharpness: XXXX` để quét tiêu cự, sau đó ngay lập tức màn hình bên phải sẽ hiển thị và cập nhật kết quả nhận diện đã được phân vùng từ AI YOLOv11.
4. **Để thoát chương trình:** Nhấn phím **`q`** trên cửa sổ hiển thị hoặc nhấn **`Ctrl + C`** trên Terminal để hệ thống tự động giải phóng tài nguyên cổng Serial và Webcam một cách an toàn.
