package com.vecinosunidos.models.dtos;

public class CrearResenaRequest {
    public int rating;
    public String comentario;
    public int destinatarioId;
    public int solicitudId;

    public CrearResenaRequest(int rating, String comentario, int destinatarioId, int solicitudId) {
        this.rating = rating;
        this.comentario = comentario;
        this.destinatarioId = destinatarioId;
        this.solicitudId = solicitudId;
    }
}
