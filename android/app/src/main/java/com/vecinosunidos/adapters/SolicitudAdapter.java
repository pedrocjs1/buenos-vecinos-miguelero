package com.vecinosunidos.adapters;

import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.Button;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.recyclerview.widget.RecyclerView;

import com.vecinosunidos.R;
import com.vecinosunidos.models.Solicitud;

import java.util.List;

public class SolicitudAdapter extends RecyclerView.Adapter<SolicitudAdapter.VH> {

    public interface OnAccion {
        void onAceptar(Solicitud s);
        void onCancelar(Solicitud s);
        void onAtender(Solicitud s);
    }

    private final List<? extends Solicitud> items;
    private final boolean modoVoluntario;
    private final OnAccion listener;

    public SolicitudAdapter(List<? extends Solicitud> items, boolean modoVoluntario, OnAccion listener) {
        this.items = items;
        this.modoVoluntario = modoVoluntario;
        this.listener = listener;
    }

    @NonNull
    @Override
    public VH onCreateViewHolder(@NonNull ViewGroup parent, int viewType) {
        View v = LayoutInflater.from(parent.getContext()).inflate(R.layout.item_solicitud, parent, false);
        return new VH(v);
    }

    @Override
    public void onBindViewHolder(@NonNull VH h, int position) {
        Solicitud s = items.get(position);
        h.titulo.setText(s.titulo);
        h.descripcion.setText(s.descripcion);
        h.estado.setText("Estado: " + s.estadoTexto());
        h.solicitante.setText("Solicitante: " + (s.usuarioSolicitanteNombre != null ? s.usuarioSolicitanteNombre : "-"));

        if (modoVoluntario && s.estado == 1) {
            h.btnAceptar.setVisibility(View.VISIBLE);
            h.btnAceptar.setOnClickListener(v -> { if (listener != null) listener.onAceptar(s); });
        } else {
            h.btnAceptar.setVisibility(View.GONE);
        }

        if (modoVoluntario && s.estado == 2) {
            h.btnAtender.setVisibility(View.VISIBLE);
            h.btnAtender.setOnClickListener(v -> { if (listener != null) listener.onAtender(s); });
        } else {
            h.btnAtender.setVisibility(View.GONE);
        }

        if (!modoVoluntario && (s.estado == 1 || s.estado == 2)) {
            h.btnCancelar.setVisibility(View.VISIBLE);
            h.btnCancelar.setOnClickListener(v -> { if (listener != null) listener.onCancelar(s); });
        } else {
            h.btnCancelar.setVisibility(View.GONE);
        }
    }

    @Override
    public int getItemCount() { return items.size(); }

    static class VH extends RecyclerView.ViewHolder {
        TextView titulo, descripcion, estado, solicitante;
        Button btnAceptar, btnCancelar, btnAtender;
        VH(View v) {
            super(v);
            titulo = v.findViewById(R.id.tvTitulo);
            descripcion = v.findViewById(R.id.tvDescripcion);
            estado = v.findViewById(R.id.tvEstado);
            solicitante = v.findViewById(R.id.tvSolicitante);
            btnAceptar = v.findViewById(R.id.btnAceptar);
            btnCancelar = v.findViewById(R.id.btnCancelar);
            btnAtender = v.findViewById(R.id.btnAtender);
        }
    }
}
