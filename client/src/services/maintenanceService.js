import api from "./api";

export const getMaintenance = () => api.get("/maintenance");
export const createMaintenance = (data) => api.post("/maintenance", data);
