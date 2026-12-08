# 🛍️ Product Suggestion Mobile Application using Augmented Reality System for E-commerce

> แอปพลิเคชันแนะนำสินค้าสำหรับธุรกิจ E-commerce ที่ผสานเทคโนโลยี Augmented Reality (AR) โดยใช้ระบบ Computer Vision ในการตรวจจับตำแหน่งและเรนเดอร์โมเดลสินค้า 3 มิติแบบเรียลไทม์

---ห

## 📖 เกี่ยวกับโปรเจค (About The Project)

ปริญญานิพนธ์ (Thesis) นี้มุ่งเน้นการยกระดับประสบการณ์การช้อปปิ้งออนไลน์ (E-commerce) ด้วยการนำเทคโนโลยี **Augmented Reality (AR)** เข้ามาช่วยในการแนะนำและจำลองสินค้า ผู้ใช้งานสามารถดูสินค้าในรูปแบบ 3 มิติเสมือนจริงผ่านหน้าจอสมาร์ทโฟนก่อนตัดสินใจซื้อ เพื่อลดความคลาดเคลื่อนเรื่องขนาด รูปทรง และความเหมาะสมในการใช้งานจริง

### 🏗️ สถาปัตยกรรมระบบ (System Architecture)
ระบบถูกออกแบบและพัฒนาแบ่งออกเป็น 3 ส่วนหลัก ดังนี้:

1. **📱 User Result System (ระบบแสดงผลและโต้ตอบกับผู้ใช้):** พัฒนาส่วนติดต่อผู้ใช้งาน (UI/UX) บนมือถือ แสดงรายการสินค้าที่แนะนำ และแสดงผลลัพธ์ AR ร่วมกับสภาพแวดล้อมจริง
2. **👁️ Tracking System (ระบบตรวจจับและติดตามตำแหน่ง):** ใช้หลักการ Computer Vision ในการวิเคราะห์ภาพจากกล้อง ระบุจุดอ้างอิง (Marker/Feature Tracking) เพื่อหาพิกัดสำหรับวางวัตถุ
3. **🧊 3D Rendering System (ระบบประมวลผลและเรนเดอร์ภาพ 3 มิติ):** สร้างและเรนเดอร์โมเดลสินค้า 3 มิติ และการหมุนให้สอดคล้องกับพิกัดที่ได้จากระบบ Tracking

---

## 🛠️ เทคโนโลยีที่ใช้ (Tech Stack)

| ส่วนประกอบ (System Module) | เทคโนโลยี / เครื่องมือ (Technologies) |
| :--- | :--- |
| **1. User Result System** | `.NET Framework`, `Xamarin Framework` (C#) |
| **2. Tracking System** | `Computer Vision`, `EmguCV` (OpenCV wrapper for .NET) |
| **3. 3D Rendering System** | `OpenGL`, `GLUT` (OpenGL Utility Toolkit) |

---

## ✨ ฟีเจอร์หลัก (Key Features)

* **Product Suggestion:** ระบบแนะนำสินค้าในรูปแบบ E-commerce
* **Real-time AR Tracking:** ตรวจจับพื้นที่และคำนวณตำแหน่งการวางสินค้าแบบเรียลไทม์ด้วย EmguCV
* **Modele 3D Preview:** แสดงผลโมเดลสินค้า 3 มิติผ่าน OpenGL และ GLUT

---

## 📂 โครงสร้างโปรเจค (Project Structure)

```text
AR-Ecommerce-Thesis/
├── 1-UserResultSystem/         # โค้ดส่วน Mobile App (Xamarin & .NET Framework)
├── 2-TrackingSystem/           # โค้ดส่วน Computer Vision & Image Processing (EmguCV)
├── 3-3DRenderingSystem/        # โค้ดส่วน Graphics & 3D Models (OpenGL & GLUT)
└── README.md                   # เอกสารแนะนำโปรเจค
```

---

## 🚀 การติดตั้งและเริ่มต้นใช้งาน (Getting Started)

### สิ่งที่ต้องเตรียม (Prerequisites)
* **IDE:** Visual Studio (รองรับการพัฒนา .NET และ Xamarin)
* **SDKs & Libraries:**
  * .NET Framework
  * Xamarin SDK (Android / iOS)
  * EmguCV Library
  * OpenGL & GLUT Libraries

### ขั้นตอนการติดตั้ง
1. **Download Source Code โปรเจคนี้ลงเครื่องของคุณ:**
   ```
    https://drive.google.com/drive/folders/1a58pngatB1NUPmSc_M6MNUfC8fFAsqUr?usp=sharing  
   ``` 
2. **เปิดไฟล์ Solution (`.sln`)** ใน ARLABCODE1.7.5 ด้วยโปรแกรม Visual Studio
3. **ตรวจสอบ Dependencies:** ทำการ Restore NuGet Packages สำหรับ `Xamarin` และ `EmguCV` รวมถึงตั้งค่า Path ของ `OpenGL / GLUT` ให้เรียบร้อย
4. **Build และ Run:** เลือกอุปกรณ์เป้าหมาย (Emulator หรือสมาร์ทโฟนจริง) แล้วกด Run เพื่อเริ่มใช้งานแอปพลิเคชัน

---

## 📸 ภาพตัวอย่างการทำงาน (Screenshots / Demo)

| หน้าจอแนะนำสินค้า (User Result) | การตรวจจับตำแหน่ง (Tracking) | การเรนเดอร์สินค้า 3 มิติ (3D AR) |
| :---: | :---: | :---: |
| ![UI Screenshot](https://drive.google.com/file/d/1wvLiaOmQ6mkun_1LSY_-AzDMinhNd9FG/view?usp=sharing) | ![Tracking Screenshot](https://drive.google.com/file/d/1f-MwHH4K7f228gcym0NoZrD434GOkWbm/view?usp=sharing) | ![3D Render Screenshot](https://drive.google.com/file/d/1uhJjUV5-dKm6M4u9j8qQq-9w5NRod3Xc/view?usp=sharing) |

---

## 👨‍💻 ผู้จัดทำ (Authors)

* **[Tinnakorn-Pornsontisakul]** - *ผู้พัฒนาโปรเจค 1* - 
* **[Got-Chaiwat]** - *ผู้พัฒนาโปรเจค 2* - 
* **[Panithan-Deesamer]** - *ผู้พัฒนาโปรเจค 3* - [GitHub](https://github.com/PD-Mek)

---

## 📄 ข้อมูลทางวิชาการ (Academic Info)
โปรเจคนี้เป็นส่วนหนึ่งของวิชาปริญญานิพนธ์ (Thesis) 
สาขาวิชา [Computer_Engineering] คณะ [Engineering] มหาวิทยาลัย [Srinakharinwirot_University]
