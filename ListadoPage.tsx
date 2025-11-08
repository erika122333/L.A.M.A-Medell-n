import React, { useEffect, useState } from "react";
import Navbar from "../components/Navbar";
import MiembrosList from "../components/MiembrosList";
import MiembroForm from "../components/MiembroForm";
import { getMiembros, deleteMiembro, createMiembro, Miembro } from "../services/MiembroService";
import jsPDF from "jspdf";
import autoTable from "jspdf-autotable";
import Papa from "papaparse";
import "../styles/ListadoPage.css";

interface ListadoPageProps {
  user: any;
}

export default function ListadoPage({ user }: ListadoPageProps) {
  const [miembros, setMiembros] = useState<Miembro[]>([]);
  const [seleccionado, setSeleccionado] = useState<Miembro | null>(null);
  const [loading, setLoading] = useState(false);
  const [showEditModal, setShowEditModal] = useState(false);

  const cargarMiembros = async () => {
    try {
      setLoading(true);
      const data = await getMiembros();
      setMiembros(data);
    } catch (err) {
      console.error("Error cargando miembros:", err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    if (user) {
      cargarMiembros();
    }
  }, [user]);

  const handleEdit = (miembro: Miembro) => {
    setSeleccionado(miembro);
    setShowEditModal(true);
  };

  const handleDelete = async (id: string) => {
    if (window.confirm("¿Seguro que quieres eliminar este miembro?")) {
      await deleteMiembro(id);
      cargarMiembros();
    }
  };

  const handleSaveEdit = () => {
    setShowEditModal(false);
    setSeleccionado(null);
    cargarMiembros();
  };

  const handleCancelEdit = () => {
    setShowEditModal(false);
    setSeleccionado(null);
  };

  const exportarPDF = () => {
    if (miembros.length === 0) {
      alert("No hay miembros para exportar");
      return;
    }

    const doc = new jsPDF("landscape");
    
    doc.setFontSize(18);
    doc.text("L.A.M.A Medellín - Listado de Miembros", 14, 15);
    
    doc.setFontSize(10);
    doc.text(`Generado: ${new Date().toLocaleDateString()}`, 14, 22);

    const tableData = miembros.map((m) => [
      m.nombre || "",
      m.apellido || "",
      m.cedula || "",
      m.celular || "",
      m.correoElectronico || "",
      m.cargo || "",
      m.rango || "",
      m.moto || "",
      m.marca || "",
      m.placaMatricula || "",
    ]);

    autoTable(doc, {
      startY: 28,
      head: [["Nombre", "Apellido", "Cédula", "Celular", "Email", "Cargo", "Rango", "Moto", "Marca", "Placa"]],
      body: tableData,
      styles: { fontSize: 8, cellPadding: 2 },
      headStyles: { fillColor: [22, 58, 62], textColor: 255 },
      alternateRowStyles: { fillColor: [245, 245, 245] },
      margin: { top: 28 },
    });

    doc.save(`miembros-lama-${new Date().toISOString().split('T')[0]}.pdf`);
  };

  const importarDatos = async (event: React.ChangeEvent<HTMLInputElement>) => {
    const file = event.target.files?.[0];
    if (!file) return;

    const fileExtension = file.name.split('.').pop()?.toLowerCase();

    if (fileExtension === 'csv') {
      Papa.parse(file, {
        header: true,
        complete: async (results) => {
          try {
            setLoading(true);
            const datos = results.data as any[];
            let importados = 0;

            for (const dato of datos) {
              if (!dato.nombre || !dato.celular || !dato.correoElectronico || !dato.moto || !dato.marca) {
                continue;
              }

              const nuevoMiembro: Miembro = {
                nombre: dato.nombre || "",
                apellido: dato.apellido || "",
                cedula: dato.cedula || "",
                fechaNacimiento: dato.fechaNacimiento || "",
                rh: dato.rh || "",
                eps: dato.eps || "",
                ciudad: dato.ciudad || "",
                direccion: dato.direccion || "",
                celular: dato.celular || "",
                correoElectronico: dato.correoElectronico || "",
                contactoEmergencia: dato.contactoEmergencia || "",
                fechaIngreso: dato.fechaIngreso || "",
                member: dato.member ? parseInt(dato.member) : undefined,
                cargo: dato.cargo || "",
                rango: dato.rango || "",
                estatus: dato.estatus || "",
                padrino: dato.padrino || "",
                foto: dato.foto || "",
                moto: dato.moto || "",
                marca: dato.marca || "",
                anoModelo: dato.anoModelo ? parseInt(dato.anoModelo) : undefined,
                cilindrajeCC: dato.cilindrajeCC ? parseInt(dato.cilindrajeCC) : undefined,
                placaMatricula: dato.placaMatricula || "",
                fechaExpedicionLicenciaConduccion: dato.fechaExpedicionLicenciaConduccion || "",
                fechaExpedicionSOAT: dato.fechaExpedicionSOAT || "",
              };

              try {
                await createMiembro(nuevoMiembro);
                importados++;
              } catch (err) {
                console.error("Error importando miembro:", dato, err);
              }
            }

            alert(`✅ Se importaron ${importados} de ${datos.length} registros`);
            cargarMiembros();
          } catch (err) {
            console.error("Error en importación:", err);
            alert("❌ Error al importar los datos");
          } finally {
            setLoading(false);
          }
        },
        error: (error) => {
          console.error("Error parseando CSV:", error);
          alert("❌ Error al leer el archivo CSV");
        },
      });
    } else if (fileExtension === 'json') {
      const reader = new FileReader();
      reader.onload = async (e) => {
        try {
          setLoading(true);
          const datos = JSON.parse(e.target?.result as string);
          let importados = 0;

          for (const dato of datos) {
            if (!dato.nombre || !dato.celular || !dato.correoElectronico || !dato.moto || !dato.marca) {
              continue;
            }

            try {
              await createMiembro(dato as Miembro);
              importados++;
            } catch (err) {
              console.error("Error importando miembro:", dato, err);
            }
          }

          alert(`✅ Se importaron ${importados} de ${datos.length} registros`);
          cargarMiembros();
        } catch (err) {
          console.error("Error en importación:", err);
          alert("❌ Error al importar los datos JSON");
        } finally {
          setLoading(false);
        }
      };
      reader.readAsText(file);
    } else {
      alert("❌ Formato no soportado. Use CSV o JSON");
    }

    event.target.value = "";
  };

  return (
    <div className="listado-page">
      <Navbar user={user} />
      
      <div className="listado-container">
        <div className="listado-header">
          <div className="header-content">
            <h1 className="page-title">📊 Listado de Miembros</h1>
            <p className="page-subtitle">
              {miembros.length} miembro{miembros.length !== 1 ? "s" : ""} registrado{miembros.length !== 1 ? "s" : ""}
            </p>
          </div>
          
          <div className="action-buttons">
            <button className="btn-export-pdf" onClick={exportarPDF} disabled={loading}>
              📄 Exportar PDF
            </button>
            <label className="btn-import" htmlFor="import-file">
              📥 Importar Datos
            </label>
            <input
              id="import-file"
              type="file"
              accept=".csv,.json"
              onChange={importarDatos}
              style={{ display: "none" }}
            />
          </div>
        </div>

        {loading && (
          <div className="loading-overlay">
            <div className="spinner"></div>
            <p>Procesando...</p>
          </div>
        )}

        <div className="listado-wrapper">
          <MiembrosList
            miembros={miembros}
            onEdit={handleEdit}
            onDelete={handleDelete}
          />
        </div>
      </div>

      {showEditModal && (
        <div className="modal-overlay" onClick={handleCancelEdit}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <div className="modal-header">
              <h2>✏️ Editar Miembro</h2>
              <button className="modal-close" onClick={handleCancelEdit}>×</button>
            </div>
            <div className="modal-body">
              <MiembroForm
                miembroSeleccionado={seleccionado}
                onSave={handleSaveEdit}
                onCancel={handleCancelEdit}
              />
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
