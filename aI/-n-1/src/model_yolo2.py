import os
import cv2
from ultralytics import YOLO
import supervision as sv

class YoloModel2:
    def __init__(self, model_path="weights/model2.pt"):
        """
        Khởi tạo và tải trước mô hình YOLOv8 Object Detection (Model 2) từ file weights.
        :param model_path: Đường dẫn tới file trọng số (.pt) của bạn.
        """
        self.model_path = model_path
        print(f"[MODEL 2] Đang tải mô hình YOLOv8 từ {model_path}...")
        try:
            self.model = YOLO(model_path)
            print("[MODEL 2] Mô hình YOLOv8 đã được tải thành công và sẵn sàng hoạt động.")
        except Exception as e:
            print(f"[MODEL 2] Lỗi: Không thể tải mô hình. Chi tiết: {e}")
            raise e

    def predict(self, frame, conf=0.25, iou=0.45):
        """
        Chạy dự đoán nhận diện vật thể (Object Detection) trên hình ảnh đầu vào (ảnh đã cắt từ Model 1).
        :param frame: Ảnh đã cắt (crop) từ Model 1.
        :param conf: Ngưỡng tự tin (confidence threshold).
        :param iou: Ngưỡng giao nhau (IOU threshold).
        :return: Kết quả dự đoán đầu tiên (Ultralytics Result).
        """
        print("[MODEL 2] Đang tiến hành chạy nhận diện linh kiện...")
        try:
            results = self.model.predict(frame, conf=conf, iou=iou)[0]
            print("[MODEL 2] Nhận diện hoàn tất.")
            return results
        except Exception as e:
            print(f"[MODEL 2] Lỗi trong quá trình chạy dự đoán: {e}")
            return None

    def annotate_and_save(self, cropped_frame, results, output_dir="detected_images", filename="model2_result.jpg"):
        """
        Vẽ đè các bounding box và nhãn lên ảnh đã cắt, sau đó lưu xuống đĩa.
        :param cropped_frame: Ảnh đã cắt (crop) nhận được từ Model 1.
        :param results: Kết quả dự đoán của Model 2.
        :param output_dir: Thư mục lưu kết quả.
        :param filename: Tên tệp lưu ảnh.
        :return: Đường dẫn tệp ảnh và ảnh đã vẽ nhãn.
        """
        if results is None:
            print("[MODEL 2] Không vẽ kết quả vì kết quả rỗng.")
            return None, cropped_frame

        print("[MODEL 2] Đang vẽ hộp giới hạn (Boxes) và nhãn linh kiện...")
        try:
            detections = sv.Detections.from_ultralytics(results)
            
            # Khởi tạo bộ vẽ bounding box và nhãn
            box_annotator = sv.BoxAnnotator()
            label_annotator = sv.LabelAnnotator(
                text_color=sv.Color.BLACK,
                text_position=sv.Position.CENTER
            )
            
            # Tạo danh sách nhãn hiển thị trực quan (tên lớp + độ tự tin %)
            labels = [
                f"{results.names[class_id]} {confidence:.2%}"
                for class_id, confidence in zip(detections.class_id, detections.confidence)
            ]
            
            annotated_image = cropped_frame.copy()
            annotated_image = box_annotator.annotate(annotated_image, detections=detections)
            annotated_image = label_annotator.annotate(annotated_image, detections=detections, labels=labels)
            
            # Tạo thư mục nếu chưa tồn tại
            if not os.path.exists(output_dir):
                os.makedirs(output_dir)
                
            output_path = os.path.join(output_dir, filename)
            cv2.imwrite(output_path, annotated_image)
            print(f"[MODEL 2] -> [THÀNH CÔNG] Đã vẽ nhãn và lưu ảnh kết quả vào: {output_path}")
            
            return output_path, annotated_image
        except Exception as e:
            print(f"[MODEL 2] Lỗi trong quá trình vẽ kết quả: {e}")
            return None, cropped_frame
