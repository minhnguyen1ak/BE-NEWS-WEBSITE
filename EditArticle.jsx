import React, { useState, useEffect } from "react";
import axios from "axios";
import "./EditArticle.css";

const API_URL = "http://localhost:7052";

export default function EditArticle({ articleId, onClose, onSuccess }) {
  const [form, setForm] = useState({
    articleId: articleId || 0,
    title: "",
    summary: "",
    content: "",
    categoryId: 1,
    sourceId: null,
  });

  const [loading, setLoading] = useState(false);
  const [categories, setCategories] = useState([]);
  const [token, setToken] = useState("");
  const [error, setError] = useState("");

  useEffect(() => {
    const savedToken = localStorage.getItem("token");
    setToken(savedToken || "");
    fetchCategories();
    
    if (articleId) {
      fetchArticleDetail();
    }
  }, [articleId]);

  const fetchCategories = async () => {
    try {
      const response = await axios.get(`${API_URL}/api/danhmuc`);
      setCategories(response.data);
    } catch (err) {
      console.error("L?i l?y danh m?c:", err);
    }
  };

  const fetchArticleDetail = async () => {
    try {
      // L?y danh sách bài vi?t ?? tìm bài c?n s?a
      const response = await axios.get(`${API_URL}/api/baiviet/danhsach`);
      const article = response.data.find((a) => a.articleId === articleId);
      
      if (article) {
        setForm({
          articleId: article.articleId,
          title: article.title || "",
          summary: article.summary || "",
          content: article.content || "",
          categoryId: article.categoryId || 1,
          sourceId: article.sourceId || null,
        });
      }
    } catch (err) {
      console.error("L?i l?y thông tin bài vi?t:", err);
      setError("Không th? l?y thông tin bài vi?t");
    }
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setForm({
      ...form,
      [name]: name === "categoryId" || name === "sourceId" 
        ? (value ? parseInt(value) : null)
        : value,
    });
    setError("");
  };

  const handleSubmit = async () => {
    if (!token) {
      setError("Vui lòng ??ng nh?p tr??c!");
      return;
    }

    if (!form.title || !form.summary || !form.content) {
      setError("?? Vui lòng nh?p ??y ?? thông tin");
      return;
    }

    if (!form.categoryId) {
      setError("?? Vui lòng ch?n danh m?c");
      return;
    }

    setLoading(true);
    setError("");

    try {
      const payload = {
        articleId: form.articleId,
        title: form.title,
        summary: form.summary,
        content: form.content,
        categoryId: form.categoryId,
        sourceId: form.sourceId,
      };

      console.log("?? G?i request s?a bài vi?t:", payload);

      await axios.put(`${API_URL}/api/baiviet/sua`, payload, {
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`,
        },
      });

      alert("? S?a bài vi?t thành công!");
      
      // G?i callback ?? c?p nh?t danh sách
      if (onSuccess) {
        onSuccess();
      }

      // ?óng modal n?u có
      if (onClose) {
        onClose();
      }
    } catch (err) {
      console.error("? L?i:", err);
      const errorMsg =
        err.response?.data?.message ||
        err.response?.data ||
        err.message ||
        "S?a bài vi?t th?t b?i!";
      setError(`? L?i: ${JSON.stringify(errorMsg)}`);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="edit-article-container">
      <div className="edit-article-modal">
        <div className="edit-article-header">
          <h2>?? S?a Bài Vi?t</h2>
          {onClose && (
            <button className="close-btn" onClick={onClose}>
              ?
            </button>
          )}
        </div>

        {error && <div className="error-message">{error}</div>}

        <div className="edit-article-form">
          <div className="form-group">
            <label>Tiêu ?? bài vi?t *</label>
            <input
              type="text"
              name="title"
              value={form.title}
              onChange={handleChange}
              placeholder="Nh?p tiêu ??..."
              disabled={loading}
            />
          </div>

          <div className="form-group">
            <label>Tóm t?t *</label>
            <textarea
              name="summary"
              value={form.summary}
              onChange={handleChange}
              placeholder="Nh?p tóm t?t..."
              rows="3"
              disabled={loading}
            />
          </div>

          <div className="form-group">
            <label>N?i dung *</label>
            <textarea
              name="content"
              value={form.content}
              onChange={handleChange}
              placeholder="Nh?p n?i dung..."
              rows="8"
              disabled={loading}
            />
          </div>

          <div className="form-row">
            <div className="form-group">
              <label>Danh m?c *</label>
              <select
                name="categoryId"
                value={form.categoryId}
                onChange={handleChange}
                disabled={loading}
              >
                <option value="">-- Ch?n danh m?c --</option>
                {categories.map((cat) => (
                  <option key={cat.categoryId} value={cat.categoryId}>
                    {cat.name}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group">
              <label>Ngu?n (ID)</label>
              <input
                type="number"
                name="sourceId"
                value={form.sourceId || ""}
                onChange={handleChange}
                placeholder="ID ngu?n (optional)"
                disabled={loading}
              />
            </div>
          </div>

          <div className="form-actions">
            <button
              className="btn-save"
              onClick={handleSubmit}
              disabled={loading}
            >
              {loading ? "? ?ang x? lý..." : "?? L?u Thay ??i"}
            </button>
            {onClose && (
              <button
                className="btn-cancel"
                onClick={onClose}
                disabled={loading}
              >
                ? H?y
              </button>
            )}
          </div>
        </div>
      </div>
    </div>
  );
}
