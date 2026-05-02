package com.vecinosunidos.models.dtos;

public class ActualizarUsuarioRequest {
    public String nombre;
    public String telefono;

    public ActualizarUsuarioRequest(String nombre, String telefono) {
        this.nombre = nombre;
        this.telefono = telefono;
    }
}
