import cv2
import time

class CameraHandler:
    def __init__(self, camera_index=1, sharpness_threshold=1500.0, timeout=5.0):
        """
        Khởi tạo và giữ kết nối Camera hoạt động liên tục (Always-on).
        :param camera_index: ID của webcam kết nối máy tính (0, 1, 2...)
        :param sharpness_threshold: Ngưỡng độ nét tối thiểu để chụp tự động
        :param timeout: Thời gian quét nét tối đa (giây) tránh kẹt hệ thống
        """
        self.camera_index = camera_index
        self.sharpness_threshold = sharpness_threshold
        self.timeout = timeout
        
        print(f"[CAMERA] Đang khởi động camera ID: {self.camera_index} (Chế độ Always-On)...")
        self.cap = cv2.VideoCapture(self.camera_index)
        
        if self.cap.isOpened():
            # Bật chế độ tự động lấy nét (Hardware Autofocus) nếu webcam hỗ trợ
            self.cap.set(cv2.CAP_PROP_AUTOFOCUS, 1)
            print(f"[CAMERA] Cổng kết nối camera ID {self.camera_index} đã MỞ và sẵn sàng.")
        else:
            print(f"[CAMERA] Lỗi nghiêm trọng: Không thể khởi chạy webcam ID {self.camera_index}!")

    def variance_of_laplacian(self, image):
        """
        Tính toán điểm độ nét của bức ảnh bằng thuật toán Variance of Laplacian.
        """
        gray = cv2.cvtColor(image, cv2.COLOR_BGR2GRAY)
        return cv2.Laplacian(gray, cv2.CV_64F).var()

    def capture_sharp_frame(self, dashboard):
        """
        Quét lấy nét từ camera đã được mở sẵn và trả về bức ảnh sắc nét nhất.
        Trước khi quét, sẽ giải phóng bộ đệm (flush buffer) để lấy ảnh thời gian thực mới nhất.
        :param dashboard: Đối tượng Dashboard để thực hiện cập nhật giao diện hiển thị.
        """
        if self.cap is None or not self.cap.isOpened():
            print("[CAMERA] Lỗi: Camera chưa được khởi tạo hoặc đã bị đóng!")
            return None

        captured_frame = None
        try:
            # 1. Giải phóng bộ đệm (flush buffer) 5 frames để loại bỏ các ảnh cũ lưu trong cache OpenCV,
            # giúp lấy được hình ảnh thời gian thực mới nhất từ cảm biến.
            for _ in range(5):
                self.cap.grab()

            start_time = time.time()
            best_frame = None
            best_sharpness = -1.0

            print(f"[CAMERA] Đang kiểm tra tiêu cự và chụp ảnh (Ngưỡng yêu cầu: {self.sharpness_threshold:.2f}, Timeout: {self.timeout}s)...")
            while (time.time() - start_time) < self.timeout:
                ret, frame = self.cap.read()
                if not ret:
                    continue

                # Tính độ nét của frame hiện tại
                sharpness = self.variance_of_laplacian(frame)

                # Lưu lại frame tốt nhất đề phòng timeout
                if sharpness > best_sharpness:
                    best_sharpness = sharpness
                    best_frame = frame.copy()

                # Đạt ngưỡng độ nét thì chọn luôn và dừng quét
                if sharpness >= self.sharpness_threshold:
                    captured_frame = frame.copy()
                    print(f"[CAMERA] -> [THÀNH CÔNG] Đã bắt được ảnh sắc nét: {sharpness:.2f}")
                    break

                # Cập nhật hiển thị quét lấy nét thông qua Dashboard
                dashboard.show(frame, status_text=f"Focusing... Sharpness: {sharpness:.2f}")

            # Trường hợp hết timeout mà chưa đạt ngưỡng, sử dụng ảnh nét nhất đã thu được
            if captured_frame is None and best_frame is not None:
                captured_frame = best_frame
                print(f"[CAMERA] -> [TIMEOUT] Quá {self.timeout}s, sử dụng ảnh nét nhất thu được: {best_sharpness:.2f}")

        except Exception as e:
            print(f"[CAMERA] Lỗi trong quá trình chụp ảnh: {e}")

        return captured_frame

    def close(self):
        if self.cap is not None and self.cap.isOpened():
            self.cap.release()
            print(f"[CAMERA] Đã ngắt kết nối và đóng camera ID {self.camera_index} an toàn.")
