import api from "../api";

export interface MagicLinkResponse {
  token: string;
  link: string;
  expiresAt: string;
  cedula: string;
  mensaje: string;
}

export const MagicLinkService = {
  async generateLink(cedula: string, hoursValid: number = 24): Promise<MagicLinkResponse> {
    const response = await api.post("/magiclink/generate", { cedula, hoursValid });
    return response.data;
  },

  async getMiembroData(token: string) {
    const response = await api.get(`/magiclink/data/${token}`);
    return response.data;
  },

  async updateMiembro(token: string, miembro: any) {
    const response = await api.put(`/magiclink/update/${token}`, miembro);
    return response.data;
  },

  async deleteMiembro(token: string) {
    const response = await api.delete(`/magiclink/delete/${token}`);
    return response.data;
  },
};
