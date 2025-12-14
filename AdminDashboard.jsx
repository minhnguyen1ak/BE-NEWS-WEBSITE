import React, { useState, useEffect } from "react";
import CategoryManager from "./CategoryManager";
import SourceManager from "./SourceManager";
import AddArticle from "./AddArticle";
import ArticleList from "./ArticleList";
import AdminUsers from "./AdminUsers";
import RoleGuard from "./RoleGuard";
import "./AdminDashboard.css";

export default function AdminDashboard() {
  const [activeTab, setActiveTab] = useState("articles");
  const [userRole, setUserRole] = useState("");

  useEffect(() => {
    const userInfo = JSON.parse(localStorage.getItem("userInfo") || "{}");
    setUserRole(userInfo.role || "");
  }, []);

  // Tabs d?a trên role
  const getTabs = () => {
    const baseTabs = [
      { id: "articles", label: "?? Bài Vi?t", icon: "??", roles: ["Author", "Manager"] },
    ];

    if (userRole === "Manager") {
      // Admin có t?t c? quy?n
      return [
        { id: "articles", label: "?? Duy?t Bài", icon: "?", roles: ["Manager"] },
        { id: "add-article", label: "? Thêm Bài Vi?t", icon: "??", roles: ["Manager"] },
        { id: "categories", label: "?? Danh M?c", icon: "???", roles: ["Manager"] },
        { id: "sources", label: "?? Ngu?n Tin", icon: "??", roles: ["Manager"] },
        { id: "users", label: "?? Qu?n Lý Tài Kho?n", icon: "??", roles: ["Manager"] },
      ];
    } else if (userRole === "Author") {
      // Editor có th? thêm và xem bài c?a mình
      return [
        { id: "articles", label: "?? Bài Vi?t C?a Tôi", icon: "??", roles: ["Author"] },
        { id: "add-article", label: "? Thêm Bài Vi?t", icon: "??", roles: ["Author"] },
      ];
    }

    return [];
  };

  const tabs = getTabs();
  const visibleTabs = tabs.filter((tab) => tab.roles.includes(userRole));

  return (
    <RoleGuard allowedRoles={["Author", "Manager"]}>
      <div className="admin-dashboard">
        <div className="admin-sidebar">
          <div className="admin-logo">
            <h1>?? Qu?n Lý N?i Dung</h1>
            <p className="user-role">Role: <strong>{userRole}</strong></p>
          </div>

          <nav className="admin-nav">
            {visibleTabs.map((tab) => (
              <button
                key={tab.id}
                className={`nav-item ${activeTab === tab.id ? "active" : ""}`}
                onClick={() => setActiveTab(tab.id)}
              >
                <span className="nav-icon">{tab.icon}</span>
                <span className="nav-label">{tab.label}</span>
              </button>
            ))}
          </nav>

          <div className="admin-footer">
            <p>?? {userRole === "Manager" ? "Qu?n Tr? Viên" : "Tác Gi?"}</p>
            <small>v1.0</small>
          </div>
        </div>

        <div className="admin-content">
          <div className="admin-header">
            <h2>
              {visibleTabs.find((t) => t.id === activeTab)?.icon}{" "}
              {visibleTabs.find((t) => t.id === activeTab)?.label}
            </h2>
            <div className="admin-user-info">
              <span className="user-greeting">
                Xin chào, <strong>{userRole}</strong>!
              </span>
              <button
                className="btn-logout"
                onClick={() => {
                  localStorage.removeItem("token");
                  localStorage.removeItem("userInfo");
                  window.location.href = "/login";
                }}
              >
                ?? ??ng Xu?t
              </button>
            </div>
          </div>

          <div className="admin-main">
            {/* Articles */}
            {activeTab === "articles" && <ArticleList />}

            {/* Add Article */}
            {activeTab === "add-article" && (
              <AddArticle
                onSuccess={() => {
                  setActiveTab("articles");
                }}
              />
            )}

            {/* Categories - Manager only */}
            {activeTab === "categories" && userRole === "Manager" && (
              <CategoryManager />
            )}

            {/* Sources - Manager only */}
            {activeTab === "sources" && userRole === "Manager" && (
              <SourceManager />
            )}

            {/* Users - Manager only */}
            {activeTab === "users" && userRole === "Manager" && (
              <AdminUsers />
            )}
          </div>
        </div>
      </div>
    </RoleGuard>
  );
}
