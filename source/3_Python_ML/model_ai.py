from flask import Flask, jsonify, request
from flask_cors import CORS
import pyodbc
import pandas as pd
import numpy as np
from sklearn.neighbors import KNeighborsClassifier
from sklearn.linear_model import LogisticRegression
import warnings

# Tắt các cảnh báo không cần thiết của thư viện
warnings.filterwarnings('ignore')

app = Flask(__name__)
CORS(app)

# --- BIẾN TOÀN CỤC LƯU CẤU HÌNH AI ---
AI_CONFIG = {
    "k_neighbors": 3,
    "jam_threshold": 10.0
}

# --- CẤU HÌNH SQL ---
DB_DRIVER = '{ODBC Driver 17 for SQL Server}'
DB_SERVER = r'.\SQLEXPRESS'
DB_DATABASE = 'DigitalTwinDB'

def get_db_connection():
    conn_str = f"DRIVER={DB_DRIVER};SERVER={DB_SERVER};DATABASE={DB_DATABASE};Trusted_Connection=yes;"
    return pyodbc.connect(conn_str)

# ==========================================
# 1. API TRẠNG THÁI (CHO TAB AI CONFIG)
# ==========================================
@app.route('/status', methods=['GET'])
def get_status():
    try:
        conn = get_db_connection()
        conn.close()
        return jsonify({"status": "online", "message": "Python ML Engine is ready!"}), 200
    except Exception as e:
        return jsonify({"status": "error", "error": str(e)}), 500

# ==========================================
# 2. API DỰ ĐOÁN & PHÂN TÍCH (CHO C# GỌI)
# ==========================================
@app.route('/predict', methods=['GET'])
def get_prediction():
    try:
        conn = get_db_connection()
        
        # 1. Kéo 50 sản phẩm gần nhất (Sắp xếp theo chiều Thời gian tăng dần để tính Delta T)
        query = """
            SELECT * FROM (
                SELECT TOP 50 Id, Timestamp, Classification 
                FROM ProductionLogs 
                ORDER BY Timestamp DESC
            ) sub 
            ORDER BY Timestamp ASC
        """
        df = pd.read_sql(query, conn)
        conn.close()

        # 2. NẾU CHƯA ĐỦ DỮ LIỆU ĐỂ HỌC (Cần ít nhất 5 SP)
        if len(df) < 5:
            return jsonify({
                "predicted": 0,
                "ai_status": "normal",
                "ai_message": f"Đang thu thập thêm dữ liệu để AI học... ({len(df)}/5 SP)"
            }), 200

        # 3. TIỀN XỬ LÝ DỮ LIỆU: TÍNH NHỊP ĐỘ (DELTA T)
        df['Timestamp'] = pd.to_datetime(df['Timestamp'])
        # Hàm diff() lấy dòng hiện tại trừ dòng trước đó
        df['Delta_T'] = df['Timestamp'].diff().dt.total_seconds()
        df = df.dropna() # Bỏ dòng đầu tiên vì không có dữ liệu để trừ

        # 4. GÁN NHÃN ĐỂ DẠY AI (BOOTSTRAPPING)
        # Vì hệ thống thực tế chạy quá tốt sẽ không có lỗi, ta cần gán nhãn mồi để máy học
        def label_knn(t):
            if t < 1.0: return 2   # Nhiễu / Dính phôi
            elif t > AI_CONFIG["jam_threshold"]: return 1 # Kẹt phôi
            else: return 0         # Bình thường
        
        df['KNN_Label'] = df['Delta_T'].apply(label_knn)
        # Nhãn Logistic: 1 = Bình thường, 0 = Có vấn đề
        df['LR_Label'] = df['KNN_Label'].apply(lambda x: 1 if x == 0 else 0)

        X = df[['Delta_T']].values

        # 5. KHỞI TẠO VÀ TRAIN MÔ HÌNH
        knn = KNeighborsClassifier(n_neighbors=AI_CONFIG["k_neighbors"])
        lr = LogisticRegression()

        # [Mẹo kỹ thuật]: Chèn thêm 3 dữ liệu giả lập vào bộ Train để chống lỗi 
        # trường hợp băng tải chạy hoàn hảo 100%, AI chỉ thấy 1 nhãn Bình thường sẽ bị crash.
        X_synthetic = np.array([[0.5], [4.0],[15.0]])
        y_knn_synthetic = np.array([2, 0, 1])
        y_lr_synthetic = np.array([0, 1, 0])
        
        X_train = np.vstack((X, X_synthetic))
        y_knn_train = np.concatenate((df['KNN_Label'].values, y_knn_synthetic))
        y_lr_train = np.concatenate((df['LR_Label'].values, y_lr_synthetic))

        knn.fit(X_train, y_knn_train)
        lr.fit(X_train, y_lr_train)

        # 6. DỰ ĐOÁN DỰA TRÊN TRUNG BÌNH 5 SẢN PHẨM GẦN NHẤT (Làm mượt)
        # Lấy 5 giá trị Delta T gần nhất, tính trung bình
        recent_delta_mean = df.tail(5)['Delta_T'].mean()
        latest_delta_t = np.array([[recent_delta_mean]])
        
        # Suy luận KNN
        knn_pred = knn.predict(latest_delta_t)[0]
        # Suy luận Logistic (Lấy xác suất của nhãn 1 - Ổn định)
        lr_prob = lr.predict_proba(latest_delta_t)[0][1] 

        # 7. XUẤT KẾT QUẢ ĐỂ HIỂN THỊ LÊN REACT
        ai_status = "normal"
        if knn_pred == 1:
            ai_status = "warning"
            ai_message = f" AI Cảnh báo: Nguy cơ KẸT PHÔI! (Trễ: {latest_delta_t[0][0]:.1f} giây)"
        elif knn_pred == 2:
            ai_status = "warning"
            ai_message = f" AI Cảnh báo: Sản phẩm DÍNH NHAU hoặc NHIỄU CẢM BIẾN! (Chớp: {latest_delta_t[0][0]:.1f} giây)"
        else:
            ai_message = f" Hệ thống ổn định. Nhịp độ phôi lý tưởng: {latest_delta_t[0][0]:.1f} giây/sản phẩm."

        # Logistic Regression: Dự đoán năng suất
        # Giả sử tốc độ thiết kế lớn nhất là 20 sản phẩm/phút. 
        # Năng suất thực tế = 20 * Xác suất ổn định
        predicted_rate = int(lr_prob * 20)

        return jsonify({
            "predicted": predicted_rate,
            "ai_status": ai_status,
            "ai_message": ai_message
        }), 200

    except Exception as e:
        print("Lỗi AI Engine:", str(e))
        return jsonify({"error": str(e)}), 500

# ==========================================
# API NHẬN CẤU HÌNH TỪ REACTJS
# ==========================================
@app.route('/update_config', methods=['POST'])
def update_config():
    try:
        data = request.json
        # Cập nhật biến toàn cục
        AI_CONFIG["k_neighbors"] = int(data.get("k_neighbors", 3))
        AI_CONFIG["jam_threshold"] = float(data.get("jam_threshold", 10.0))
        
        print(f"🔄 Đã cập nhật cấu hình AI: K={AI_CONFIG['k_neighbors']}, Ngưỡng kẹt={AI_CONFIG['jam_threshold']}s")
        return jsonify({"message": "Thành công"}), 200
    except Exception as e:
        return jsonify({"error": str(e)}), 500
    

if __name__ == '__main__':
    print("==================================================")
    print(" 🧠 PYTHON ML ENGINE DA KHOI DONG TAI PORT 5000")
    print("==================================================")
    app.run(host='0.0.0.0', port=5000, debug=True)