package com.vecinosunidos.activities;

import android.os.Bundle;
import android.view.View;
import android.widget.Button;
import android.widget.LinearLayout;
import android.widget.ProgressBar;
import android.widget.TextView;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.google.android.material.textfield.TextInputEditText;
import com.vecinosunidos.R;
import com.vecinosunidos.api.ApiClient;
import com.vecinosunidos.api.TokenManager;
import com.vecinosunidos.models.Resena;
import com.vecinosunidos.models.Usuario;
import com.vecinosunidos.models.dtos.ActualizarUsuarioRequest;
import com.vecinosunidos.models.dtos.ReputacionResponse;

import java.util.List;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class PerfilActivity extends AppCompatActivity {

    private TextInputEditText etNombre, etTelefono;
    private TextView tvEmail, tvReputacion;
    private Button btnGuardar;
    private ProgressBar progress;
    private LinearLayout contResenas;

    private int miId;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_perfil);

        etNombre = findViewById(R.id.etNombre);
        etTelefono = findViewById(R.id.etTelefono);
        tvEmail = findViewById(R.id.tvEmail);
        tvReputacion = findViewById(R.id.tvReputacion);
        btnGuardar = findViewById(R.id.btnGuardar);
        progress = findViewById(R.id.progress);
        contResenas = findViewById(R.id.contResenas);

        miId = TokenManager.getInstance(this).getUserId();

        btnGuardar.setOnClickListener(v -> guardar());

        cargarUsuario();
        cargarReputacion();
        cargarResenas();
    }

    private void cargarUsuario() {
        progress.setVisibility(View.VISIBLE);
        ApiClient.getService(this).getUsuario(miId).enqueue(new Callback<Usuario>() {
            @Override
            public void onResponse(Call<Usuario> call, Response<Usuario> response) {
                progress.setVisibility(View.GONE);
                if (response.isSuccessful() && response.body() != null) {
                    Usuario u = response.body();
                    etNombre.setText(u.nombre);
                    etTelefono.setText(u.telefono);
                    tvEmail.setText(u.email);
                } else {
                    Toast.makeText(PerfilActivity.this, "Error cargando perfil", Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<Usuario> call, Throwable t) {
                progress.setVisibility(View.GONE);
                Toast.makeText(PerfilActivity.this, "Error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }

    private void cargarReputacion() {
        ApiClient.getService(this).getReputacion(miId).enqueue(new Callback<ReputacionResponse>() {
            @Override
            public void onResponse(Call<ReputacionResponse> call, Response<ReputacionResponse> response) {
                if (response.isSuccessful() && response.body() != null) {
                    ReputacionResponse r = response.body();
                    tvReputacion.setText(String.format("Reputación: %.2f / 5 (%d reseñas)", r.promedio, r.cantidadResenas));
                }
            }

            @Override
            public void onFailure(Call<ReputacionResponse> call, Throwable t) { }
        });
    }

    private void cargarResenas() {
        ApiClient.getService(this).resenasDeUsuario(miId).enqueue(new Callback<List<Resena>>() {
            @Override
            public void onResponse(Call<List<Resena>> call, Response<List<Resena>> response) {
                if (response.isSuccessful() && response.body() != null) {
                    contResenas.removeAllViews();
                    if (response.body().isEmpty()) {
                        TextView tv = new TextView(PerfilActivity.this);
                        tv.setText("No tenés reseñas todavía");
                        tv.setPadding(0, 16, 0, 16);
                        contResenas.addView(tv);
                        return;
                    }
                    for (Resena r : response.body()) {
                        TextView tv = new TextView(PerfilActivity.this);
                        tv.setText(String.format("★ %d - %s\n%s", r.rating,
                                r.autorNombre != null ? r.autorNombre : "Anónimo",
                                r.comentario != null ? r.comentario : ""));
                        tv.setPadding(8, 12, 8, 12);
                        contResenas.addView(tv);
                    }
                }
            }

            @Override
            public void onFailure(Call<List<Resena>> call, Throwable t) { }
        });
    }

    private void guardar() {
        String nombre = etNombre.getText() == null ? "" : etNombre.getText().toString().trim();
        String tel = etTelefono.getText() == null ? "" : etTelefono.getText().toString().trim();
        if (nombre.isEmpty()) {
            Toast.makeText(this, "El nombre no puede estar vacío", Toast.LENGTH_SHORT).show();
            return;
        }

        progress.setVisibility(View.VISIBLE);
        btnGuardar.setEnabled(false);
        ApiClient.getService(this).updateUsuario(miId, new ActualizarUsuarioRequest(nombre, tel))
                .enqueue(new Callback<Usuario>() {
                    @Override
                    public void onResponse(Call<Usuario> call, Response<Usuario> response) {
                        progress.setVisibility(View.GONE);
                        btnGuardar.setEnabled(true);
                        if (response.isSuccessful()) {
                            Toast.makeText(PerfilActivity.this, "Perfil actualizado", Toast.LENGTH_SHORT).show();
                            TokenManager.getInstance(PerfilActivity.this).saveNombre(nombre);
                        } else {
                            Toast.makeText(PerfilActivity.this, "Error al guardar", Toast.LENGTH_SHORT).show();
                        }
                    }

                    @Override
                    public void onFailure(Call<Usuario> call, Throwable t) {
                        progress.setVisibility(View.GONE);
                        btnGuardar.setEnabled(true);
                        Toast.makeText(PerfilActivity.this, "Error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
                    }
                });
    }
}
