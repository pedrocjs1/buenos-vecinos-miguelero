package com.vecinosunidos.activities;

import android.os.Bundle;
import android.view.View;
import android.widget.Button;
import android.widget.ProgressBar;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;
import androidx.fragment.app.FragmentManager;

import com.google.android.gms.maps.CameraUpdateFactory;
import com.google.android.gms.maps.GoogleMap;
import com.google.android.gms.maps.OnMapReadyCallback;
import com.google.android.gms.maps.SupportMapFragment;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.Marker;
import com.google.android.gms.maps.model.MarkerOptions;
import com.google.android.material.textfield.TextInputEditText;
import com.vecinosunidos.R;
import com.vecinosunidos.api.ApiClient;
import com.vecinosunidos.models.Solicitud;
import com.vecinosunidos.models.dtos.CrearSolicitudRequest;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class CrearSolicitudActivity extends AppCompatActivity implements OnMapReadyCallback {

    private TextInputEditText etTitulo, etDescripcion;
    private Button btnGuardar;
    private ProgressBar progress;
    private GoogleMap map;
    private Marker marker;
    private LatLng seleccionada;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_crear_solicitud);

        etTitulo = findViewById(R.id.etTitulo);
        etDescripcion = findViewById(R.id.etDescripcion);
        btnGuardar = findViewById(R.id.btnGuardar);
        progress = findViewById(R.id.progress);

        FragmentManager fm = getSupportFragmentManager();
        SupportMapFragment mapFragment = (SupportMapFragment) fm.findFragmentById(R.id.mapFragment);
        if (mapFragment != null) mapFragment.getMapAsync(this);

        btnGuardar.setOnClickListener(v -> guardar());
    }

    @Override
    public void onMapReady(GoogleMap googleMap) {
        map = googleMap;
        // Default Buenos Aires
        LatLng inicio = new LatLng(-34.6037, -58.3816);
        map.moveCamera(CameraUpdateFactory.newLatLngZoom(inicio, 12f));

        map.setOnMapClickListener(latLng -> {
            seleccionada = latLng;
            if (marker != null) marker.remove();
            marker = map.addMarker(new MarkerOptions().position(latLng).title("Ubicación seleccionada"));
        });
    }

    private void guardar() {
        String titulo = etTitulo.getText() == null ? "" : etTitulo.getText().toString().trim();
        String desc = etDescripcion.getText() == null ? "" : etDescripcion.getText().toString().trim();

        if (titulo.isEmpty() || desc.isEmpty()) {
            Toast.makeText(this, "Completá título y descripción", Toast.LENGTH_SHORT).show();
            return;
        }
        if (seleccionada == null) {
            Toast.makeText(this, "Tocá el mapa para fijar la ubicación", Toast.LENGTH_SHORT).show();
            return;
        }

        progress.setVisibility(View.VISIBLE);
        btnGuardar.setEnabled(false);

        CrearSolicitudRequest req = new CrearSolicitudRequest(titulo, desc, seleccionada.latitude, seleccionada.longitude);
        ApiClient.getService(this).crearSolicitud(req).enqueue(new Callback<Solicitud>() {
            @Override
            public void onResponse(Call<Solicitud> call, Response<Solicitud> response) {
                progress.setVisibility(View.GONE);
                btnGuardar.setEnabled(true);
                if (response.isSuccessful()) {
                    Toast.makeText(CrearSolicitudActivity.this, "Solicitud creada", Toast.LENGTH_SHORT).show();
                    finish();
                } else {
                    Toast.makeText(CrearSolicitudActivity.this, "Error al crear", Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<Solicitud> call, Throwable t) {
                progress.setVisibility(View.GONE);
                btnGuardar.setEnabled(true);
                Toast.makeText(CrearSolicitudActivity.this, "Error de red: " + t.getMessage(), Toast.LENGTH_LONG).show();
            }
        });
    }
}
