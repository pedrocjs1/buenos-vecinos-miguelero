package com.vecinosunidos.activities;

import android.content.Intent;
import android.os.Bundle;
import android.view.Menu;
import android.view.MenuItem;
import android.view.View;
import android.widget.ProgressBar;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.appcompat.app.AppCompatActivity;
import androidx.appcompat.widget.Toolbar;
import androidx.recyclerview.widget.LinearLayoutManager;
import androidx.recyclerview.widget.RecyclerView;

import com.google.android.material.floatingactionbutton.FloatingActionButton;
import com.vecinosunidos.R;
import com.vecinosunidos.adapters.SolicitudAdapter;
import com.vecinosunidos.api.ApiClient;
import com.vecinosunidos.api.TokenManager;
import com.vecinosunidos.models.Solicitud;

import java.util.ArrayList;
import java.util.List;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class MainActivity extends AppCompatActivity implements SolicitudAdapter.OnAccion {

    private RecyclerView recycler;
    private FloatingActionButton fab;
    private ProgressBar progress;
    private TextView tvVacio, tvSubtitulo;

    private final List<Solicitud> data = new ArrayList<>();
    private SolicitudAdapter adapter;

    private int rol;
    private int miId;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_main);

        TokenManager tm = TokenManager.getInstance(this);
        rol = tm.getRol();
        miId = tm.getUserId();

        Toolbar toolbar = findViewById(R.id.toolbar);
        setSupportActionBar(toolbar);

        recycler = findViewById(R.id.recycler);
        fab = findViewById(R.id.fab);
        progress = findViewById(R.id.progress);
        tvVacio = findViewById(R.id.tvVacio);
        tvSubtitulo = findViewById(R.id.tvSubtitulo);

        adapter = new SolicitudAdapter(data, rol == 1, this);
        recycler.setLayoutManager(new LinearLayoutManager(this));
        recycler.setAdapter(adapter);

        if (rol == 2) {
            // Solicitante: ve sus propias solicitudes y puede crear
            fab.setVisibility(View.VISIBLE);
            fab.setOnClickListener(v -> startActivity(new Intent(this, CrearSolicitudActivity.class)));
            tvSubtitulo.setText("Mis solicitudes");
        } else {
            fab.setVisibility(View.GONE);
            tvSubtitulo.setText("Pendientes y mis aceptadas");
        }
    }

    @Override
    protected void onResume() {
        super.onResume();
        cargar();
    }

    private void cargar() {
        progress.setVisibility(View.VISIBLE);
        tvVacio.setVisibility(View.GONE);

        ApiClient.getService(this).listarSolicitudes(null).enqueue(new Callback<List<Solicitud>>() {
            @Override
            public void onResponse(Call<List<Solicitud>> call, Response<List<Solicitud>> response) {
                progress.setVisibility(View.GONE);
                if (response.isSuccessful() && response.body() != null) {
                    data.clear();
                    if (rol == 2) {
                        for (Solicitud s : response.body()) {
                            if (s.usuarioSolicitanteId == miId) data.add(s);
                        }
                    } else {
                        for (Solicitud s : response.body()) {
                            if (s.estado == 1) data.add(s);
                            else if (s.estado == 2 && s.voluntarioAsignadoId != null && s.voluntarioAsignadoId == miId) data.add(s);
                        }
                    }
                    adapter.notifyDataSetChanged();
                    tvVacio.setVisibility(data.isEmpty() ? View.VISIBLE : View.GONE);
                } else {
                    Toast.makeText(MainActivity.this, "Error al cargar", Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<List<Solicitud>> call, Throwable t) {
                progress.setVisibility(View.GONE);
                Toast.makeText(MainActivity.this, "Error de red: " + t.getMessage(), Toast.LENGTH_LONG).show();
            }
        });
    }

    @Override
    public boolean onCreateOptionsMenu(Menu menu) {
        getMenuInflater().inflate(R.menu.main_menu, menu);
        return true;
    }

    @Override
    public boolean onOptionsItemSelected(@NonNull MenuItem item) {
        int id = item.getItemId();
        if (id == R.id.menu_mapa) {
            startActivity(new Intent(this, MapaActivity.class));
            return true;
        } else if (id == R.id.menu_perfil) {
            startActivity(new Intent(this, PerfilActivity.class));
            return true;
        } else if (id == R.id.menu_logout) {
            TokenManager.getInstance(this).clear();
            Intent i = new Intent(this, LoginActivity.class);
            i.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TASK);
            startActivity(i);
            finish();
            return true;
        } else if (id == R.id.menu_refresh) {
            cargar();
            return true;
        }
        return super.onOptionsItemSelected(item);
    }

    @Override
    public void onAceptar(Solicitud s) {
        ApiClient.getService(this).aceptarSolicitud(s.id).enqueue(new Callback<Solicitud>() {
            @Override
            public void onResponse(Call<Solicitud> call, Response<Solicitud> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(MainActivity.this, "Solicitud aceptada", Toast.LENGTH_SHORT).show();
                    cargar();
                } else {
                    Toast.makeText(MainActivity.this, "No se pudo aceptar", Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<Solicitud> call, Throwable t) {
                Toast.makeText(MainActivity.this, "Error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }

    @Override
    public void onCancelar(Solicitud s) {
        ApiClient.getService(this).cancelarSolicitud(s.id).enqueue(new Callback<Solicitud>() {
            @Override
            public void onResponse(Call<Solicitud> call, Response<Solicitud> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(MainActivity.this, "Solicitud cancelada", Toast.LENGTH_SHORT).show();
                    cargar();
                } else {
                    Toast.makeText(MainActivity.this, "No se pudo cancelar", Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<Solicitud> call, Throwable t) {
                Toast.makeText(MainActivity.this, "Error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }

    @Override
    public void onAtender(Solicitud s) {
        ApiClient.getService(this).atenderSolicitud(s.id).enqueue(new Callback<Solicitud>() {
            @Override
            public void onResponse(Call<Solicitud> call, Response<Solicitud> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(MainActivity.this, "Marcada como atendida", Toast.LENGTH_SHORT).show();
                    cargar();
                } else {
                    Toast.makeText(MainActivity.this, "No se pudo actualizar", Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<Solicitud> call, Throwable t) {
                Toast.makeText(MainActivity.this, "Error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }
}
