package com.vecinosunidos.models;

public class Solicitud {
    public int id;
    public String titulo;
    public String descripcion;
    public double latitud;
    public double longitud;
    public int estado;
    public String fechaCreacion;
    public int usuarioSolicitanteId;
    public String usuarioSolicitanteNombre;
    public Integer voluntarioAsignadoId;
    public String voluntarioAsignadoNombre;

    public String estadoTexto() {
        switch (estado) {
            case 1: return "Pendiente";
            case 2: return "Aceptada";
            case 3: return "Atendida";
            case 4: return "Cancelada";
            default: return "Desconocido";
        }
    }
}
