package com.vecinosunidos.activities;

import android.Manifest;
import android.annotation.SuppressLint;
import android.content.pm.PackageManager;
import android.location.Location;
import android.os.Bundle;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.appcompat.app.AppCompatActivity;
import androidx.core.app.ActivityCompat;
import androidx.core.content.ContextCompat;

import com.google.android.gms.location.FusedLocationProviderClient;
import com.google.android.gms.location.LocationServices;
import com.google.android.gms.maps.CameraUpdateFactory;
import com.google.android.gms.maps.GoogleMap;
import com.google.android.gms.maps.OnMapReadyCallback;
import com.google.android.gms.maps.SupportMapFragment;
import com.google.android.gms.maps.model.LatLng;
import com.google.android.gms.maps.model.Marker;
import com.google.android.gms.maps.model.MarkerOptions;
import com.vecinosunidos.R;
import com.vecinosunidos.api.ApiClient;
import com.vecinosunidos.models.dtos.SolicitudCercana;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class MapaActivity extends AppCompatActivity implements OnMapReadyCallback {

    private static final int REQ_LOCATION = 1001;
    private GoogleMap map;
    private FusedLocationProviderClient fused;
    private final Map<String, SolicitudCercana> markersData = new HashMap<>();

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_mapa);

        fused = LocationServices.getFusedLocationProviderClient(this);

        SupportMapFragment mapFragment = (SupportMapFragment) getSupportFragmentManager()
                .findFragmentById(R.id.mapFragment);
        if (mapFragment != null) mapFragment.getMapAsync(this);
    }

    @Override
    public void onMapReady(GoogleMap googleMap) {
        map = googleMap;
        map.setOnMarkerClickListener(m -> {
            SolicitudCercana s = markersData.get(m.getId());
            if (s != null) {
                Toast.makeText(MapaActivity.this,
                        s.titulo + " - " + s.descripcion + " (" + String.format("%.2f", s.distanciaKm) + " km)",
                        Toast.LENGTH_LONG).show();
            }
            return false;
        });

        if (ContextCompat.checkSelfPermission(this, Manifest.permission.ACCESS_FINE_LOCATION)
                != PackageManager.PERMISSION_GRANTED) {
            ActivityCompat.requestPermissions(this,
                    new String[]{Manifest.permission.ACCESS_FINE_LOCATION,
                            Manifest.permission.ACCESS_COARSE_LOCATION}, REQ_LOCATION);
        } else {
            obtenerUbicacion();
        }
    }

    @SuppressLint("MissingPermission")
    private void obtenerUbicacion() {
        try { map.setMyLocationEnabled(true); } catch (SecurityException ignored) {}
        fused.getLastLocation().addOnSuccessListener(this, location -> {
            LatLng pos;
            if (location != null) {
                pos = new LatLng(location.getLatitude(), location.getLongitude());
            } else {
                pos = new LatLng(-34.6037, -58.3816);
            }
            map.moveCamera(CameraUpdateFactory.newLatLngZoom(pos, 13f));
            cargarCercanas(pos.latitude, pos.longitude);
        });
    }

    private void cargarCercanas(double lat, double lng) {
        ApiClient.getService(this).solicitudesCercanas(lat, lng, 10.0).enqueue(new Callback<List<SolicitudCercana>>() {
            @Override
            public void onResponse(Call<List<SolicitudCercana>> call, Response<List<SolicitudCercana>> response) {
                if (response.isSuccessful() && response.body() != null) {
                    map.clear();
                    markersData.clear();
                    for (SolicitudCercana s : response.body()) {
                        Marker m = map.addMarker(new MarkerOptions()
                                .position(new LatLng(s.latitud, s.longitud))
                                .title(s.titulo));
                        if (m != null) markersData.put(m.getId(), s);
                    }
                } else {
                    Toast.makeText(MapaActivity.this, "Error cargando solicitudes", Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<List<SolicitudCercana>> call, Throwable t) {
                Toast.makeText(MapaActivity.this, "Error: " + t.getMessage(), Toast.LENGTH_LONG).show();
            }
        });
    }

    @Override
    public void onRequestPermissionsResult(int requestCode, @NonNull String[] permissions,
                                           @NonNull int[] grantResults) {
        super.onRequestPermissionsResult(requestCode, permissions, grantResults);
        if (requestCode == REQ_LOCATION && grantResults.length > 0
                && grantResults[0] == PackageManager.PERMISSION_GRANTED) {
            obtenerUbicacion();
        } else {
            Toast.makeText(this, "Permiso de ubicación denegado", Toast.LENGTH_SHORT).show();
        }
    }
}
