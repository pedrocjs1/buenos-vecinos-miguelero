package com.vecinosunidos.api;

import android.content.Context;
import android.content.SharedPreferences;

public class TokenManager {
    private static final String PREFS = "vecinos_prefs";
    private static final String KEY_TOKEN = "token";
    private static final String KEY_USER_ID = "user_id";
    private static final String KEY_ROL = "rol";
    private static final String KEY_NOMBRE = "nombre";

    private static TokenManager instance;
    private final SharedPreferences prefs;

    private TokenManager(Context context) {
        prefs = context.getApplicationContext().getSharedPreferences(PREFS, Context.MODE_PRIVATE);
    }

    public static synchronized TokenManager getInstance(Context context) {
        if (instance == null) instance = new TokenManager(context);
        return instance;
    }

    public void saveToken(String token) { prefs.edit().putString(KEY_TOKEN, token).apply(); }
    public String getToken() { return prefs.getString(KEY_TOKEN, null); }

    public void saveUserId(int id) { prefs.edit().putInt(KEY_USER_ID, id).apply(); }
    public int getUserId() { return prefs.getInt(KEY_USER_ID, 0); }

    public void saveRol(int rol) { prefs.edit().putInt(KEY_ROL, rol).apply(); }
    public int getRol() { return prefs.getInt(KEY_ROL, 0); }

    public void saveNombre(String nombre) { prefs.edit().putString(KEY_NOMBRE, nombre).apply(); }
    public String getNombre() { return prefs.getString(KEY_NOMBRE, ""); }

    public boolean isLoggedIn() { return getToken() != null; }

    public void clear() { prefs.edit().clear().apply(); }
}
