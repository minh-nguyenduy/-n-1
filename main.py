import time
import cv2
from src.serial_comm import SerialListener
from src.camera import CameraHandler
from src.model_yolo1 import YoloModel1
from src.model_yolo2 import YoloModel2
from src.validator import ComponentValidator
from src.dashboard import Dashboard

def main():
    # =========================================================================
    # 1. CẤU HÌNH THÔNG SỐ HỆ THỐNG
    # =========================================================================
    PORT = "COM6"                   # Cổng COM kết nối thực tế với vi điều khiển
    BAUD_RATE = 9600                # Tốc độ baud truyền UART
    
    CAMERA_INDEX = 1                # ID của Webcam của bạn (0, 1, 2...)
    SHARPNESS_THRESHOLD = 1500.0    # Ngưỡng độ nét Laplacian tối thiểu để chụp
    TIMEOUT_SEC = 5.0               # Thời gian quét nét tối đa (giây) tránh bị kẹt
    
    MODEL_PATH = "weights/model1.pt"  # Đường dẫn tới mô hình YOLOv11 Segment
    MODEL2_PATH = "weights/model2.pt" # Đường dẫn tới mô hình YOLOv8 Object Detection
    
    # =========================================================================
    # 2. KHỞI TẠO CÁC PHÂN HỆ
    # =========================================================================
    print("==================================================")
    print("Đang khởi tạo các phân hệ hệ thống...")
    print("==================================================")
    
    # Khởi tạo lắng nghe UART
    try:
        listener = SerialListener(port=PORT, baudrate=BAUD_RATE)
    except Exception:
        print("[HỆ THỐNG] Lỗi: Không thể khởi chạy do không kết nối được cổng Serial.")
        return

    # Khởi tạo Camera Handler (Bật camera luôn khi khởi động app)
    camera = CameraHandler(
        camera_index=CAMERA_INDEX, 
        sharpness_threshold=SHARPNESS_THRESHOLD, 
        timeout=TIMEOUT_SEC
    )
    
    if camera.cap is None or not camera.cap.isOpened():
        print("[HỆ THỐNG] Lỗi: Không thể tiếp tục do Camera không hoạt động.")
        listener.close()
        return

    # Khởi tạo mô hình YOLOv11 Segment (Model 1) và YOLOv8 Component Detection (Model 2)
    try:
        model1 = YoloModel1(model_path=MODEL_PATH)
    except Exception:
        print("[HỆ THỐNG] Lỗi: Không thể khởi chạy do lỗi tải mô hình YOLOv11 (Model 1).")
        listener.close()
        camera.close()
        return

    try:
        model2 = YoloModel2(model_path=MODEL2_PATH)
    except Exception:
        print("[HỆ THỐNG] Lỗi: Không thể khởi chạy do lỗi tải mô hình YOLOv8 (Model 2).")
        listener.close()
        camera.close()
        return

    # Khởi tạo bộ kiểm tra chất lượng vị trí linh kiện (Quality Control Validator)
    validator = ComponentValidator()

    # =========================================================================
    # 3. CHUẨN BỊ GIAO DIỆN GHẾP SONG SONG (DASHBOARD)
    # =========================================================================
    # Lấy kích thước ảnh thực tế của camera để cấu hình Dashboard
    width = int(camera.cap.get(cv2.CAP_PROP_FRAME_WIDTH))
    height = int(camera.cap.get(cv2.CAP_PROP_FRAME_HEIGHT))
    if width <= 0 or height <= 0:
        width, height = 640, 480

    # Khởi tạo bảng điều khiển hiển thị
    dashboard = Dashboard(width=width, height=height)

    print("\n==================================================")
    print("HỆ THỐNG ĐÃ SẴN SÀNG HOẠT ĐỘNG HOÀN TOÀN!")
    print(f"- Cổng lắng nghe: {PORT} (Baudrate: {BAUD_RATE})")
    print(f"- Thiết bị Camera ID: {CAMERA_INDEX} (Chạy liên tục)")
    print(f"- Mô hình dự đoán: {MODEL_PATH}")
    print("Đang đọc dữ liệu & Truyền luồng camera trực tiếp...")
    print("Nhấn 'q' tại cửa sổ hiển thị hoặc Ctrl+C tại Terminal để thoát.")
    print("==================================================\n")

    # =========================================================================
    # 4. VÒNG LẶP ĐIỀU PHỐI VÀ CẬP NHẬT MÀN HÌNH CHÍNH
    # =========================================================================
    try:
        while True:
            # A. Đọc luồng video camera trực tiếp (Live Stream) liên tục
            ret, live_frame = camera.cap.read()
            if not ret:
                continue

            # B. Đọc tín hiệu từ vi điều khiển gửi lên qua UART
            signal = listener.read_signal()
            
            # KỊCH BẢN 1: Nhận tín hiệu kích hoạt chụp ảnh và nhận dạng ('1')
            if signal == '1':
                current_time = time.strftime('%H:%M:%S')
                print(f"\n[{current_time}] -> [KÍCH HOẠT] Đã nhận tín hiệu '1'!")
                
                # Gọi hàm quét lấy nét tự động, truyền vào đối tượng Dashboard
                sharp_frame = camera.capture_sharp_frame(dashboard)
                
                if sharp_frame is not None:
                    # Chạy mô hình YOLOv11 Segment dự đoán vật thể (Model 1)
                    results1 = model1.predict(sharp_frame)
                    
                    # Cắt phân vùng vật thể ra khỏi nền
                    output_path1, cropped_image = model1.annotate_and_save(sharp_frame, results1)
                    
                    if cropped_image is not None:
                        # Chuẩn hóa kích thước ảnh cắt về kích thước template chuẩn (640, 512)
                        # để khớp hoàn hảo với tọa độ các vùng reference zones trong validator
                        cropped_image = cv2.resize(cropped_image, (640, 512))
                        
                        # Chạy mô hình YOLOv8 để nhận diện linh kiện trên ảnh đã cắt (Model 2)
                        results2 = model2.predict(cropped_image)
                        
                        # Vẽ hộp giới hạn linh kiện và nhãn linh kiện
                        output_path2, final_image = model2.annotate_and_save(cropped_image, results2)
                        
                        # Kiểm tra vị trí tương đối các linh kiện (Quality Control)
                        if final_image is not None:
                            import supervision as sv
                            detections2 = sv.Detections.from_ultralytics(results2)
                            qc_results = validator.validate_detections(detections2, results2.names)
                            
                            # TỰ ĐỘNG XOAY LẬT 180 ĐỘ NẾU CÓ TỪ 4 LINH KIỆN TRỞ LÊN KHÔNG QUÁ 30% ĐỘ TRÙNG KHỚP
                            # Kích hoạt lật ngược ảnh nếu có ít nhất 4 linh kiện mẫu có độ trùng khớp dưới 30%
                            num_low_overlap = sum(1 for status in qc_results["details"] if status.get("overlap", 0.0) < 0.30)
                            if num_low_overlap >= 4:
                                print("[QC CHECK] Không có linh kiện nào khớp zone. Có thể bo mạch bị ngược 180 độ. Tiến hành lật ảnh...")
                                # Lật ngược ảnh cắt chuẩn 180 độ
                                cropped_image = cv2.rotate(cropped_image, cv2.ROTATE_180)
                                # Chạy lại Model 2 trên ảnh đã lật
                                results2 = model2.predict(cropped_image)
                                # Vẽ hộp giới hạn linh kiện và nhãn linh kiện trên ảnh đã lật
                                output_path2, final_image = model2.annotate_and_save(cropped_image, results2)
                                
                                if final_image is not None:
                                    detections2 = sv.Detections.from_ultralytics(results2)
                                    # Chạy lại QC validator trên kết quả mới
                                    qc_results = validator.validate_detections(detections2, results2.names)
                            
                            if final_image is not None:
                                # Vẽ đè các vùng zone QC lên ảnh kết quả
                                final_image = validator.draw_zones_on_image(final_image, qc_results)
                                
                                # Lưu đè lại ảnh kết quả cuối cùng đã có các zone QC
                                if output_path2 is not None:
                                    cv2.imwrite(output_path2, final_image)
                                
                                # Cập nhật kết quả nhận diện lên khung hình bên phải của Dashboard và truyền kết quả QC vào
                                dashboard.update_detection(final_image, qc_results)
                    else:
                        print("[HỆ THỐNG] Lỗi: Không cắt được phân vùng đối tượng từ Model 1.")
                else:
                    print("[HỆ THỐNG] Lỗi: Không chụp được hình ảnh hợp lệ để đưa vào model.")
                
                print("\n[HỆ THỐNG] Đã xử lý xong tín hiệu. Trở lại trạng thái lắng nghe...")
                
            # KỊCH BẢN 2: Nhận tín hiệu chờ ('0')
            elif signal == '0':
                current_time = time.strftime('%H:%M:%S')
                print(f"[{current_time}] -> [CHỜ] Nhận tín hiệu '0'. Không kích hoạt chụp ảnh.")

            # C. Hiển thị màn hình ghép chính thông qua lớp Dashboard
            key = dashboard.show(live_frame, status_text="LIVE STREAM CAMERA")
            
            # Lắng nghe sự kiện bấm phím 'q' để thoát
            if key == ord('q'):
                break
            
    except KeyboardInterrupt:
        print("\n[ĐÃ DỪNG CHƯƠNG TRÌNH] Đang ngắt kết nối và giải phóng tài nguyên...")
    finally:
        # Giải phóng cổng COM, camera và đóng cửa sổ an toàn khi đóng ứng dụng
        listener.close()
        camera.close()
        dashboard.close()

if __name__ == "__main__":
    main()
