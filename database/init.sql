-- =========================================================
-- Vecinos Unidos - script de inicialización de base de datos
-- MySQL 8.x
-- Ejecutar como root: mysql -u root -p < database/init.sql
-- =========================================================

CREATE DATABASE IF NOT EXISTS `vecinos_unidos`
    DEFAULT CHARACTER SET utf8mb4
    DEFAULT COLLATE utf8mb4_unicode_ci;

USE `vecinos_unidos`;

-- ---------------------------------------------------------
-- Tabla: usuarios
-- Rol: 1 = Voluntario, 2 = Solicitante
-- ---------------------------------------------------------
CREATE TABLE IF NOT EXISTS `usuarios` (
    `Id`                  INT            NOT NULL AUTO_INCREMENT,
    `Nombre`              VARCHAR(100)   NOT NULL,
    `Email`               VARCHAR(150)   NOT NULL,
    `PasswordHash`        VARCHAR(255)   NOT NULL,
    `Telefono`            VARCHAR(30)    NULL,
    `Rol`                 INT            NOT NULL,
    `FechaRegistro`       DATETIME(6)    NOT NULL,
    `PromedioReputacion`  DOUBLE         NOT NULL DEFAULT 0,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `IX_usuarios_Email` (`Email`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------
-- Tabla: solicitudes
-- Estado: 1 = Pendiente, 2 = Aceptada, 3 = Atendida, 4 = Cancelada
-- ---------------------------------------------------------
CREATE TABLE IF NOT EXISTS `solicitudes` (
    `Id`                      INT            NOT NULL AUTO_INCREMENT,
    `Titulo`                  VARCHAR(150)   NOT NULL,
    `Descripcion`             VARCHAR(2000)  NOT NULL,
    `Latitud`                 DOUBLE         NOT NULL,
    `Longitud`                DOUBLE         NOT NULL,
    `Estado`                  INT            NOT NULL,
    `FechaCreacion`           DATETIME(6)    NOT NULL,
    `UsuarioSolicitanteId`    INT            NOT NULL,
    `VoluntarioAsignadoId`    INT            NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_solicitudes_Estado` (`Estado`),
    KEY `IX_solicitudes_LatLng` (`Latitud`, `Longitud`),
    KEY `IX_solicitudes_UsuarioSolicitanteId` (`UsuarioSolicitanteId`),
    KEY `IX_solicitudes_VoluntarioAsignadoId` (`VoluntarioAsignadoId`),
    CONSTRAINT `FK_solicitudes_usuarios_Solicitante`
        FOREIGN KEY (`UsuarioSolicitanteId`) REFERENCES `usuarios` (`Id`)
        ON DELETE RESTRICT,
    CONSTRAINT `FK_solicitudes_usuarios_Voluntario`
        FOREIGN KEY (`VoluntarioAsignadoId`) REFERENCES `usuarios` (`Id`)
        ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ---------------------------------------------------------
-- Tabla: resenas
-- Rating: 1 a 5
-- ---------------------------------------------------------
CREATE TABLE IF NOT EXISTS `resenas` (
    `Id`               INT            NOT NULL AUTO_INCREMENT,
    `Rating`           INT            NOT NULL,
    `Comentario`       VARCHAR(1000)  NULL,
    `FechaCreacion`    DATETIME(6)    NOT NULL,
    `AutorId`          INT            NOT NULL,
    `DestinatarioId`   INT            NOT NULL,
    `SolicitudId`      INT            NOT NULL,
    PRIMARY KEY (`Id`),
    KEY `IX_resenas_DestinatarioId` (`DestinatarioId`),
    KEY `IX_resenas_AutorId` (`AutorId`),
    KEY `IX_resenas_SolicitudId` (`SolicitudId`),
    CONSTRAINT `FK_resenas_usuarios_Autor`
        FOREIGN KEY (`AutorId`) REFERENCES `usuarios` (`Id`)
        ON DELETE RESTRICT,
    CONSTRAINT `FK_resenas_usuarios_Destinatario`
        FOREIGN KEY (`DestinatarioId`) REFERENCES `usuarios` (`Id`)
        ON DELETE RESTRICT,
    CONSTRAINT `FK_resenas_solicitudes_Solicitud`
        FOREIGN KEY (`SolicitudId`) REFERENCES `solicitudes` (`Id`)
        ON DELETE CASCADE,
    CONSTRAINT `CK_resenas_rating` CHECK (`Rating` BETWEEN 1 AND 5)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
