package com.vecinosunidos.api;

import com.vecinosunidos.models.Resena;
import com.vecinosunidos.models.Solicitud;
import com.vecinosunidos.models.Usuario;
import com.vecinosunidos.models.dtos.ActualizarUsuarioRequest;
import com.vecinosunidos.models.dtos.AuthResponse;
import com.vecinosunidos.models.dtos.CrearResenaRequest;
import com.vecinosunidos.models.dtos.CrearSolicitudRequest;
import com.vecinosunidos.models.dtos.LoginRequest;
import com.vecinosunidos.models.dtos.RegisterRequest;
import com.vecinosunidos.models.dtos.ReputacionResponse;
import com.vecinosunidos.models.dtos.SolicitudCercana;

import java.util.List;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;
import retrofit2.http.Query;

public interface ApiService {

    // Auth
    @POST("auth/register")
    Call<AuthResponse> register(@Body RegisterRequest body);

    @POST("auth/login")
    Call<AuthResponse> login(@Body LoginRequest body);

    // Usuarios
    @GET("usuarios/{id}")
    Call<Usuario> getUsuario(@Path("id") int id);

    @PUT("usuarios/{id}")
    Call<Usuario> updateUsuario(@Path("id") int id, @Body ActualizarUsuarioRequest body);

    @GET("usuarios/{id}/reputacion")
    Call<ReputacionResponse> getReputacion(@Path("id") int id);

    // Solicitudes
    @POST("solicitudes")
    Call<Solicitud> crearSolicitud(@Body CrearSolicitudRequest body);

    @GET("solicitudes")
    Call<List<Solicitud>> listarSolicitudes(@Query("estado") Integer estado);

    @GET("solicitudes/cercanas")
    Call<List<SolicitudCercana>> solicitudesCercanas(
            @Query("lat") double lat,
            @Query("lng") double lng,
            @Query("distanciaKm") double distanciaKm);

    @PUT("solicitudes/{id}/aceptar")
    Call<Solicitud> aceptarSolicitud(@Path("id") int id);

    @PUT("solicitudes/{id}/atender")
    Call<Solicitud> atenderSolicitud(@Path("id") int id);

    @PUT("solicitudes/{id}/cancelar")
    Call<Solicitud> cancelarSolicitud(@Path("id") int id);

    // Reseñas
    @POST("resenas")
    Call<Resena> crearResena(@Body CrearResenaRequest body);

    @GET("resenas/usuario/{id}")
    Call<List<Resena>> resenasDeUsuario(@Path("id") int id);
}
