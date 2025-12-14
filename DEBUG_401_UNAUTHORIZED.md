# ?? DEBUGGING 401 UNAUTHORIZED - STEP BY STEP

## ? Problem
Getting 401 Unauthorized when posting to `/api/BaiViet/them` even with Bearer token

## ? Solution

### Step 1: Verify Token is Fresh
Your token has `"exp": 1765792259` - **CHECK IF EXPIRED**

```bash
# Go to https://jwt.io
# Paste your token there
# Check the "exp" date - if it's in the past, token is EXPIRED!
```

**Your token expires in:** Check the `exp` claim timestamp

---

### Step 2: Get a Fresh Token

**Frontend Code to Login:**
```javascript
const response = await fetch('https://localhost:7052/api/taikhoan/DangNhap', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({
    username: 'admin',
    password: 'admin123'  // Change to your admin password
  })
});

const data = await response.json();
console.log('New Token:', data.token);
localStorage.setItem('token', data.token);
```

---

### Step 3: Verify Token Format

Token should be: `Bearer eyJhbGciOiJIUzI1NiIs...`

**Check in Browser DevTools:**
1. Open Network Tab
2. Make request to `/api/BaiViet/them`
3. Look at Request Headers
4. Should see: `Authorization: Bearer eyJhbGciOiJIUzI1NiIs...`

? **If you see just token without "Bearer"** ? That's the problem!

---

### Step 4: Frontend Axios Config

**Make sure your axios instance adds Bearer:**

```javascript
// axiosClient.js
import axios from 'axios';

const axiosClient = axios.create({
  baseURL: 'https://localhost:7052/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// ? Add token to EVERY request
axiosClient.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
      console.log('?? Sending with token:', token.substring(0, 50) + '...');
    } else {
      console.warn('?? No token found in localStorage!');
    }
    return config;
  },
  (error) => {
    console.error('? Request error:', error);
    return Promise.reject(error);
  }
);

export default axiosClient;
```

---

### Step 5: Check Backend Logs

Add debugging to your BaiVietController:

```csharp
[HttpPost("them")]
[Authorize]
public IActionResult themBaiViet(CArticle x)
{
    try
    {
        // ?? DEBUG: Check all claims
        var allClaims = User.Claims.ToList();
        Console.WriteLine("=== ALL CLAIMS ===");
        foreach (var claim in allClaims)
        {
            Console.WriteLine($"{claim.Type}: {claim.Value}");
        }

        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "nameid");
        var roleClaim = User.FindFirst(ClaimTypes.Role);

        Console.WriteLine($"?? UserID: {userIdClaim?.Value}");
        Console.WriteLine($"?? Role: {roleClaim?.Value}");

        if (userIdClaim == null)
            return Unauthorized("? Không tìm th?y nameid claim");

        if (roleClaim == null)
            return Unauthorized("? Không tìm th?y role claim");

        // Rest of code...
    }
    catch (Exception ex)
    {
        return BadRequest(new { Message = "? L?i", Error = ex.Message });
    }
}
```

---

### Step 6: Test with Postman

1. **Login first:**
   ```
   POST https://localhost:7052/api/taikhoan/DangNhap
   Content-Type: application/json
   
   {
     "username": "admin",
     "password": "admin123"
   }
   ```

2. **Copy token from response**

3. **Add Article:**
   ```
   POST https://localhost:7052/api/BaiViet/them
   Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
   Content-Type: application/json
   
   {
     "title": "Test",
     "summary": "Test",
     "content": "Test",
     "categoryId": 1
   }
   ```

---

## ?? Most Likely Cause

### **Your Token is EXPIRED!** ?

Token was created: `iat: 1765705859` (Jan 15, 2056)
Token expires: `exp: 1765792259` (24 hours later)

**If current time > exp time ? Token is invalid!**

---

## ? Quick Fix: Get Fresh Token

```bash
# 1. Open Browser Console
# 2. Run:
fetch('https://localhost:7052/api/taikhoan/DangNhap', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ username: 'admin', password: 'admin123' })
}).then(r => r.json()).then(d => console.log(d.token))

# 3. Copy the new token
# 4. Try your request again
```

---

## ?? Checklist

- [ ] Token is fresh (check `exp` date at jwt.io)
- [ ] Token starts with `Bearer ` in Authorization header
- [ ] User role is `"Admin"` or `"Editor"`
- [ ] Backend role check matches token role
- [ ] CORS is enabled for your frontend origin
- [ ] Content-Type is `application/json`

---

## ?? Still Having Issues?

Add this to your frontend request:

```javascript
try {
  const token = localStorage.getItem('token');
  console.log('Token:', token);
  
  const response = await axiosClient.post('/BaiViet/them', {
    title: 'Test',
    summary: 'Test',
    content: 'Test',
    categoryId: 1
  });
  
  console.log('Success:', response.data);
} catch (error) {
  console.error('Status:', error.response?.status);
  console.error('Headers:', error.response?.headers);
  console.error('Data:', error.response?.data);
}
```

This will tell you exactly what's wrong!
