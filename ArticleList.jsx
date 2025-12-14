import React, { useState, useEffect } from "react";
import axios from "axios";
import EditArticle from "./EditArticle";
import "./ArticleList.css";

const API_URL = "http://localhost:7052";

export default function ArticleList() {
  const [articles, setArticles] = useState([]);
  const [loading, setLoading] = useState(true);
  const [selectedArticle, setSelectedArticle] = useState(null);
  const [showEditModal, setShowEditModal] = useState(false);
  const [token, setToken] = useState("");

  useEffect(() => {
    const savedToken = localStorage.getItem("token");
    setToken(savedToken || "");
    fetchArticles();
  }, []);

  const fetchArticles = async () => {
    try {
      setLoading(true);
      const response = await axios.get(`${API_URL}/api/baiviet/danhsach`);
      setArticles(response.data);
    } catch (err) {
      console.error("L?i l?y danh sách bài vi?t:", err);
      alert("? L?i l?y danh sách bài vi?t!");
    } finally {
      setLoading(false);
    }
  };

  const handleEditClick = (article) => {
    setSelectedArticle(article.articleId);
    setShowEditModal(true);
  };

  const handleDeleteClick = async (articleId) => {
    if (window.confirm("?? B?n có ch?c mu?n xóa bài vi?t này?")) {
      try {
        await axios.delete(`${API_URL}/api/baiviet/xoa/${articleId}`, {
          headers: {
            Authorization: `Bearer ${token}`,
          },
        });

        alert("? Xóa bài vi?t thành công!");
        fetchArticles(); // T?i l?i danh sách
      } catch (err) {
        console.error("L?i xóa bài vi?t:", err);
        alert("? L?i xóa bài vi?t!");
      }
    }
  };

  const handleCloseEditModal = () => {
    setShowEditModal(false);
    setSelectedArticle(null);
  };

  const handleEditSuccess = () => {
    fetchArticles(); // T?i l?i danh sách sau khi s?a
    handleCloseEditModal();
  };

  if (loading) {
    return <div className="loading">? ?ang t?i...</div>;
  }

  return (
    <div className="article-list-container">
      <h2>?? Danh Sách Bài Vi?t</h2>

      {articles.length === 0 ? (
        <div className="no-articles">Ch?a có bài vi?t nào</div>
      ) : (
        <div className="articles-table">
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Tiêu ??</th>
                <th>Tác Gi?</th>
                <th>Danh M?c</th>
                <th>Tr?ng Thái</th>
                <th>Ngày ??ng</th>
                <th>Hành ??ng</th>
              </tr>
            </thead>
            <tbody>
              {articles.map((article) => (
                <tr key={article.articleId}>
                  <td>{article.articleId}</td>
                  <td className="title-cell">
                    <strong>{article.title}</strong>
                    <p className="summary">{article.summary}</p>
                  </td>
                  <td>{article.authorName}</td>
                  <td>{article.categoryName}</td>
                  <td>
                    <span className={`status ${article.status?.toLowerCase()}`}>
                      {article.status}
                    </span>
                  </td>
                  <td>
                    {article.publicationDate
                      ? new Date(article.publicationDate).toLocaleDateString(
                          "vi-VN"
                        )
                      : "-"}
                  </td>
                  <td className="action-cell">
                    <button
                      className="btn-edit"
                      onClick={() => handleEditClick(article)}
                      title="S?a bài vi?t"
                    >
                      ?? S?a
                    </button>
                    <button
                      className="btn-delete"
                      onClick={() => handleDeleteClick(article.articleId)}
                      title="Xóa bài vi?t"
                    >
                      ??? Xóa
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {showEditModal && (
        <EditArticle
          articleId={selectedArticle}
          onClose={handleCloseEditModal}
          onSuccess={handleEditSuccess}
        />
      )}
    </div>
  );
}
