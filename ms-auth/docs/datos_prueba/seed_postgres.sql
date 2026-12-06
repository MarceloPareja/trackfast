-- Esquema de referencia del microservicio de autenticación.
-- La aplicación crea el esquema con EF Core (EnsureCreated) en Testing.
-- En Development, Staging y Production use migraciones o una carga controlada.
CREATE TABLE IF NOT EXISTS rol (
    id_rol uuid PRIMARY KEY,
    nombre varchar(32) NOT NULL UNIQUE,
    descripcion varchar(254)
);

CREATE TABLE IF NOT EXISTS permiso (
    id_permiso uuid PRIMARY KEY,
    codigo varchar(64) NOT NULL UNIQUE,
    descripcion varchar(254)
);

CREATE TABLE IF NOT EXISTS cuenta (
    id_cuenta uuid PRIMARY KEY,
    usuario varchar(64) NOT NULL UNIQUE,
    hash_clave varchar(512) NOT NULL,
    correo varchar(254) NOT NULL UNIQUE,
    id_rol uuid NOT NULL REFERENCES rol(id_rol),
    activa boolean NOT NULL DEFAULT true,
    codigo_empleado_ref varchar(32),
    ultimo_inicio_sesion timestamp,
    creada timestamp NOT NULL
);

CREATE TABLE IF NOT EXISTS rol_permiso (
    id_rol uuid NOT NULL REFERENCES rol(id_rol) ON DELETE CASCADE,
    id_permiso uuid NOT NULL REFERENCES permiso(id_permiso) ON DELETE CASCADE,
    PRIMARY KEY (id_rol, id_permiso)
);

CREATE TABLE IF NOT EXISTS refresh_token (
    id_token uuid PRIMARY KEY,
    id_cuenta uuid NOT NULL REFERENCES cuenta(id_cuenta) ON DELETE CASCADE,
    hash_token varchar(128) NOT NULL UNIQUE,
    creado timestamp NOT NULL,
    expira timestamp NOT NULL,
    revocado timestamp
);
