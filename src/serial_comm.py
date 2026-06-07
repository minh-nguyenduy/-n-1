import serial
import time

class SerialListener:
    def __init__(self, port="COM6", baudrate=9600):
       # initial serial
        self.port = port
        self.baudrate = baudrate
        self.ser = None
        
        try:
            self.ser = serial.Serial(port, baudrate, timeout=0.1)
            print(f"[SERIAL] Kết nối thành công tới cổng {port} (Baudrate: {baudrate})")
        except Exception as e:
            print(f"[SERIAL] Lỗi: Không thể mở cổng {port}. Chi tiết: {e}")
            raise e

    def read_signal(self):
        # read signal from serial port (only 0 or 1, ignore others)
        if self.ser is not None and self.ser.is_open:
            try:
                if self.ser.in_waiting > 0:
                    # read first byte
                    raw_data = self.ser.read().decode('utf-8', errors='ignore').strip()
                    if raw_data in ['0', '1']:
                        return raw_data
            except Exception as e:
                print(f"[SERIAL] Lỗi trong quá trình đọc dữ liệu: {e}")
        return None

    def close(self):
        if self.ser is not None and self.ser.is_open:
            self.ser.close()
            print(f"[SERIAL] Close serial port {self.port}")
