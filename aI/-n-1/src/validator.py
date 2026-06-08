import numpy as np
import cv2

class ComponentValidator:
    def __init__(self):
        """
        Khởi tạo bộ kiểm tra vị trí tương đối của linh kiện trên bo mạch.
        Lưu ý: Vì ảnh đầu vào là ảnh đã cắt sát từ Model 1, hệ tọa độ (x, y) 
        của ảnh cắt đã được chuẩn hóa theo bo mạch, giúp việc so sánh vị trí tương đối cực kỳ chính xác.
        """
        # Định nghĩa các vùng zone tương đối mẫu cho từng linh kiện (tinh chỉnh gọn gàng, ôm khít linh kiện).
        # Định dạng: [x_min, y_min, x_max, y_max] trên ảnh đã cắt.
        self.reference_zones = {
            "IC": [
                {"id": "U1", "bbox": [285, 155, 420, 330]}
            ],
            "button": [
                {"id": "SW1", "bbox": [470, 40, 610, 170]}
            ],
            "Cap": [
                {"id": "C1", "bbox": [485, 245, 610, 385]}
            ],
            "led": [
                {"id": "LD1", "bbox": [105, 70, 230, 195]}
            ],
            "diode": [
                {"id": "D1", "bbox": [160, 250, 225, 395]}
            ],
            "res": [
                {"id": "R1", "bbox": [70, 250, 165, 395]}
            ]
        }

    def calculate_overlap(self, bbox, zone_bbox):
        """
        Tính toán phần trăm diện tích zone bị phủ bởi bbox (Intersection / min(Box Area, Zone Area)).
        :param bbox: [x1, y1, x2, y2] của linh kiện detect được.
        :param zone_bbox: [zx1, zy1, zx2, zy2] của zone tương đối.
        :return: Tỷ lệ trùng (0.0 đến 1.0) và chỉ số IoU.
        """
        x1, y1, x2, y2 = bbox
        zx1, zy1, zx2, zy2 = zone_bbox

        # Diện tích các box
        area_box = max(0, x2 - x1) * max(0, y2 - y1)
        area_zone = max(0, zx2 - zx1) * max(0, zy2 - zy1)

        # Tính toán phần giao nhau
        ix1 = max(x1, zx1)
        iy1 = max(y1, zy1)
        ix2 = min(x2, zx2)
        iy2 = min(y2, zy2)

        iw = max(0, ix2 - ix1)
        ih = max(0, iy2 - iy1)
        intersection_area = iw * ih

        if intersection_area == 0 or area_zone == 0:
            return 0.0, 0.0

        # Trùng 80% với vùng zone: diện tích giao nhau / diện tích nhỏ nhất giữa box và zone
        min_area = min(area_box, area_zone)
        overlap_zone = intersection_area / min_area if min_area > 0 else 0.0
        
        # Intersection over Union (IoU)
        union_area = area_box + area_zone - intersection_area
        iou = intersection_area / union_area if union_area > 0 else 0.0

        return overlap_zone, iou

    def check_bbox_in_zone(self, bbox, zone_bbox, mode="centroid"):
        """
        Hàm tương thích ngược với code cũ nếu có chỗ nào gọi trực tiếp.
        """
        overlap, iou = self.calculate_overlap(bbox, zone_bbox)
        if mode == "centroid":
            x1, y1, x2, y2 = bbox
            zx1, zy1, zx2, zy2 = zone_bbox
            cx = (x1 + x2) / 2.0
            cy = (y1 + y2) / 2.0
            return (zx1 <= cx <= zx2) and (zy1 <= cy <= zy2)
        return overlap > 0.5

    def validate_detections(self, detections, class_names):
        """
        So sánh danh sách linh kiện phát hiện được với cấu hình các zone thiết lập sẵn.
        Tự động tính độ dịch chuyển (dx, dy) dựa trên linh kiện neo "IC" nếu được phát hiện.
        :param detections: Đối tượng sv.Detections từ Model 2.
        :param class_names: Danh sách tên lớp từ Model 2.
        :return: Một dict chứa kết quả kiểm tra chất lượng (Quality Control):
                 - "status": "PASS" hoặc "FAIL"
                 - "details": Danh sách kết quả chi tiết từng zone.
        """
        dx = 0
        dy = 0
        
        # Tâm mẫu chuẩn của IC U1 (tự động tính từ cấu hình reference_zones)
        ref_ic_zone = self.reference_zones["IC"][0]["bbox"]
        ref_ic_cx = (ref_ic_zone[0] + ref_ic_zone[2]) / 2.0
        ref_ic_cy = (ref_ic_zone[1] + ref_ic_zone[3]) / 2.0
        
        # Tìm độ lệch vị trí (dx, dy) dựa trên IC thực tế phát hiện được
        if detections is not None and len(detections) > 0:
            for i in range(len(detections)):
                class_id = detections.class_id[i]
                detected_class = class_names[class_id]
                if detected_class == "IC":
                    x1, y1, x2, y2 = detections.xyxy[i]
                    det_ic_cx = (x1 + x2) / 2.0
                    det_ic_cy = (y1 + y2) / 2.0
                    dx = det_ic_cx - ref_ic_cx
                    dy = det_ic_cy - ref_ic_cy
                    print(f"[QC VALIDATOR] Tim thay linh kien neo IC. Tinh do lech: dx = {dx:.1f}px, dy = {dy:.1f}px")
                    break

        # Khởi tạo bảng trạng thái cho tất cả các zone thiết lập sẵn
        zone_status = []
        for class_name, zones in self.reference_zones.items():
            for zone in zones:
                zx1, zy1, zx2, zy2 = zone["bbox"]
                # Dịch chuyển động tọa độ zone theo độ lệch của điểm neo IC
                shifted_bbox = [
                    zx1 + dx,
                    zy1 + dy,
                    zx2 + dx,
                    zy2 + dy
                ]
                zone_status.append({
                    "id": zone["id"],
                    "class_name": class_name,
                    "bbox": shifted_bbox,
                    "original_bbox": zone["bbox"],
                    "status": "MISSING",
                    "detected_bbox": None,
                    "confidence": 0.0,
                    "overlap": 0.0,
                    "iou": 0.0
                })

        if detections is not None and len(detections) > 0:
            # Duyệt qua từng zone đã dịch chuyển để tìm linh kiện phù hợp nhất
            for status in zone_status:
                target_class = status["class_name"]
                best_overlap = 0.0
                best_iou = 0.0
                best_bbox = None
                best_conf = 0.0

                # Tìm trong danh sách detect xem có linh kiện nào trùng tên lớp
                for i in range(len(detections)):
                    bbox = detections.xyxy[i]
                    class_id = detections.class_id[i]
                    confidence = detections.confidence[i]
                    detected_class = class_names[class_id]

                    if detected_class == target_class:
                        overlap, iou = self.calculate_overlap(bbox, status["bbox"])
                        if overlap > best_overlap:
                            best_overlap = overlap
                            best_iou = iou
                            best_bbox = bbox.tolist()
                            best_conf = float(confidence)

                # Cập nhật kết quả dựa trên độ trùng tối đa tìm thấy
                status["overlap"] = best_overlap
                status["iou"] = best_iou
                status["confidence"] = best_conf
                status["detected_bbox"] = best_bbox

                if best_overlap >= 0.80:
                    status["status"] = "OK"
                elif best_overlap > 0.0:
                    status["status"] = "MISALIGNED"
                else:
                    status["status"] = "MISSING"

        # Đánh giá xem bo mạch có PASS chất lượng hay không
        # Điều kiện PASS: Tất cả các zone đều phải ở trạng thái "OK" (trùng >= 80%)
        all_ok = len(zone_status) > 0 and all(status["status"] == "OK" for status in zone_status)
        qc_status = "PASS" if all_ok else "FAIL"

        return {
            "status": qc_status,
            "details": zone_status
        }

    def draw_zones_on_image(self, image, qc_results):
        """
        Vẽ đè các vùng zone thiết lập sẵn và trạng thái kiểm tra (Xanh = OK, Đỏ = MISSING/MISALIGNED)
        lên trên ảnh kết quả để người dùng dễ dàng giám sát lỗi trực quan.
        Đồng thời vẽ một bảng log hệ thống trong suốt ở vị trí trống của bo mạch.
        :param image: Ảnh đã cắt gốc.
        :param qc_results: Kết quả trả về từ hàm validate_detections.
        :return: Ảnh đã được vẽ đè trực quan trạng thái kiểm thử QC.
        """
        annotated_image = image.copy()
        h, w, c = annotated_image.shape
        
        # 1. Vẽ từng zone trên bo mạch
        for zone in qc_results.get("details", []):
            zx1, zy1, zx2, zy2 = [int(v) for v in zone["bbox"]]
            status = zone["status"]
            zone_id = zone["id"]
            class_name = zone["class_name"]
            overlap = zone.get("overlap", 0.0)

            # Chọn màu sắc cho khung zone: Xanh lá cho OK (>=90%), Đỏ cho lỗi
            color = (0, 255, 0) if status == "OK" else (0, 0, 255)
            thickness = 2 if status == "OK" else 3

            # Vẽ hình chữ nhật nét đứt/nhạt biểu thị zone tương đối
            cv2.rectangle(annotated_image, (zx1, zy1), (zx2, zy2), color, thickness)
            
            # Ghi tên zone và trạng thái lên góc zone
            label = f"{zone_id} ({class_name}): {overlap:.0%}"
            cv2.putText(annotated_image, label, (zx1, zy1 - 5),
                        cv2.FONT_HERSHEY_SIMPLEX, 0.4, color, 1, cv2.LINE_AA)

        return annotated_image
