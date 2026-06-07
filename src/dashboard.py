import cv2
import numpy as np

class Dashboard:
    def __init__(self, width=640, height=480, window_name="He thong Giam sat & Nhan dien (Always-On)"):
        """
        Khởi tạo bảng điều khiển hiển thị ghép song song (Side-by-Side Dashboard).
        :param width: Chiều rộng của một nửa màn hình (mặc định bằng chiều rộng ảnh camera)
        :param height: Chiều cao của màn hình
        :param window_name: Tên cửa sổ OpenCV hiển thị
        """
        self.width = width
        self.height = height
        self.window_name = window_name
        
        # Khởi tạo ảnh đen placeholder cho màn hình kết quả nhận diện bên phải
        self.placeholder = np.zeros((height, width, 3), dtype=np.uint8)
        cv2.putText(self.placeholder, "DANG CHO TIN HIEU (UART)...", (int(width * 0.1), int(height * 0.5)),
                    cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0, 255, 0), 2)
        
        # Khung hình kết quả nhận diện mới nhất
        self.latest_detection = self.placeholder.copy()

    def update_detection(self, annotated_image, qc_results=None):
        """
        Cập nhật khung hình kết quả nhận diện mới nhất bên phải và thông tin QC.
        """
        if annotated_image is not None:
            self.latest_detection = annotated_image.copy()
        if qc_results is not None:
            self.latest_qc_results = qc_results

    def show(self, live_frame, status_text="LIVE STREAM CAMERA"):
        """
        Ghép song song màn hình trực tiếp, màn hình kết quả nhận diện, và bảng thông tin QC (3 cột),
        sau đó hiển thị ra cửa sổ OpenCV và trả về phím bấm người dùng nhập vào.
        :param live_frame: Khung hình video trực tiếp từ camera.
        :param status_text: Trạng thái hiển thị đè lên luồng trực tiếp.
        :return: Mã phím bấm người dùng nhập vào (chờ trong 1ms).
        """
        # Tạo bản sao của ảnh camera để không vẽ đè vĩnh viễn lên ảnh gốc
        display_live = live_frame.copy()
        
        # Vẽ nhãn trạng thái lên góc trái màn hình live stream
        cv2.putText(display_live, status_text, (15, 30), 
                    cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0, 255, 0), 2)
        
        # Kích thước hiển thị gọn gàng của mỗi cột ảnh (đảm bảo không bị tràn màn hình)
        display_w = 480
        display_h = 360
        
        # Resize luồng live camera
        display_live_resized = cv2.resize(display_live, (display_w, display_h))
        
        # Resize và pad ảnh kết quả nhận diện để khớp kích thước display_h x display_w
        padded = np.zeros((display_h, display_w, 3), dtype=np.uint8)
        h, w = self.latest_detection.shape[:2]
        if h > 0 and w > 0:
            scale = min(display_w / w, display_h / h)
            new_w = max(1, int(w * scale))
            new_h = max(1, int(h * scale))
            resized = cv2.resize(self.latest_detection, (new_w, new_h))
            
            # Căn giữa ảnh đã resize
            x_offset = (display_w - new_w) // 2
            y_offset = (display_h - new_h) // 2
            padded[y_offset:y_offset+new_h, x_offset:x_offset+new_w] = resized
            
        display_det_resized = padded
            
        # Tạo bảng điều khiển QC bên phải cùng (Cột 3) - kích thước 260px x 360px
        qc_w = 260
        qc_panel = np.zeros((display_h, qc_w, 3), dtype=np.uint8)
        
        # Tô màu nền tối sang trọng (Dark theme) cho QC Panel
        qc_panel[:] = (24, 24, 24)
        
        # Vẽ viền cho QC panel
        cv2.rectangle(qc_panel, (0, 0), (qc_w - 1, display_h - 1), (50, 50, 50), 1)
        
        # Ghi tiêu đề
        cv2.putText(qc_panel, "QUALITY CONTROL", (15, 25),
                    cv2.FONT_HERSHEY_SIMPLEX, 0.5, (240, 240, 240), 2, cv2.LINE_AA)
        
        # Vẽ đường phân cách dưới tiêu đề
        cv2.line(qc_panel, (15, 35), (qc_w - 15, 35), (100, 100, 100), 1, cv2.LINE_AA)
        
        if hasattr(self, 'latest_qc_results') and self.latest_qc_results is not None:
            # Ghi trạng thái tổng thể (PASS/FAIL)
            qc_status = self.latest_qc_results.get("status", "FAIL")
            status_color = (0, 255, 0) if qc_status == "PASS" else (0, 0, 255)
            
            cv2.putText(qc_panel, "BOARD:", (15, 62),
                        cv2.FONT_HERSHEY_SIMPLEX, 0.4, (200, 200, 200), 1, cv2.LINE_AA)
                        
            # Vẽ hộp trạng thái nổi bật
            status_box_x = 80
            status_box_y = 45
            cv2.rectangle(qc_panel, (status_box_x, status_box_y), (status_box_x + 75, status_box_y + 25), status_color, -1)
            cv2.putText(qc_panel, qc_status, (status_box_x + 15, status_box_y + 18),
                        cv2.FONT_HERSHEY_SIMPLEX, 0.5, (0, 0, 0) if qc_status == "PASS" else (255, 255, 255), 2, cv2.LINE_AA)
            
            # Ghi chi tiết từng vùng
            y_offset = 105
            for zone in self.latest_qc_results.get("details", []):
                zone_id = zone["id"]
                class_name = zone["class_name"]
                status = zone["status"]
                overlap = zone.get("overlap", 0.0)
                
                # Màu và nhãn hiển thị cho từng trạng thái
                if status == "OK":
                    item_color = (0, 255, 0)
                    status_txt = "OK"
                elif status == "MISALIGNED":
                    item_color = (0, 165, 255)
                    status_txt = "MIS"
                else:
                    item_color = (0, 0, 255)
                    status_txt = "MISS"
                
                # Vẽ chấm tròn hiển thị trạng thái
                cv2.circle(qc_panel, (20, y_offset - 4), 3, item_color, -1, cv2.LINE_AA)
                
                # Tên vùng / linh kiện
                name_txt = f"{zone_id} ({class_name}):"
                cv2.putText(qc_panel, name_txt, (30, y_offset),
                            cv2.FONT_HERSHEY_SIMPLEX, 0.38, (230, 230, 230), 1, cv2.LINE_AA)
                
                # Tỉ lệ overlap và trạng thái chữ
                val_txt = f"{status_txt} ({overlap:.0%})"
                cv2.putText(qc_panel, val_txt, (165, y_offset),
                            cv2.FONT_HERSHEY_SIMPLEX, 0.38, item_color, 1, cv2.LINE_AA)
                
                y_offset += 22
        else:
            # Trạng thái chờ
            cv2.putText(qc_panel, "AWAITING QC TRIGGER...", (15, 62),
                        cv2.FONT_HERSHEY_SIMPLEX, 0.4, (150, 150, 150), 1, cv2.LINE_AA)
            
        # Ghép song song nằm ngang (Horizontal Concatenation) 3 cột hiển thị
        combined = cv2.hconcat([display_live_resized, display_det_resized, qc_panel])
        
        # Hiển thị cửa sổ
        cv2.imshow(self.window_name, combined)
        
        # Lắng nghe sự kiện bàn phím trong 1ms
        key = cv2.waitKey(1) & 0xFF
        return key

    def close(self):
        """
        Đóng an toàn toàn bộ cửa sổ hiển thị.
        """
        cv2.destroyAllWindows()
        print("[DASHBOARD] Đã đóng tất cả các cửa sổ hiển thị giao diện.")
