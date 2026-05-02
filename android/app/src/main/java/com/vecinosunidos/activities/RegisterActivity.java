package com.vecinosunidos.activities;

import android.content.Intent;
import android.os.Bundle;
import android.view.View;
import android.widget.ArrayAdapter;
import android.widget.Button;
import android.widget.ProgressBar;
import android.widget.Spinner;
import android.widget.Toast;

import androidx.appcompat.app.AppCompatActivity;

import com.google.android.material.textfield.TextInputEditText;
import com.vecinosunidos.R;
import com.vecinosunidos.api.ApiClient;
import com.vecinosunidos.api.TokenManager;
import com.vecinosunidos.models.dtos.AuthResponse;
import com.vecinosunidos.models.dtos.RegisterRequest;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class RegisterActivity extends AppCompatActivity {

    private TextInputEditText etNombre, etEmail, etPassword, etTelefono;
    private Spinner spRol;
    private Button btnRegister;
    private ProgressBar progress;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        setContentView(R.layout.activity_register);

        etNombre = findViewById(R.id.etNombre);
        etEmail = findViewById(R.id.etEmail);
        etPassword = findViewById(R.id.etPassword);
        etTelefono = findViewById(R.id.etTelefono);
        spRol = findViewById(R.id.spRol);
        btnRegister = findViewById(R.id.btnRegister);
        progress = findViewById(R.id.progress);

        ArrayAdapter<String> adapter = new ArrayAdapter<>(this,
                android.R.layout.simple_spinner_dropdown_item,
                new String[]{"Voluntario", "Solicitante"});
        spRol.setAdapter(adapter);

        btnRegister.setOnClickListener(v -> doRegister());
    }

    private void doRegister() {
        String nombre = etNombre.getText() == null ? "" : etNombre.getText().toString().trim();
        String email = etEmail.getText() == null ? "" : etEmail.getText().toString().trim();
        String pass = etPassword.getText() == null ? "" : etPassword.getText().toString();
        String tel = etTelefono.getText() == null ? "" : etTelefono.getText().toString().trim();
        int rol = spRol.getSelectedItemPosition() == 0 ? 1 : 2; // 1 voluntario, 2 solicitante

        if (nombre.isEmpty() || email.isEmpty() || pass.isEmpty()) {
            Toast.makeText(this, "Completá los campos obligatorios", Toast.LENGTH_SHORT).show();
            return;
        }

        progress.setVisibility(View.VISIBLE);
        btnRegister.setEnabled(false);

        ApiClient.getService(this).register(new RegisterRequest(nombre, email, pass, tel, rol))
                .enqueue(new Callback<AuthResponse>() {
                    @Override
                    public void onResponse(Call<AuthResponse> call, Response<AuthResponse> response) {
                        progress.setVisibility(View.GONE);
                        btnRegister.setEnabled(true);
                        if (response.isSuccessful() && response.body() != null) {
                            AuthResponse auth = response.body();
                            TokenManager tm = TokenManager.getInstance(RegisterActivity.this);
                            tm.saveToken(auth.token);
                            tm.saveUserId(auth.usuarioId);
                            tm.saveRol(auth.rol);
                            tm.saveNombre(auth.nombre);
                            Intent i = new Intent(RegisterActivity.this, MainActivity.class);
                            i.setFlags(Intent.FLAG_ACTIVITY_NEW_TASK | Intent.FLAG_ACTIVITY_CLEAR_TASK);
                            startActivity(i);
                            finish();
                        } else {
                            Toast.makeText(RegisterActivity.this, "Error al registrar", Toast.LENGTH_SHORT).show();
                        }
                    }

                    @Override
                    public void onFailure(Call<AuthResponse> call, Throwable t) {
                        progress.setVisibility(View.GONE);
                        btnRegister.setEnabled(true);
                        Toast.makeText(RegisterActivity.this, "Error de red: " + t.getMessage(), Toast.LENGTH_LONG).show();
                    }
                });
    }
}
