import React, { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { signOut } from "firebase/auth";
import { auth } from "../firebaseConfig";
import "../styles/Navbar.css";

interface NavbarProps {
  user: any;
}

export default function Navbar({ user }: NavbarProps) {
  const navigate = useNavigate();
  const [menuOpen, setMenuOpen] = useState(false);

  const handleLogout = async () => {
    try {
      await signOut(auth);
      navigate("/");
    } catch (error) {
      console.error("Error al cerrar sesión:", error);
    }
  };

  const toggleMenu = () => {
    setMenuOpen(!menuOpen);
  };

  const closeMenu = () => {
    setMenuOpen(false);
  };

  return (
    <nav className="navbar">
      <div className="navbar-container">
        <Link to="/home" className="navbar-logo" onClick={closeMenu}>
          🏍️ L.A.M.A Medellín
        </Link>

        <div className="menu-icon" onClick={toggleMenu}>
          <div className={menuOpen ? "hamburger active" : "hamburger"}>
            <span></span>
            <span></span>
            <span></span>
          </div>
        </div>

        <ul className={menuOpen ? "nav-menu active" : "nav-menu"}>
          <li className="nav-item">
            <Link to="/home" className="nav-link" onClick={closeMenu}>
              Inicio
            </Link>
          </li>
          <li className="nav-item">
            <Link to="/registro" className="nav-link" onClick={closeMenu}>
              Registro
            </Link>
          </li>
          <li className="nav-item">
            <Link to="/listado" className="nav-link" onClick={closeMenu}>
              Listado
            </Link>
          </li>
          <li className="nav-item nav-user">
            <span className="user-email">{user?.email}</span>
          </li>
          <li className="nav-item">
            <button className="logout-btn" onClick={handleLogout}>
              Cerrar Sesión
            </button>
          </li>
        </ul>
      </div>
    </nav>
  );
}
