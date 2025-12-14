# ?? API TIN T?C - BaiVietController Documentation

## ?? Phân Quy?n

| Role | Xem Danh Sách | Thêm Bài | Duy?t Bài | S?a Bài | Xóa Bài |
|------|---|---|---|---|---|
| **Reader** (??c Gi?) | ? | ? | ? | ? | ? |
| **Author** (Editor) | ? | ? | ? | ? | ? |
| **Manager** (Admin) | ? | ? | ? | ? | ? |

---

## ?? API Endpoints

### 1?? L?y Danh Sách Bài Vi?t (Công Khai)
```
GET /api/baiviet/danhsach
Authorization: (Không b?t bu?c)

Response:
{
  "message": "? L?y danh sách bài vi?t thành công",
  "total": 5,
  "articles": [
    {
      "articleId": 1,
      "title": "Tin t?c m?i nh?t",
      "summary": "Tóm t?t bài vi?t",
      "publicationDate": "2024-01-15T10:30:00",
      "creationDate": "2024-01-15T09:00:00",
      "authorName": "John Doe",
      "categoryName": "Công Ngh?",
      "status": "DaDuyet",
      "authorId": 2
    }
  ]
}
```

---

### 2?? L?y 5 Bài Vi?t M?i Nh?t (Ch? Bài ?ã Duy?t)
```
GET /api/baiviet/MoiNhat
Authorization: (Không b?t bu?c)

Response:
{
  "message": "? L?y bài vi?t m?i nh?t thành công",
  "total": 5,
  "articles": [
    {
      "articleId": 5,
      "title": "Tin t?c m?i nh?t",
      "summary": "Tóm t?t",
      "content": "N?i dung ??y ??...",
      "publicationDate": "2024-01-15T10:30:00",
      "authorName": "John Doe",
      "categoryName": "Công Ngh?",
      "status": "DaDuyet"
    }
  ]
}
```

---

### 3?? Thêm Bài Vi?t (Ch? Author & Manager)
```
POST /api/baiviet/them
Authorization: Bearer {token}
Content-Type: application/json

Request Body:
{
  "title": "Tiêu ?? bài vi?t",
  "summary": "Tóm t?t bài vi?t",
  "content": "N?i dung chi ti?t bài vi?t",
  "categoryId": 1,
  "sourceId": null
}

Response (Success):
{
  "message": "? Bài vi?t ?ã ???c thêm thành công!",
  "detail": "Bài vi?t ?ang ch? Admin duy?t ?? hi?n th? trên trang ch?.",
  "articleId": 10,
  "status": "ChoDuyet"
}

Response (Error - Không có quy?n):
{
  "message": "? B?n không có quy?n thêm bài vi?t!",
  "detail": "Ch? Editor và Admin m?i có th? thêm bài vi?t.",
  "yourRole": "Reader"
}
```

---

### 4?? Duy?t Bài Vi?t (Ch? Manager)
```
POST /api/baiviet/DuyetBai/{id}
Authorization: Bearer {token}

Response (Success):
{
  "message": "? Duy?t bài thành công!",
  "detail": "Bài vi?t s? hi?n th? trên trang ch? ngay bây gi?.",
  "articleId": 10,
  "status": "DaDuyet"
}

Response (Error - Không có quy?n):
{
  "message": "? B?n không có quy?n duy?t bài vi?t!",
  "detail": "Ch? Admin m?i có th? duy?t bài vi?t.",
  "yourRole": "Author"
}
```

---

### 5?? C?p Nh?t Bài Vi?t (Ch? Manager)
```
PUT /api/baiviet/sua/{id}
Authorization: Bearer {token}
Content-Type: application/json

Request Body:
{
  "title": "Tiêu ?? c?p nh?t",
  "summary": "Tóm t?t c?p nh?t",
  "content": "N?i dung c?p nh?t",
  "categoryId": 2,
  "sourceId": null
}

Response (Success):
{
  "message": "? C?p nh?t bài vi?t thành công!",
  "articleId": 10
}

Response (Error - Không có quy?n):
{
  "message": "? B?n không có quy?n s?a bài vi?t!",
  "detail": "Ch? Admin m?i có th? s?a bài vi?t.",
  "yourRole": "Author"
}
```

---

### 6?? Xóa Bài Vi?t (Ch? Manager)
```
DELETE /api/baiviet/xoa/{id}
Authorization: Bearer {token}

Response (Success):
{
  "message": "? Xóa bài vi?t thành công!",
  "articleId": 10
}

Response (Error - Không có quy?n):
{
  "message": "? B?n không có quy?n xóa bài vi?t!",
  "detail": "Ch? Admin m?i có th? xóa bài vi?t.",
  "yourRole": "Author"
}
```

---

### 7?? Xem Bài Vi?t Công Khai (Ch? Bài ?ã Duy?t)
```
GET /api/baiviet/xem-bai
Authorization: (Không b?t bu?c)

Response:
{
  "message": "? L?y danh sách bài vi?t thành công",
  "total": 3,
  "articles": [
    {
      "id": 5,
      "tieuDe": "Tin t?c m?i nh?t",
      "moTaNgan": "Tóm t?t bài vi?t",
      "bai": "N?i dung ??y ??...",
      "ngayDang": "2024-01-15T10:30:00",
      "tacGia": "John Doe",
      "tenDanhMuc": "Công Ngh?",
      "status": "DaDuyet"
    }
  ]
}
```

---

### 8?? Tìm Ki?m Bài Vi?t (Ch? Bài ?ã Duy?t)
```
GET /api/baiviet/tim-kiem?tuKhoa=công ngh?
Authorization: (Không b?t bu?c)

Response (Success):
{
  "message": "? Tìm ki?m thành công",
  "total": 2,
  "searchKeyword": "công ngh?",
  "articles": [
    {
      "articleId": 5,
      "title": "Tin t?c công ngh? m?i",
      "summary": "Tóm t?t",
      "content": "N?i dung...",
      "publicationDate": "2024-01-15T10:30:00",
      "categoryName": "Công Ngh?",
      "authorName": "John Doe",
      "status": "DaDuyet"
    }
  ]
}

Response (No Results):
{
  "message": "?? Không tìm th?y bài vi?t nào phù h?p.",
  "total": 0,
  "articles": []
}
```

---

## ?? Gi?i Thích Status

| Status | Ý Ngh?a | Hi?n Th? |
|--------|---------|---------|
| **ChoDuyet** | Ch? Admin duy?t | ? Không hi?n th? |
| **DaDuyet** | ?ã duy?t | ? Hi?n th? công khai |

---

## ?? Test V?i Postman

### 1. ??ng Nh?p Admin
```
POST http://localhost:7052/api/taikhoan/DangNhap
Content-Type: application/json

{
  "username": "admin",
  "password": "admin123"
}
```

### 2. Thêm Bài Vi?t (V?i Token)
```
POST http://localhost:7052/api/baiviet/them
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
Content-Type: application/json

{
  "title": "Bài vi?t test",
  "summary": "Tóm t?t test",
  "content": "N?i dung test",
  "categoryId": 1,
  "sourceId": null
}
```

### 3. Duy?t Bài
```
POST http://localhost:7052/api/baiviet/DuyetBai/1
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

### 4. Xem Danh Sách (Công Khai)
```
GET http://localhost:7052/api/baiviet/danhsach
```

---

## ? Quy T?c Validation

### Thêm/S?a Bài Vi?t:
- ? Tiêu ?? **không ???c ?? tr?ng**
- ? Tóm t?t **không ???c ?? tr?ng**
- ? N?i dung **không ???c ?? tr?ng**
- ? Danh m?c **ph?i t?n t?i**

### L?i Ph? Bi?n:
```json
{
  "message": "? Tiêu ?? bài vi?t không ???c ?? tr?ng."
}
```

---

## ?? L?u Ý

1. **M?i endpoint ??u có xác th?c**: Các endpoint thay ??i d? li?u yêu c?u token JWT
2. **Role "Author"**: Không th? s?a ho?c xóa bài, ch? có th? thêm
3. **Role "Manager"**: Có toàn quy?n
4. **Bài vi?t m?i**: M?c ??nh status = "ChoDuyet"
5. **Tìm ki?m**: Ch? tìm bài ?ã duy?t (Status = "DaDuyet")
