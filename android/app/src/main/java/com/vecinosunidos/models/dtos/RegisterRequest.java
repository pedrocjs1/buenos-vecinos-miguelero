package com.vecinosunidos.models.dtos;

public class RegisterRequest {
    public String nombre;
    public String email;
    public String password;
    public String telefono;
    public int rol;

    public RegisterRequest(String nombre, String email, String password, String telefono, int rol) {
        this.nombre = nombre;
        this.email = email;
        this.password = password;
        this.telefono = telefono;
        this.rol = rol;
    }
}
