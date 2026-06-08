using System;
using System.Collections.Generic;

namespace DoAn1
{
    public class SocketPayload
    {
        public string DataType { get; set; }     // "LIVE" hoặc "RESULT"
        public string ImageBase64 { get; set; }   // Chuỗi mã hóa hình ảnh
        public Dictionary<string, object> AIData { get; set; } // Kết quả kiểm tra từ YOLO
    }
}