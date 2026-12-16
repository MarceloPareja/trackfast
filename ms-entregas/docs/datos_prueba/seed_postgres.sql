-- Esquema de referencia del microservicio de entregas.
-- La aplicación crea el esquema con EF Core (EnsureCreated) en Testing.
-- En Development, Staging y Production use migraciones o una carga controlada.
CREATE TABLE IF NOT EXISTS recorrido (
    id_recorrido uuid PRIMARY KEY,
    id_repartidor_ref uuid NOT NULL,
    fecha date NOT NULL,
    observaciones varchar(500),
    creado timestamp NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_recorrido_repartidor_fecha
    ON recorrido (id_repartidor_ref, fecha);

CREATE TABLE IF NOT EXISTS entrega (
    id_entrega uuid PRIMARY KEY,
    id_recorrido uuid NOT NULL REFERENCES recorrido(id_recorrido) ON DELETE CASCADE,
    id_paquete_ref uuid NOT NULL,
    id_cliente_ref uuid,
    estado varchar(32) NOT NULL,
    asignada timestamp NOT NULL,
    inicio timestamp,
    fin timestamp,
    codigo_confirmacion varchar(64) NOT NULL UNIQUE,
    codigo_rastreo varchar(64) NOT NULL UNIQUE DEFAULT (replace(gen_random_uuid()::text, '-', '') || replace(gen_random_uuid()::text, '-', ''))
);

CREATE INDEX IF NOT EXISTS ix_entrega_paquete ON entrega (id_paquete_ref);

CREATE TABLE IF NOT EXISTS estado_entrega (
    id_estado_entrega uuid PRIMARY KEY,
    id_entrega uuid NOT NULL REFERENCES entrega(id_entrega) ON DELETE CASCADE,
    estado_anterior varchar(32) NOT NULL,
    estado_nuevo varchar(32) NOT NULL,
    ocurrido timestamp NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_estado_entrega_entrega ON estado_entrega (id_entrega);

CREATE TABLE IF NOT EXISTS incidencia (
    id_incidencia uuid PRIMARY KEY,
    id_entrega uuid NOT NULL REFERENCES entrega(id_entrega) ON DELETE CASCADE,
    tipo varchar(64) NOT NULL,
    observaciones varchar(500),
    reportada timestamp NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_incidencia_entrega ON incidencia (id_entrega);

CREATE TABLE IF NOT EXISTS estado_paquete (
    id_estado_paquete uuid PRIMARY KEY,
    id_paquete_ref uuid NOT NULL,
    id_entrega_ref uuid,
    estado_anterior varchar(32) NOT NULL,
    estado_nuevo varchar(32) NOT NULL,
    ocurrido timestamp NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_estado_paquete_paquete ON estado_paquete (id_paquete_ref);
