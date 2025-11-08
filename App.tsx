import React, { useEffect, useState } from "react";
import { BrowserRouter as Router, Routes, Route, Navigate } from "react-router-dom";
import { onAuthStateChanged, User } from "firebase/auth";
import { auth } from "./firebaseConfig";
import LoginPage from "./pages/LoginPage";
import HomePageNew from "./pages/HomePageNew";
import RegistroPage from "./pages/RegistroPage";
import ListadoPage from "./pages/ListadoPage";
import MagicLinkPage from "./pages/MagicLinkPage";


export default function App() {
  const [user, setUser] = useState<User | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const unsubscribe = onAuthStateChanged(auth, (currentUser) => {
      setUser(currentUser);
      setLoading(false);
    });
    return unsubscribe;
  }, []);

  if (loading) {
    return (
      <div
        style={{
          display: "flex",
          justifyContent: "center",
          alignItems: "center",
          height: "100vh",
          background: "linear-gradient(135deg, #0f2027, #203a43, #2c5364)",
          color: "#fff",
          fontFamily: "Segoe UI, sans-serif",
          fontSize: 20,
        }}
      >
        <div style={{ textAlign: "center" }}>
          <div style={{
            width: "50px",
            height: "50px",
            border: "4px solid rgba(255, 255, 255, 0.1)",
            borderTop: "4px solid #00d4ff",
            borderRadius: "50%",
            animation: "spin 1s linear infinite",
            margin: "0 auto 20px"
          }}></div>
          Cargando...
        </div>
      </div>
    );
  }

  return (
    <Router>
      <Routes>
        <Route path="/magic/:token" element={<MagicLinkPage />} />
        <Route path="/" element={user ? <Navigate to="/home" replace /> : <LoginPage />} />
        <Route path="/home" element={user ? <HomePageNew user={user} /> : <Navigate to="/" replace />} />
        <Route path="/registro" element={user ? <RegistroPage user={user} /> : <Navigate to="/" replace />} />
        <Route path="/listado" element={user ? <ListadoPage user={user} /> : <Navigate to="/" replace />} />
      </Routes>
    </Router>
  );
}
