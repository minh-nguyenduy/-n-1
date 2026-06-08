import os
import cv2
# pyrefly: ignore [missing-import]
from ultralytics import YOLO
import supervision as sv

class YoloModel1:
    def __init__(self, model_path="weights/model1.pt"):
        """
        Khởi tạo và tải trước mô hình YOLOv11 Segment từ file weights.
        :param model_path: Đường dẫn tới file trọng số (.pt) của bạn.
        """
        self.model_path = model_path
        print(f"[MODEL] Đang tải mô hình YOLOv11 Segment từ {model_path}...")
        try:
            self.model = YOLO(model_path)
            print("[MODEL] Mô hình YOLOv11 đã được tải thành công và sẵn sàng hoạt động.")
        except Exception as e:
            print(f"[MODEL] Lỗi: Không thể tải mô hình YOLOv11. Chi tiết: {e}")
            raise e

    def predict(self, frame, conf=0.40, iou=0.30):
        """
        Chạy dự đoán phân vùng (segmentation) trên hình ảnh đầu vào.
        :param frame: Ảnh gốc BGR đọc từ camera.
        :param conf: Ngưỡng tự tin (confidence threshold) tối thiểu để chấp nhận phát hiện.
        :param iou: Ngưỡng giao nhau (Intersection over Union threshold) cho Non-Maximum Suppression (NMS).
        :return: Kết quả dự đoán đầu tiên (Ultralytics Result).
        """
        print("[MODEL] Đang tiến hành chạy dự đoán (Inference)...")
        try:
            results = self.model.predict(frame, conf=conf, iou=iou)[0]
            print("[MODEL] Dự đoán hoàn tất.")
            return results
        except Exception as e:
            print(f"[MODEL] Lỗi trong quá trình chạy dự đoán: {e}")
            return None

    def annotate_and_save(self, frame, results, output_dir="detected_images", filename="last_triggered_result.jpg"):
        """
        Cắt ảnh đối tượng dựa trên mặt nạ phân vùng (Mask) và lưu bức ảnh kết quả xuống đĩa.
        :param frame: Ảnh gốc BGR trước khi vẽ.
        :param results: Kết quả dự đoán nhận được từ hàm predict().
        :param output_dir: Thư mục lưu trữ kết quả đầu ra.
        :param filename: Tên file ảnh kết quả cần lưu.
        :return: Đường dẫn đầy đủ của file kết quả được lưu, hoặc None nếu thất bại.
        """
        if results is None:
            print("[MODEL] Không cắt kết quả vì kết quả dự đoán rỗng (None).")
            return None, None

        import numpy as np
        print("[MODEL] Đang tiến hành cắt ảnh đối tượng theo phân vùng (Mask)...")
        try:
            # 1. Chuyển đổi kết quả phân vùng sang định dạng của supervision
            detections = sv.Detections.from_ultralytics(results)
            
            # 2. Kiểm tra nếu có kết quả phân đoạn (masks) và có đối tượng
            if detections.mask is not None and len(detections) > 0:
                print(f"[MODEL] Tìm thấy {len(detections)} đối tượng để cắt.")
                
                # Lấy đối tượng đầu tiên để cắt và hiển thị lên Dashboard
                i = 0
                mask = detections.mask[i]
                
                # Tạo ảnh đen có cùng kích thước với ảnh gốc (frame)
                # Sau đó copy vùng ảnh gốc dựa trên mask
                cropped_segment = np.zeros_like(frame)
                cropped_segment[mask] = frame[mask]
                
                # Lấy bounding box để crop sát vào đối tượng
                x1, y1, x2, y2 = detections.xyxy[i].astype(int)
                
                # Giới hạn bounding box trong kích thước ảnh để tránh lỗi chỉ mục
                h, w = frame.shape[:2]
                x1 = max(0, min(x1, w - 1))
                y1 = max(0, min(y1, h - 1))
                x2 = max(0, min(x2, w))
                y2 = max(0, min(y2, h))
                
                # Tiến hành cắt sát đối tượng
                if x2 > x1 and y2 > y1:
                    final_crop = cropped_segment[y1:y2, x1:x2]
                else:
                    final_crop = cropped_segment
                
                # 3. Tạo thư mục đầu ra nếu chưa tồn tại
                if not os.path.exists(output_dir):
                    os.makedirs(output_dir)
                    print(f"[MODEL] Đã tạo thư mục đầu ra: {output_dir}")
                
                # 4. Lưu ảnh đã cắt sát vào đĩa
                output_path = os.path.join(output_dir, filename)
                cv2.imwrite(output_path, final_crop)
                print(f"[MODEL] -> [THÀNH CÔNG] Đã cắt và lưu ảnh phân vùng vào: {output_path}")
                
                return output_path, final_crop
            else:
                print("[MODEL] Không tìm thấy mask nào để cắt.")
                # Nếu không tìm thấy đối tượng nào, tạo ảnh thông báo đen để tránh crash hiển thị
                h, w = frame.shape[:2]
                no_object_img = np.zeros_like(frame)
                cv2.putText(no_object_img, "KHONG TIM THAY DOI TUONG", (int(w * 0.1), int(h * 0.5)),
                            cv2.FONT_HERSHEY_SIMPLEX, 0.6, (0, 0, 255), 2)
                return None, no_object_img
                
        except Exception as e:
            print(f"[MODEL] Lỗi trong quá trình cắt hoặc lưu kết quả: {e}")
            return None, None
