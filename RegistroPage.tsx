import React, { useState } from "react";
import Navbar from "../components/Navbar";
import MiembroForm from "../components/MiembroForm";
import { Miembro } from "../services/MiembroService";
import "../styles/RegistroPage.css";

interface RegistroPageProps {
  user: any;
}

export default function RegistroPage({ user }: RegistroPageProps) {
  const [miembroSeleccionado, setMiembroSeleccionado] = useState<Miembro | null>(null);
  const [showSuccess, setShowSuccess] = useState(false);

  const handleSave = () => {
    setMiembroSeleccionado(null);
    setShowSuccess(true);
    setTimeout(() => setShowSuccess(false), 3000);
  };

  const handleCancel = () => {
    setMiembroSeleccionado(null);
  };

  return (
    <div className="registro-page">
      <Navbar user={user} />
      
      <div className="registro-container">
        <div className="registro-header">
          <h1 className="page-title">📝 Registro de Miembros</h1>
          <p className="page-subtitle">
            Complete el formulario con la información del nuevo miembro
          </p>
        </div>

        {showSuccess && (
          <div className="success-message">
            ✅ Miembro registrado exitosamente
          </div>
        )}

        <div className="form-wrapper">
          <MiembroForm
            miembroSeleccionado={miembroSeleccionado}
            onSave={handleSave}
            onCancel={handleCancel}
          />
        </div>
      </div>
    </div>
  );
}
