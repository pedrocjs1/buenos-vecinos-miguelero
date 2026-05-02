package com.vecinosunidos.models.dtos;

public class CrearSolicitudRequest {
    public String titulo;
    public String descripcion;
    public double latitud;
    public double longitud;

    public CrearSolicitudRequest(String titulo, String descripcion, double latitud, double longitud) {
        this.titulo = titulo;
        this.descripcion = descripcion;
        this.latitud = latitud;
        this.longitud = longitud;
    }
}
