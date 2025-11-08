import React from "react";
import Navbar from "../components/Navbar";
import { Link } from "react-router-dom";
import "../styles/HomePageNew.css";

interface HomePageNewProps {
  user: any;
}

export default function HomePageNew({ user }: HomePageNewProps) {
  return (
    <div className="home-page">
      <Navbar user={user} />
      
      <div className="hero-section">
        <div className="hero-content">
          <h1 className="hero-title">🏍️ L.A.M.A Medellín</h1>
          <p className="hero-subtitle">
            Sistema de Gestión de Miembros
          </p>
          <p className="hero-description">
            Administra de manera eficiente la información de todos los miembros del club,
            sus motos, documentación y datos de contacto en un solo lugar.
          </p>
          <div className="hero-buttons">
            <Link to="/registro" className="btn-primary">
              Registrar Nuevo Miembro
            </Link>
            <Link to="/listado" className="btn-secondary">
              Ver Listado
            </Link>
          </div>
        </div>
      </div>

      <div className="features-section">
        <div className="container">
          <h2 className="section-title">Características del Sistema</h2>
          <div className="features-grid">
            <div className="feature-card">
              <div className="feature-icon">📝</div>
              <h3>Registro Completo</h3>
              <p>
                Captura toda la información importante: datos personales,
                información de la moto, documentación y contacto de emergencia.
              </p>
            </div>

            <div className="feature-card">
              <div className="feature-icon">📊</div>
              <h3>Listado y Filtros</h3>
              <p>
                Visualiza todos los miembros con opciones de búsqueda y
                filtrado avanzado por cualquier campo.
              </p>
            </div>

            <div className="feature-card">
              <div className="feature-icon">📄</div>
              <h3>Exportar PDF</h3>
              <p>
                Genera reportes profesionales en PDF con la información
                de los miembros para impresión o archivo.
              </p>
            </div>

            <div className="feature-card">
              <div className="feature-icon">📥</div>
              <h3>Importar Datos</h3>
              <p>
                Carga información masiva desde archivos CSV o JSON
                de forma rápida y sencilla.
              </p>
            </div>

            <div className="feature-card">
              <div className="feature-icon">🔗</div>
              <h3>Links Mágicos</h3>
              <p>
                Genera enlaces seguros para que los miembros puedan
                actualizar su propia información.
              </p>
            </div>

            <div className="feature-card">
              <div className="feature-icon">🔒</div>
              <h3>Seguridad</h3>
              <p>
                Autenticación con Google y control de acceso por usuario
                para proteger la información.
              </p>
            </div>
          </div>
        </div>
      </div>

      <div className="stats-section">
        <div className="container">
          <h2 className="section-title">Gestión Profesional</h2>
          <div className="stats-grid">
            <div className="stat-card">
              <div className="stat-number">100%</div>
              <div className="stat-label">Responsive</div>
            </div>
            <div className="stat-card">
              <div className="stat-number">⚡</div>
              <div className="stat-label">Rápido y Eficiente</div>
            </div>
            <div className="stat-card">
              <div className="stat-number">🔐</div>
              <div className="stat-label">Seguro</div>
            </div>
            <div className="stat-card">
              <div className="stat-number">☁️</div>
              <div className="stat-label">En la Nube</div>
            </div>
          </div>
        </div>
      </div>

      <footer className="footer">
        <p>&copy; 2024 L.A.M.A Medellín. Todos los derechos reservados.</p>
      </footer>
    </div>
  );
}
