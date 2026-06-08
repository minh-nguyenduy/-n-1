import socket
import json
import cv2
import base64
import numpy as np

class CSharpBridge:
    def __init__(self, host='127.0.0.1', port=5000):
        self.host = host
        self.port = port
        self.client = None
        self.connect()

    def connect(self):
        try:
            self.client = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
            self.client.connect((self.host, self.port))
            print("[BRIDGE] Ket noi toi C# SCADA thanh cong!")
        except:
            self.client = None
            print("[BRIDGE] Canh bao: Khong thay C# SCADA mo cong cho. Chay che do doc lap.")

    def wait_for_config(self):
        if self.client is None:
            print("[BRIDGE] Khong co ket noi C#. Su dung thong so mac dinh.")
            return "COM6", 9600, 1
            
        print("[BRIDGE] Dang doi nhan cau hinh phan cung tu C# SCADA...")
        try:
            data = self.client.recv(1024).decode('utf-8')
            config = json.loads(data.strip())
            print(f"[BRIDGE] Da nhan cau hinh tu C#: {config}")
            return config.get("ComPort"), config.get("BaudRate"), config.get("CameraIndex")
        except:
            print("[BRIDGE] Loi nhan cau hinh! Su dung thong so mac dinh.")
            return "COM6", 9600, 1

    def send_to_csharp(self, mode_type, frame, ai_data=None):
        if self.client is None:
            return
        try:
            _, buffer = cv2.imencode('.jpg', frame)
            img_base64 = base64.b64encode(buffer).decode('utf-8')
            
            payload = {
                "DataType": mode_type,
                "ImageBase64": img_base64,
                "AIData": ai_data if ai_data else {}
            }
            
            def numpy_encoder(obj):
                if isinstance(obj, (np.floating, np.float32, np.float64)):
                    return float(obj)
                if isinstance(obj, (np.integer, np.int32, np.int64)):
                    return int(obj)
                if isinstance(obj, np.ndarray):
                    return obj.tolist()
                return str(obj)
            
            json_data = json.dumps(payload, default=numpy_encoder) + "\n"
            self.client.sendall(json_data.encode('utf-8'))
        except:
            self.client = None