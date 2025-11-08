import React, { useEffect, useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import { MagicLinkService } from "../services/MagicLinkService";
import { Miembro } from "../services/MiembroService";

const MagicLinkPage: React.FC = () => {
  const { token } = useParams<{ token: string }>();
  const navigate = useNavigate();
  const [miembro, setMiembro] = useState<Miembro | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [isEditing, setIsEditing] = useState(false);
  const [formData, setFormData] = useState<Partial<Miembro>>({});
  const [successMessage, setSuccessMessage] = useState("");

  useEffect(() => {
    if (token) {
      loadMiembroData();
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [token]);

  const loadMiembroData = async () => {
    try {
      setLoading(true);
      setError("");
      const data = await MagicLinkService.getMiembroData(token!);
      setMiembro(data);
      setFormData(data);
    } catch (err: any) {
      setError(err.response?.data?.mensaje || "Link inválido o expirado");
    } finally {
      setLoading(false);
    }
  };

  const handleUpdate = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setLoading(true);
      setError("");
      await MagicLinkService.updateMiembro(token!, formData as Miembro);
      setSuccessMessage("✅ Datos actualizados correctamente");
      setIsEditing(false);
      await loadMiembroData();
      setTimeout(() => setSuccessMessage(""), 3000);
    } catch (err: any) {
      setError(err.response?.data?.mensaje || "Error al actualizar los datos");
    } finally {
      setLoading(false);
    }
  };

  const handleDelete = async () => {
    if (!window.confirm("¿Estás seguro de que deseas eliminar tus datos? Esta acción no se puede deshacer.")) {
      return;
    }

    try {
      setLoading(true);
      setError("");
      await MagicLinkService.deleteMiembro(token!);
      alert("Tus datos han sido eliminados correctamente");
      navigate("/");
    } catch (err: any) {
      setError(err.response?.data?.mensaje || "Error al eliminar los datos");
    } finally {
      setLoading(false);
    }
  };

  const handleInputChange = (field: keyof Miembro, value: any) => {
    setFormData({ ...formData, [field]: value });
  };

  if (loading) {
    return (
      <div style={styles.container}>
        <div style={styles.card}>
          <p>Cargando...</p>
        </div>
      </div>
    );
  }

  if (error && !miembro) {
    return (
      <div style={styles.container}>
        <div style={styles.card}>
          <h2>❌ Error</h2>
          <p style={styles.error}>{error}</p>
        </div>
      </div>
    );
  }

  return (
    <div style={styles.container}>
      <div style={styles.card}>
        <h1 style={styles.title}>🏍️ L.A.M.A Medellín</h1>
        <h2 style={styles.subtitle}>Mis Datos de Miembro</h2>

        {successMessage && <div style={styles.success}>{successMessage}</div>}
        {error && <div style={styles.error}>{error}</div>}

        {!isEditing ? (
          <div>
            <div style={styles.infoSection}>
              <h3>📋 Información Personal</h3>
              <p><strong>Nombre:</strong> {miembro?.nombre} {miembro?.apellido}</p>
              <p><strong>Cédula:</strong> {miembro?.cedula}</p>
              <p><strong>Celular:</strong> {miembro?.celular}</p>
              <p><strong>Correo:</strong> {miembro?.correoElectronico}</p>
              <p><strong>Ciudad:</strong> {miembro?.ciudad}</p>
              <p><strong>Dirección:</strong> {miembro?.direccion}</p>
              <p><strong>RH:</strong> {miembro?.rh}</p>
              <p><strong>EPS:</strong> {miembro?.eps}</p>
              <p><strong>Contacto de Emergencia:</strong> {miembro?.contactoEmergencia}</p>
            </div>

            <div style={styles.infoSection}>
              <h3>🏍️ Información de la Moto</h3>
              <p><strong>Moto:</strong> {miembro?.moto}</p>
              <p><strong>Marca:</strong> {miembro?.marca}</p>
              <p><strong>Año:</strong> {miembro?.anoModelo}</p>
              <p><strong>Cilindraje:</strong> {miembro?.cilindrajeCC} CC</p>
              <p><strong>Placa:</strong> {miembro?.placaMatricula}</p>
            </div>

            <div style={styles.infoSection}>
              <h3>🎖️ Información del Capítulo</h3>
              <p><strong>Cargo:</strong> {miembro?.cargo}</p>
              <p><strong>Rango:</strong> {miembro?.rango}</p>
              <p><strong>Estatus:</strong> {miembro?.estatus}</p>
              <p><strong>Padrino:</strong> {miembro?.padrino}</p>
              <p><strong>Member #:</strong> {miembro?.member}</p>
            </div>

            <div style={styles.buttonGroup}>
              <button style={styles.btnEdit} onClick={() => setIsEditing(true)}>
                ✏️ Editar Mis Datos
              </button>
              <button style={styles.btnDelete} onClick={handleDelete}>
                🗑️ Eliminar Mis Datos
              </button>
            </div>
          </div>
        ) : (
          <form onSubmit={handleUpdate}>
            <div style={styles.formSection}>
              <h3>📋 Información Personal</h3>
              <input
                type="text"
                placeholder="Nombre"
                value={formData.nombre || ""}
                onChange={(e) => handleInputChange("nombre", e.target.value)}
                style={styles.input}
                required
              />
              <input
                type="text"
                placeholder="Apellido"
                value={formData.apellido || ""}
                onChange={(e) => handleInputChange("apellido", e.target.value)}
                style={styles.input}
                required
              />
              <input
                type="text"
                placeholder="Celular"
                value={formData.celular || ""}
                onChange={(e) => handleInputChange("celular", e.target.value)}
                style={styles.input}
              />
              <input
                type="email"
                placeholder="Correo Electrónico"
                value={formData.correoElectronico || ""}
                onChange={(e) => handleInputChange("correoElectronico", e.target.value)}
                style={styles.input}
              />
              <input
                type="text"
                placeholder="Ciudad"
                value={formData.ciudad || ""}
                onChange={(e) => handleInputChange("ciudad", e.target.value)}
                style={styles.input}
              />
              <input
                type="text"
                placeholder="Dirección"
                value={formData.direccion || ""}
                onChange={(e) => handleInputChange("direccion", e.target.value)}
                style={styles.input}
              />
              <input
                type="text"
                placeholder="Contacto de Emergencia"
                value={formData.contactoEmergencia || ""}
                onChange={(e) => handleInputChange("contactoEmergencia", e.target.value)}
                style={styles.input}
              />
            </div>

            <div style={styles.formSection}>
              <h3>🏍️ Información de la Moto</h3>
              <input
                type="text"
                placeholder="Moto"
                value={formData.moto || ""}
                onChange={(e) => handleInputChange("moto", e.target.value)}
                style={styles.input}
              />
              <input
                type="text"
                placeholder="Marca"
                value={formData.marca || ""}
                onChange={(e) => handleInputChange("marca", e.target.value)}
                style={styles.input}
              />
              <input
                type="number"
                placeholder="Año del Modelo"
                value={formData.anoModelo || ""}
                onChange={(e) => handleInputChange("anoModelo", parseInt(e.target.value))}
                style={styles.input}
              />
              <input
                type="number"
                placeholder="Cilindraje (CC)"
                value={formData.cilindrajeCC || ""}
                onChange={(e) => handleInputChange("cilindrajeCC", parseInt(e.target.value))}
                style={styles.input}
              />
              <input
                type="text"
                placeholder="Placa/Matrícula"
                value={formData.placaMatricula || ""}
                onChange={(e) => handleInputChange("placaMatricula", e.target.value)}
                style={styles.input}
              />
            </div>

            <div style={styles.buttonGroup}>
              <button type="submit" style={styles.btnSave} disabled={loading}>
                {loading ? "Guardando..." : "💾 Guardar Cambios"}
              </button>
              <button
                type="button"
                style={styles.btnCancel}
                onClick={() => {
                  setIsEditing(false);
                  setFormData(miembro!);
                }}
              >
                ❌ Cancelar
              </button>
            </div>
          </form>
        )}
      </div>
    </div>
  );
};

const styles: { [key: string]: React.CSSProperties } = {
  container: {
    minHeight: "100vh",
    background: "linear-gradient(135deg, #0f2027, #203a43, #2c5364)",
    padding: "20px",
    display: "flex",
    justifyContent: "center",
    alignItems: "flex-start",
  },
  card: {
    background: "rgba(255, 255, 255, 0.95)",
    borderRadius: "15px",
    padding: "30px",
    maxWidth: "800px",
    width: "100%",
    marginTop: "20px",
    boxShadow: "0 10px 30px rgba(0,0,0,0.3)",
  },
  title: {
    color: "#2c5364",
    textAlign: "center" as const,
    marginBottom: "10px",
  },
  subtitle: {
    color: "#555",
    textAlign: "center" as const,
    marginBottom: "30px",
  },
  infoSection: {
    marginBottom: "25px",
    paddingBottom: "20px",
    borderBottom: "1px solid #ddd",
  },
  formSection: {
    marginBottom: "25px",
  },
  input: {
    width: "100%",
    padding: "12px",
    marginBottom: "15px",
    border: "1px solid #ddd",
    borderRadius: "8px",
    fontSize: "16px",
    boxSizing: "border-box" as const,
  },
  buttonGroup: {
    display: "flex",
    gap: "15px",
    justifyContent: "center",
    marginTop: "30px",
    flexWrap: "wrap" as const,
  },
  btnEdit: {
    background: "#4CAF50",
    color: "white",
    border: "none",
    padding: "12px 30px",
    borderRadius: "8px",
    cursor: "pointer",
    fontSize: "16px",
    fontWeight: "bold" as const,
  },
  btnDelete: {
    background: "#f44336",
    color: "white",
    border: "none",
    padding: "12px 30px",
    borderRadius: "8px",
    cursor: "pointer",
    fontSize: "16px",
    fontWeight: "bold" as const,
  },
  btnSave: {
    background: "#2196F3",
    color: "white",
    border: "none",
    padding: "12px 30px",
    borderRadius: "8px",
    cursor: "pointer",
    fontSize: "16px",
    fontWeight: "bold" as const,
  },
  btnCancel: {
    background: "#9E9E9E",
    color: "white",
    border: "none",
    padding: "12px 30px",
    borderRadius: "8px",
    cursor: "pointer",
    fontSize: "16px",
    fontWeight: "bold" as const,
  },
  success: {
    background: "#4CAF50",
    color: "white",
    padding: "15px",
    borderRadius: "8px",
    marginBottom: "20px",
    textAlign: "center" as const,
  },
  error: {
    background: "#f44336",
    color: "white",
    padding: "15px",
    borderRadius: "8px",
    marginBottom: "20px",
    textAlign: "center" as const,
  },
};

export default MagicLinkPage;
