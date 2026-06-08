import time
import cv2
import threading  # <--- CHÈN THÊM ĐỂ XỬ LÝ BẤT ĐỒNG BỘ SERIAL
from src.serial_comm import SerialListener
from src.camera import CameraHandler
from src.model_yolo1 import YoloModel1
from src.model_yolo2 import YoloModel2
from src.validator import ComponentValidator
from src.dashboard import Dashboard
from src.csharp_bridge import CSharpBridge

# Biến toàn cục dạng mảng để lưu tín hiệu UART truyền từ luồng ngầm về luồng chính
uart_signal = [None]

def serial_reader_thread(listener, signal_container):
    """Luồng ngầm liên tục lắng nghe cổng COM, không làm nghẽn luồng xử lý ảnh chính"""
    while True:
        try:
            sig = listener.read_signal()
            if sig:
                signal_container[0] = str(sig).strip()
        except:
            break
        time.sleep(0.01)  # Tránh chiếm dụng 100% tài nguyên CPU

def main():
    print("==================================================")
    print("Dang khoi dong he thong phan lop...")
    print("==================================================")
    
    # 1. Khởi tạo cầu nối mạng với C# trước tiên
    bridge = CSharpBridge(host='127.0.0.1', port=5000)
    
    # 2. Bắt tay lấy thông số động do người dùng chọn từ giao diện C# truyền sang
    PORT, BAUD_RATE, CAMERA_INDEX = bridge.wait_for_config()
    
    # Ngưỡng phụ trợ cố định
    SHARPNESS_THRESHOLD = 1500.0    
    TIMEOUT_SEC = 5.0               
    MODEL_PATH = "weights/model1.pt"  
    MODEL2_PATH = "weights/model2.pt" 
    
    # 3. Khởi tạo công nghệ Serial từ thông số C# gửi xuống
    try:
        listener = SerialListener(port=PORT, baudrate=BAUD_RATE)
        print(f"[SERIAL] Da mo cong {PORT} thanh cong.")
        
        # KÍCH HOẠT LUỒNG NGẦM ĐỌC SERIAL NGAY TẠI ĐÂY (Vào nhanh, ra nhanh)
        t = threading.Thread(target=serial_reader_thread, args=(listener, uart_signal))
        t.daemon = True
        t.start()
    except:
        print(f"[HET HONG] Loi: Khong the mo cong Serial {PORT}.")
        return

    # Khởi tạo Camera từ ID camera do C# chọn
    camera = CameraHandler(
        camera_index=CAMERA_INDEX, 
        sharpness_threshold=SHARPNESS_THRESHOLD, 
        timeout=TIMEOUT_SEC
    )
    
    if camera.cap is None or not camera.cap.isOpened():
        print("[HET HONG] Loi: Camera khong hoat dong.")
        listener.close()
        return

    # Khởi tạo các mô hình AI YOLO
    try:
        model1 = YoloModel1(model_path=MODEL_PATH)
    except:
        print("[HET HONG] Loi: Khong the tai mo hinh YOLOv11 (Model 1).")
        listener.close()
        camera.close()
        return

    try:
        model2 = YoloModel2(model_path=MODEL2_PATH)
    except:
        print("[HET HONG] Loi: Khong the tai mo hinh YOLOv8 (Model 2).")
        listener.close()
        camera.close()
        return

    validator = ComponentValidator()

    # Lấy kích thước ảnh thực tế để làm Dashboard hiển thị phía sau sa bàn
    width = int(camera.cap.get(cv2.CAP_PROP_FRAME_WIDTH))
    height = int(camera.cap.get(cv2.CAP_PROP_FRAME_HEIGHT))
    if width <= 0 or height <= 0:
        width, height = 640, 480

    dashboard = Dashboard(width=width, height=height)

    print("\n==================================================")
    print("HE THONG DA SAN SANG HOAT DONG HOAN TOAN!")
    print("==================================================\n")

    # =========================================================================
    # 4. VÒNG LẶP ĐIỀU PHỐI THỜI GIAN THỰC (CHẠY PHĂNG PHĂNG KHÔNG NGHẼN)
    # =========================================================================
    try:
        while True:
            # A. Đọc luồng video từ camera trực tiếp liên tục
            ret, live_frame = camera.cap.read()
            if not ret:
                continue
                
            # Bắn khung hình trực tiếp sang C# (Bảo đảm mượt mà thời gian thực 30 FPS)
            bridge.send_to_csharp(mode_type="LIVE", frame=live_frame)

            # B. Lấy tín hiệu UART an toàn từ luồng ngầm (Tuyệt đối không gây block vòng lặp)
            signal = uart_signal[0]
            uart_signal[0] = None  # Reset cờ hiệu ngay sau khi đọc để tránh xử lý lặp
            
            # KỊCH BẢN 1: Nhận tín hiệu kích hoạt chụp ảnh và nhận dạng ('1')
            if signal == '1':
                current_time = time.strftime('%H:%M:%S')
                print(f"\n[{current_time}] -> [KÍCH HOẠT] Đã nhận tín hiệu '1' từ luồng ngầm!")
                
                sharp_frame = camera.capture_sharp_frame(dashboard)
                
                if sharp_frame is not None:
                    results1 = model1.predict(sharp_frame)
                    output_path1, cropped_image = model1.annotate_and_save(sharp_frame, results1)
                    
                    if cropped_image is not None:
                        cropped_image = cv2.resize(cropped_image, (640, 512))
                        results2 = model2.predict(cropped_image)
                        output_path2, final_image = model2.annotate_and_save(cropped_image, results2)
                        
                        if final_image is not None:
                            import supervision as sv
                            detections2 = sv.Detections.from_ultralytics(results2)
                            qc_results = validator.validate_detections(detections2, results2.names)
                            
                            num_low_overlap = sum(1 for status in qc_results["details"] if status.get("overlap", 0.0) < 0.30)
                            if num_low_overlap >= 4:
                                print("[QC CHECK] Bo mạch bị ngược 180 độ. Tiến hành lật ảnh...")
                                cropped_image = cv2.rotate(cropped_image, cv2.ROTATE_180)
                                results2 = model2.predict(cropped_image)
                                output_path2, final_image = model2.annotate_and_save(cropped_image, results2)
                                
                                if final_image is not None:
                                    detections2 = sv.Detections.from_ultralytics(results2)
                                    qc_results = validator.validate_detections(detections2, results2.names)
                            
                            if final_image is not None:
                                final_image = validator.draw_zones_on_image(final_image, qc_results)
                                
                                if output_path2 is not None:
                                    cv2.imwrite(output_path2, final_image)
                                
                                # Bắn ảnh kết quả AI + Dữ liệu chất lượng sang C# đóng băng tại khung phải
                                bridge.send_to_csharp(mode_type="RESULT", frame=final_image, ai_data=qc_results)
                                
                                dashboard.update_detection(final_image, qc_results)
                    else:
                        print("[HE THONG] Loi: Khong cat duoc phan vung tu Model 1.")
                else:
                    print("[HE THONG] Loi: Khong chup duoc hinh anh hop le.")
                
                print("\n[HE THONG] Da xu ly xong. Tro lai trang thai lang nghe...")
                
            # KỊCH BẢN 2: Nhận tín hiệu chờ ('0')
            elif signal == '0':
                current_time = time.strftime('%H:%M:%S')
                print(f"[{current_time}] -> [CHO] Nhan tin hieu '0'.")

            # C. Hiển thị màn hình ghép mặc định phía Python để đối chiếu
            key = dashboard.show(live_frame, status_text="LIVE STREAM CAMERA")
            if key == ord('q'):
                break
            
    except KeyboardInterrupt:
        print("\n[DA DUNG CHUONG TRINH] Dang giai phong tai nguyen...")
    finally:
        listener.close()
        camera.close()
        dashboard.close()

if __name__ == "__main__":
    main()