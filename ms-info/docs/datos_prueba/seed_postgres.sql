-- ============================================================
-- Trackfast - Datos de prueba para PostgreSQL
-- Base de datos: trackfast | Esquema: public
-- Generado para los modelos de docs/05-datos y Modelo_Datos.md
--
-- ADVERTENCIA: este script elimina y recrea las tablas de prueba.
-- Contraseña de todas las cuentas de prueba: Trackfast123*
-- ============================================================

SET client_encoding = 'UTF8';

BEGIN;

CREATE EXTENSION IF NOT EXISTS pgcrypto;

DROP TABLE IF EXISTS estados_paquete CASCADE;
DROP TABLE IF EXISTS incidencias CASCADE;
DROP TABLE IF EXISTS estados_entrega CASCADE;
DROP TABLE IF EXISTS entregas CASCADE;
DROP TABLE IF EXISTS recorridos CASCADE;
DROP TABLE IF EXISTS paquetes CASCADE;
DROP TABLE IF EXISTS clientes CASCADE;
DROP TABLE IF EXISTS repartidores CASCADE;
DROP TABLE IF EXISTS cuentas CASCADE;
DROP TABLE IF EXISTS rol_permiso CASCADE;
DROP TABLE IF EXISTS permisos CASCADE;
DROP TABLE IF EXISTS roles CASCADE;

-- ------------------------- Autenticación -------------------------
CREATE TABLE roles (
  id_rol uuid PRIMARY KEY,
  nombre_rol varchar(32) NOT NULL UNIQUE
);

CREATE TABLE permisos (
  id_permiso uuid PRIMARY KEY,
  nombre_permiso varchar(64) NOT NULL UNIQUE
);

CREATE TABLE rol_permiso (
  id_rol uuid NOT NULL REFERENCES roles(id_rol) ON DELETE CASCADE,
  id_permiso uuid NOT NULL REFERENCES permisos(id_permiso) ON DELETE CASCADE,
  PRIMARY KEY (id_rol, id_permiso)
);

CREATE TABLE cuentas (
  id_cuenta uuid PRIMARY KEY,
  usuario varchar(64) NOT NULL UNIQUE,
  clave varchar(254) NOT NULL,
  correo varchar(128) NOT NULL UNIQUE,
  id_rol uuid NOT NULL REFERENCES roles(id_rol),
  activa boolean NOT NULL DEFAULT true,
  codigo_empleado_ref varchar(32),
  ultimo_inicio_sesion timestamptz NOT NULL
);

-- --------------------- Gestión de Información ---------------------
CREATE TABLE clientes (
  id_cliente uuid PRIMARY KEY,
  cedula varchar(20) NOT NULL UNIQUE,
  nombres varchar(150) NOT NULL,
  apellidos varchar(150) NOT NULL,
  correo varchar(150) NOT NULL,
  celular varchar(20) NOT NULL UNIQUE,
  direccion_entrega text NOT NULL,
  dir_latitud decimal(10, 8) NOT NULL,
  dir_longitud decimal(11, 8) NOT NULL,
  cod_identificacion varchar(100) NOT NULL UNIQUE
);

CREATE TABLE repartidores (
  id_repartidor uuid PRIMARY KEY,
  cod_empleado varchar(64) NOT NULL UNIQUE,
  cedula varchar(20) NOT NULL UNIQUE,
  nombres varchar(150) NOT NULL,
  apellidos varchar(150) NOT NULL,
  correo varchar(150) NOT NULL UNIQUE,
  celular varchar(20) NOT NULL UNIQUE,
  max_entregas integer NOT NULL CHECK (max_entregas > 0),
  disponible boolean NOT NULL DEFAULT true
);

CREATE TABLE paquetes (
  id_paquete uuid PRIMARY KEY,
  id_cliente uuid NOT NULL REFERENCES clientes(id_cliente),
  descripcion varchar(128) NOT NULL,
  detalle text NOT NULL,
  instrucc_adicionales text,
  cod_guia varchar(32) NOT NULL UNIQUE
);

-- --------------------------- Entregas ---------------------------
CREATE TABLE recorridos (
  id_recorrido uuid PRIMARY KEY,
  id_repartidor_ref uuid NOT NULL,
  fecha date NOT NULL,
  observaciones text
);

CREATE INDEX idx_recorridos_repartidor ON recorridos(id_repartidor_ref);
CREATE INDEX idx_recorridos_fecha ON recorridos(fecha);

CREATE TABLE entregas (
  id_entrega uuid PRIMARY KEY,
  id_recorrido_ref uuid NOT NULL REFERENCES recorridos(id_recorrido) ON DELETE CASCADE,
  id_paquete_ref uuid NOT NULL,
  repartidor_ref uuid NOT NULL,
  estado varchar(32) NOT NULL CHECK (estado IN ('Asignada', 'En progreso', 'Retrasada', 'Cancelada', 'Completada')),
  asignada timestamptz NOT NULL,
  inicio timestamptz,
  fin timestamptz,
  cod_confirmacion varchar(64) NOT NULL UNIQUE,
  cod_rastreo varchar(64) NOT NULL UNIQUE
);

CREATE INDEX idx_entregas_recorrido ON entregas(id_recorrido_ref);
CREATE INDEX idx_entregas_paquete ON entregas(id_paquete_ref);
CREATE INDEX idx_entregas_repartidor ON entregas(repartidor_ref);

CREATE TABLE estados_entrega (
  id_estado_entrega uuid PRIMARY KEY,
  id_entrega uuid NOT NULL REFERENCES entregas(id_entrega) ON DELETE CASCADE,
  estado_anterior varchar(32) CHECK (estado_anterior IS NULL OR estado_anterior IN ('Asignada', 'En progreso', 'Retrasada', 'Cancelada', 'Completada')),
  estado_actual varchar(32) NOT NULL CHECK (estado_actual IN ('Asignada', 'En progreso', 'Retrasada', 'Cancelada', 'Completada')),
  ocurrido timestamptz NOT NULL
);

CREATE INDEX idx_estados_entrega_entrega ON estados_entrega(id_entrega);

CREATE TABLE incidencias (
  id_incidencia uuid PRIMARY KEY,
  id_entrega uuid NOT NULL REFERENCES entregas(id_entrega) ON DELETE CASCADE,
  tipo varchar(64) NOT NULL,
  observaciones text,
  reportada timestamptz NOT NULL
);

CREATE INDEX idx_incidencias_entrega ON incidencias(id_entrega);

CREATE TABLE estados_paquete (
  id_estado_paquete uuid PRIMARY KEY,
  id_paquete_ref uuid NOT NULL,
  id_entrega_ref uuid REFERENCES entregas(id_entrega) ON DELETE SET NULL,
  estado_anterior varchar(32) CHECK (estado_anterior IS NULL OR estado_anterior IN ('Almacenado', 'Pendiente', 'En distribución', 'Dañado', 'Perdido', 'Entregado')),
  estado_actual varchar(32) NOT NULL CHECK (estado_actual IN ('Almacenado', 'Pendiente', 'En distribución', 'Dañado', 'Perdido', 'Entregado')),
  ocurrido timestamptz NOT NULL
);

CREATE INDEX idx_estados_paquete_paquete ON estados_paquete(id_paquete_ref);
CREATE INDEX idx_estados_paquete_entrega ON estados_paquete(id_entrega_ref);

-- --------------------------- Datos ---------------------------
INSERT INTO roles (id_rol, nombre_rol) VALUES
  ('10000000-0000-4000-8000-000000000001', 'Administrador'),
  ('10000000-0000-4000-8000-000000000002', 'Repartidor');

INSERT INTO permisos (id_permiso, nombre_permiso) VALUES
  ('11000000-0000-4000-8000-000000000001', 'clientes:gestionar'),
  ('11000000-0000-4000-8000-000000000002', 'repartidores:gestionar'),
  ('11000000-0000-4000-8000-000000000003', 'paquetes:gestionar'),
  ('11000000-0000-4000-8000-000000000004', 'entregas:gestionar'),
  ('11000000-0000-4000-8000-000000000005', 'recorridos:gestionar'),
  ('11000000-0000-4000-8000-000000000006', 'incidencias:reportar'),
  ('11000000-0000-4000-8000-000000000007', 'mapa:consultar'),
  ('11000000-0000-4000-8000-000000000008', 'cuentas:gestionar');

INSERT INTO rol_permiso (id_rol, id_permiso) VALUES
  ('10000000-0000-4000-8000-000000000001', '11000000-0000-4000-8000-000000000001'),
  ('10000000-0000-4000-8000-000000000001', '11000000-0000-4000-8000-000000000002'),
  ('10000000-0000-4000-8000-000000000001', '11000000-0000-4000-8000-000000000003'),
  ('10000000-0000-4000-8000-000000000001', '11000000-0000-4000-8000-000000000004'),
  ('10000000-0000-4000-8000-000000000001', '11000000-0000-4000-8000-000000000005'),
  ('10000000-0000-4000-8000-000000000001', '11000000-0000-4000-8000-000000000006'),
  ('10000000-0000-4000-8000-000000000001', '11000000-0000-4000-8000-000000000007'),
  ('10000000-0000-4000-8000-000000000001', '11000000-0000-4000-8000-000000000008'),
  ('10000000-0000-4000-8000-000000000002', '11000000-0000-4000-8000-000000000004'),
  ('10000000-0000-4000-8000-000000000002', '11000000-0000-4000-8000-000000000005'),
  ('10000000-0000-4000-8000-000000000002', '11000000-0000-4000-8000-000000000006'),
  ('10000000-0000-4000-8000-000000000002', '11000000-0000-4000-8000-000000000007');

INSERT INTO cuentas (id_cuenta, usuario, clave, correo, id_rol, activa, codigo_empleado_ref, ultimo_inicio_sesion) VALUES
  ('12000000-0000-4000-8000-000000000001', 'admin.trackfast', crypt('Trackfast123*', gen_salt('bf', 12)), 'admin@trackfast.test', '10000000-0000-4000-8000-000000000001', true, 'EMP-0001', '2026-12-01 07:55:00+00'),
  ('12000000-0000-4000-8000-000000000002', 'juan.perez', crypt('Trackfast123*', gen_salt('bf', 12)), 'juan.perez@trackfast.test', '10000000-0000-4000-8000-000000000002', true, 'EMP-1001', '2026-12-01 07:10:00+00'),
  ('12000000-0000-4000-8000-000000000003', 'maria.torres', crypt('Trackfast123*', gen_salt('bf', 12)), 'maria.torres@trackfast.test', '10000000-0000-4000-8000-000000000002', true, 'EMP-1002', '2026-12-01 08:10:00+00'),
  ('12000000-0000-4000-8000-000000000004', 'carlos.ramirez', crypt('Trackfast123*', gen_salt('bf', 12)), 'carlos.ramirez@trackfast.test', '10000000-0000-4000-8000-000000000002', false, 'EMP-1003', '2026-11-28 17:20:00+00'),
  ('12000000-0000-4000-8000-000000000005', 'ana.morales', crypt('Trackfast123*', gen_salt('bf', 12)), 'ana.morales@trackfast.test', '10000000-0000-4000-8000-000000000002', true, 'EMP-1004', '2026-12-01 10:10:00+00');

INSERT INTO repartidores (id_repartidor, cod_empleado, cedula, nombres, apellidos, correo, celular, max_entregas, disponible) VALUES
  ('20000000-0000-4000-8000-000000000001', 'EMP-1001', '1712345600', 'Juan Carlos', 'Pérez Andrade', 'juan.perez@trackfast.test', '0991234501', 8, true),
  ('20000000-0000-4000-8000-000000000002', 'EMP-1002', '1723456719', 'María Fernanda', 'Torres Loor', 'maria.torres@trackfast.test', '0991234502', 6, true),
  ('20000000-0000-4000-8000-000000000003', 'EMP-1003', '1734567827', 'Carlos Andrés', 'Ramírez Cedeño', 'carlos.ramirez@trackfast.test', '0991234503', 5, false),
  ('20000000-0000-4000-8000-000000000004', 'EMP-1004', '1745678936', 'Ana Belén', 'Morales Quishpe', 'ana.morales@trackfast.test', '0991234504', 7, true);

INSERT INTO clientes (id_cliente, cedula, nombres, apellidos, correo, celular, direccion_entrega, dir_latitud, dir_longitud, cod_identificacion) VALUES
  ('30000000-0000-4000-8000-000000000001', '1756789044', 'Sofía', 'Almeida Ruiz', 'sofia.almeida@example.com', '0992345601', 'Av. Amazonas N39-123 y Gaspar de Villarroel', -0.18070000, -78.48670000, 'A1B2C3D4E5F6'),
  ('30000000-0000-4000-8000-000000000002', '0102345659', 'Diego', 'Cárdenas Molina', 'diego.cardenas@example.com', '0992345602', 'Av. República E7-45 y Eloy Alfaro', -0.17450000, -78.48300000, 'B2C3D4E5F6A7'),
  ('30000000-0000-4000-8000-000000000003', '0923456768', 'Valeria', 'Ponce Herrera', 'valeria.ponce@example.com', '0992345603', 'Calle Orellana E9-12 y Reina Victoria', -0.16900000, -78.48950000, 'C3D4E5F6A7B8'),
  ('30000000-0000-4000-8000-000000000004', '1012345672', 'Andrés', 'Salazar Vega', 'andres.salazar@example.com', '0992345604', 'Av. 6 de Diciembre N24-56 y Colón', -0.20100000, -78.49000000, 'D4E5F6A7B8C9'),
  ('30000000-0000-4000-8000-000000000005', '1123456780', 'Camila', 'Rojas Pinto', 'camila.rojas@example.com', '0992345605', 'Av. Interoceánica km 12, Cumbayá', -0.20300000, -78.43500000, 'E5F6A7B8C9D0'),
  ('30000000-0000-4000-8000-000000000006', '1312345695', 'Martín', 'Guerrero León', 'martin.guerrero@example.com', '0992345606', 'Av. Maldonado y Cardenal de la Torre', -0.24400000, -78.52200000, 'F6A7B8C9D0E1'),
  ('30000000-0000-4000-8000-000000000007', '1412345702', 'Isabela', 'Vargas Núñez', 'isabela.vargas@example.com', '0992345607', 'Av. Quitumbe Ñan y Condor Ñan', -0.28900000, -78.55300000, 'A7B8C9D0E1F2'),
  ('30000000-0000-4000-8000-000000000008', '1512345818', 'Emilio', 'Herrera Cruz', 'emilio.herrera@example.com', '0992345608', 'Calle Los Shyris N34-120 y Naciones Unidas', -0.17600000, -78.47900000, 'B8C9D0E1F2A3'),
  ('8f3a2c71-64d9-4b2e-a5f1-9c02d7e63148', '0923456784', 'Valentina', 'Mora Cedeño', 'valentina.mora@example.com', '0991234567', 'Av. Francisco de Orellana y calle 12, junto al parque', -2.14560000, -79.89230000, 'K7Q2M9X4T1B8'),
  ('a47c9d12-3e86-4b51-8c20-7f6a1b35d902', '0918765439', 'Andrés', 'Paredes León', 'andres.paredes@example.com', '0987654321', 'Cdla. Kennedy Norte, mz. 204, villa 8', -2.15480000, -79.89910000, 'W3F8N5R2Y6C9'),
  ('c15b6e84-9a32-47d0-b613-2f8e5a41c709', '0954321873', 'Camila', 'Vera Zambrano', 'camila.vera@example.com', '0976543210', 'Urdesa Central, calle Bálsamos 315 y Las Monjas', -2.17120000, -79.91160000, 'H9D4P7V1S8L2');

INSERT INTO paquetes (id_paquete, id_cliente, descripcion, detalle, instrucc_adicionales, cod_guia) VALUES
  ('40000000-0000-4000-8000-000000000001', '30000000-0000-4000-8000-000000000001', 'Caja mediana', 'Documentos notariales y copias certificadas.', 'No doblar.', 'TF-2026-0001'),
  ('40000000-0000-4000-8000-000000000002', '30000000-0000-4000-8000-000000000002', 'Sobre manila', 'Contrato de arrendamiento con firmas.', NULL, 'TF-2026-0002'),
  ('40000000-0000-4000-8000-000000000003', '30000000-0000-4000-8000-000000000003', 'Caja frágil', 'Equipo de laboratorio con accesorios.', 'Mantener vertical.', 'TF-2026-0003'),
  ('40000000-0000-4000-8000-000000000004', '30000000-0000-4000-8000-000000000004', 'Paquete pequeño', 'Repuestos electrónicos y cables.', 'Conservar seco.', 'TF-2026-0004'),
  ('40000000-0000-4000-8000-000000000005', '30000000-0000-4000-8000-000000000005', 'Caja grande', 'Ropa, calzado y accesorios personales.', NULL, 'TF-2026-0005'),
  ('40000000-0000-4000-8000-000000000006', '30000000-0000-4000-8000-000000000006', 'Sobre acolchado', 'Medicamentos de temperatura controlada.', 'Mantener entre 2 y 8 °C.', 'TF-2026-0006'),
  ('40000000-0000-4000-8000-000000000007', '30000000-0000-4000-8000-000000000007', 'Caja mediana', 'Herramientas manuales y tornillería.', 'No apilar.', 'TF-2026-0007'),
  ('40000000-0000-4000-8000-000000000008', '30000000-0000-4000-8000-000000000008', 'Tubo de cartón', 'Planos arquitectónicos enrollados.', 'No doblar.', 'TF-2026-0008'),
  ('40000000-0000-4000-8000-000000000009', '30000000-0000-4000-8000-000000000001', 'Caja pequeña', 'Joyas y accesorios de valor.', 'Manejar con cuidado.', 'TF-2026-0009'),
  ('40000000-0000-4000-8000-000000000010', '30000000-0000-4000-8000-000000000003', 'Sobre', 'Documentos bancarios y estados de cuenta.', NULL, 'TF-2026-0010'),
  ('40000000-0000-4000-8000-000000000011', '30000000-0000-4000-8000-000000000006', 'Caja mediana', 'Libros y material educativo.', NULL, 'TF-2026-0011'),
  ('40000000-0000-4000-8000-000000000012', '30000000-0000-4000-8000-000000000008', 'Caja frágil', 'Instrumentos musicales pequeños.', 'Mantener vertical.', 'TF-2026-0012');

INSERT INTO recorridos (id_recorrido, id_repartidor_ref, fecha, observaciones) VALUES
  ('50000000-0000-4000-8000-000000000001', '20000000-0000-4000-8000-000000000001', '2026-11-30', 'Ruta completada: norte y centro de Quito.'),
  ('50000000-0000-4000-8000-000000000002', '20000000-0000-4000-8000-000000000002', '2026-12-01', 'Ruta en curso: centro y sur de Quito.'),
  ('50000000-0000-4000-8000-000000000003', '20000000-0000-4000-8000-000000000004', '2026-12-01', 'Ruta asignada pendiente de inicio.');

INSERT INTO entregas (id_entrega, id_recorrido_ref, id_paquete_ref, repartidor_ref, estado, asignada, inicio, fin, cod_confirmacion, cod_rastreo) VALUES
  ('60000000-0000-4000-8000-000000000001', '50000000-0000-4000-8000-000000000001', '40000000-0000-4000-8000-000000000001', '20000000-0000-4000-8000-000000000001', 'Completada', '2026-11-30 12:00:00+00', '2026-11-30 12:15:00+00', '2026-11-30 12:50:00+00', 'CONF-R1-0001', 'TRK-R1-0001'),
  ('60000000-0000-4000-8000-000000000002', '50000000-0000-4000-8000-000000000001', '40000000-0000-4000-8000-000000000002', '20000000-0000-4000-8000-000000000001', 'Completada', '2026-11-30 12:10:00+00', '2026-11-30 12:55:00+00', '2026-11-30 13:25:00+00', 'CONF-R1-0002', 'TRK-R1-0002'),
  ('60000000-0000-4000-8000-000000000003', '50000000-0000-4000-8000-000000000001', '40000000-0000-4000-8000-000000000003', '20000000-0000-4000-8000-000000000001', 'Completada', '2026-11-30 12:20:00+00', '2026-11-30 13:30:00+00', '2026-11-30 14:10:00+00', 'CONF-R1-0003', 'TRK-R1-0003'),
  ('60000000-0000-4000-8000-000000000004', '50000000-0000-4000-8000-000000000001', '40000000-0000-4000-8000-000000000004', '20000000-0000-4000-8000-000000000001', 'Cancelada', '2026-11-30 12:30:00+00', '2026-11-30 13:45:00+00', '2026-11-30 14:05:00+00', 'CONF-R1-0004', 'TRK-R1-0004'),
  ('60000000-0000-4000-8000-000000000005', '50000000-0000-4000-8000-000000000002', '40000000-0000-4000-8000-000000000005', '20000000-0000-4000-8000-000000000002', 'En progreso', '2026-12-01 12:00:00+00', '2026-12-01 12:20:00+00', NULL, 'CONF-R2-0001', 'TRK-R2-0001'),
  ('60000000-0000-4000-8000-000000000006', '50000000-0000-4000-8000-000000000002', '40000000-0000-4000-8000-000000000006', '20000000-0000-4000-8000-000000000002', 'Asignada', '2026-12-01 12:05:00+00', NULL, NULL, 'CONF-R2-0002', 'TRK-R2-0002'),
  ('60000000-0000-4000-8000-000000000007', '50000000-0000-4000-8000-000000000002', '40000000-0000-4000-8000-000000000007', '20000000-0000-4000-8000-000000000002', 'Retrasada', '2026-12-01 12:10:00+00', '2026-12-01 12:40:00+00', NULL, 'CONF-R2-0003', 'TRK-R2-0003'),
  ('60000000-0000-4000-8000-000000000008', '50000000-0000-4000-8000-000000000002', '40000000-0000-4000-8000-000000000008', '20000000-0000-4000-8000-000000000002', 'Asignada', '2026-12-01 12:15:00+00', NULL, NULL, 'CONF-R2-0004', 'TRK-R2-0004'),
  ('60000000-0000-4000-8000-000000000009', '50000000-0000-4000-8000-000000000003', '40000000-0000-4000-8000-000000000009', '20000000-0000-4000-8000-000000000004', 'Asignada', '2026-12-01 13:00:00+00', NULL, NULL, 'CONF-R3-0001', 'TRK-R3-0001'),
  ('60000000-0000-4000-8000-000000000010', '50000000-0000-4000-8000-000000000003', '40000000-0000-4000-8000-000000000010', '20000000-0000-4000-8000-000000000004', 'Asignada', '2026-12-01 13:05:00+00', NULL, NULL, 'CONF-R3-0002', 'TRK-R3-0002'),
  ('60000000-0000-4000-8000-000000000011', '50000000-0000-4000-8000-000000000003', '40000000-0000-4000-8000-000000000011', '20000000-0000-4000-8000-000000000004', 'Asignada', '2026-12-01 13:10:00+00', NULL, NULL, 'CONF-R3-0003', 'TRK-R3-0003'),
  ('60000000-0000-4000-8000-000000000012', '50000000-0000-4000-8000-000000000003', '40000000-0000-4000-8000-000000000012', '20000000-0000-4000-8000-000000000004', 'Asignada', '2026-12-01 13:15:00+00', NULL, NULL, 'CONF-R3-0004', 'TRK-R3-0004');

INSERT INTO estados_entrega (id_estado_entrega, id_entrega, estado_anterior, estado_actual, ocurrido) VALUES
  ('70000000-0000-4000-8000-000000000001', '60000000-0000-4000-8000-000000000001', NULL, 'Asignada', '2026-11-30 12:00:00+00'),
  ('70000000-0000-4000-8000-000000000002', '60000000-0000-4000-8000-000000000001', 'Asignada', 'En progreso', '2026-11-30 12:15:00+00'),
  ('70000000-0000-4000-8000-000000000003', '60000000-0000-4000-8000-000000000001', 'En progreso', 'Completada', '2026-11-30 12:50:00+00'),
  ('70000000-0000-4000-8000-000000000004', '60000000-0000-4000-8000-000000000002', NULL, 'Asignada', '2026-11-30 12:10:00+00'),
  ('70000000-0000-4000-8000-000000000005', '60000000-0000-4000-8000-000000000002', 'Asignada', 'En progreso', '2026-11-30 12:55:00+00'),
  ('70000000-0000-4000-8000-000000000006', '60000000-0000-4000-8000-000000000002', 'En progreso', 'Completada', '2026-11-30 13:25:00+00'),
  ('70000000-0000-4000-8000-000000000007', '60000000-0000-4000-8000-000000000003', NULL, 'Asignada', '2026-11-30 12:20:00+00'),
  ('70000000-0000-4000-8000-000000000008', '60000000-0000-4000-8000-000000000003', 'Asignada', 'En progreso', '2026-11-30 13:30:00+00'),
  ('70000000-0000-4000-8000-000000000009', '60000000-0000-4000-8000-000000000003', 'En progreso', 'Completada', '2026-11-30 14:10:00+00'),
  ('70000000-0000-4000-8000-000000000010', '60000000-0000-4000-8000-000000000004', NULL, 'Asignada', '2026-11-30 12:30:00+00'),
  ('70000000-0000-4000-8000-000000000011', '60000000-0000-4000-8000-000000000004', 'Asignada', 'En progreso', '2026-11-30 13:45:00+00'),
  ('70000000-0000-4000-8000-000000000012', '60000000-0000-4000-8000-000000000004', 'En progreso', 'Cancelada', '2026-11-30 14:05:00+00'),
  ('70000000-0000-4000-8000-000000000013', '60000000-0000-4000-8000-000000000005', NULL, 'Asignada', '2026-12-01 12:00:00+00'),
  ('70000000-0000-4000-8000-000000000014', '60000000-0000-4000-8000-000000000005', 'Asignada', 'En progreso', '2026-12-01 12:20:00+00'),
  ('70000000-0000-4000-8000-000000000015', '60000000-0000-4000-8000-000000000006', NULL, 'Asignada', '2026-12-01 12:05:00+00'),
  ('70000000-0000-4000-8000-000000000016', '60000000-0000-4000-8000-000000000007', NULL, 'Asignada', '2026-12-01 12:10:00+00'),
  ('70000000-0000-4000-8000-000000000017', '60000000-0000-4000-8000-000000000007', 'Asignada', 'En progreso', '2026-12-01 12:40:00+00'),
  ('70000000-0000-4000-8000-000000000018', '60000000-0000-4000-8000-000000000007', 'En progreso', 'Retrasada', '2026-12-01 13:05:00+00'),
  ('70000000-0000-4000-8000-000000000019', '60000000-0000-4000-8000-000000000008', NULL, 'Asignada', '2026-12-01 12:15:00+00'),
  ('70000000-0000-4000-8000-000000000020', '60000000-0000-4000-8000-000000000009', NULL, 'Asignada', '2026-12-01 13:00:00+00'),
  ('70000000-0000-4000-8000-000000000021', '60000000-0000-4000-8000-000000000010', NULL, 'Asignada', '2026-12-01 13:05:00+00'),
  ('70000000-0000-4000-8000-000000000022', '60000000-0000-4000-8000-000000000011', NULL, 'Asignada', '2026-12-01 13:10:00+00'),
  ('70000000-0000-4000-8000-000000000023', '60000000-0000-4000-8000-000000000012', NULL, 'Asignada', '2026-12-01 13:15:00+00');

INSERT INTO incidencias (id_incidencia, id_entrega, tipo, observaciones, reportada) VALUES
  ('80000000-0000-4000-8000-000000000001', '60000000-0000-4000-8000-000000000004', 'Robo', 'Reporte de robo del paquete durante el recorrido; se cancela la entrega.', '2026-11-30 13:55:00+00'),
  ('80000000-0000-4000-8000-000000000002', '60000000-0000-4000-8000-000000000007', 'Congestión vehicular', 'Tráfico intenso en Av. Maldonado; se estima un retraso de 25 minutos.', '2026-12-01 12:50:00+00'),
  ('80000000-0000-4000-8000-000000000003', '60000000-0000-4000-8000-000000000007', 'Vía cerrada', 'Cierre temporal por manifestación; se recalcula la ruta.', '2026-12-01 13:05:00+00'),
  ('80000000-0000-4000-8000-000000000004', '60000000-0000-4000-8000-000000000005', 'Clima peligroso', 'Lluvia intensa en Cumbayá; el repartidor reduce la velocidad.', '2026-12-01 12:35:00+00');

INSERT INTO estados_paquete (id_estado_paquete, id_paquete_ref, id_entrega_ref, estado_anterior, estado_actual, ocurrido) VALUES
  ('90000000-0000-4000-8000-000000000001', '40000000-0000-4000-8000-000000000001', NULL, NULL, 'Almacenado', '2026-11-29 10:00:00+00'),
  ('90000000-0000-4000-8000-000000000002', '40000000-0000-4000-8000-000000000001', '60000000-0000-4000-8000-000000000001', 'Almacenado', 'Pendiente', '2026-11-30 12:00:00+00'),
  ('90000000-0000-4000-8000-000000000003', '40000000-0000-4000-8000-000000000001', '60000000-0000-4000-8000-000000000001', 'Pendiente', 'En distribución', '2026-11-30 12:15:00+00'),
  ('90000000-0000-4000-8000-000000000004', '40000000-0000-4000-8000-000000000001', '60000000-0000-4000-8000-000000000001', 'En distribución', 'Entregado', '2026-11-30 12:50:00+00'),
  ('90000000-0000-4000-8000-000000000005', '40000000-0000-4000-8000-000000000002', NULL, NULL, 'Almacenado', '2026-11-29 10:05:00+00'),
  ('90000000-0000-4000-8000-000000000006', '40000000-0000-4000-8000-000000000002', '60000000-0000-4000-8000-000000000002', 'Almacenado', 'Pendiente', '2026-11-30 12:10:00+00'),
  ('90000000-0000-4000-8000-000000000007', '40000000-0000-4000-8000-000000000002', '60000000-0000-4000-8000-000000000002', 'Pendiente', 'En distribución', '2026-11-30 12:55:00+00'),
  ('90000000-0000-4000-8000-000000000008', '40000000-0000-4000-8000-000000000002', '60000000-0000-4000-8000-000000000002', 'En distribución', 'Entregado', '2026-11-30 13:25:00+00'),
  ('90000000-0000-4000-8000-000000000009', '40000000-0000-4000-8000-000000000003', NULL, NULL, 'Almacenado', '2026-11-29 10:10:00+00'),
  ('90000000-0000-4000-8000-000000000010', '40000000-0000-4000-8000-000000000003', '60000000-0000-4000-8000-000000000003', 'Almacenado', 'Pendiente', '2026-11-30 12:20:00+00'),
  ('90000000-0000-4000-8000-000000000011', '40000000-0000-4000-8000-000000000003', '60000000-0000-4000-8000-000000000003', 'Pendiente', 'En distribución', '2026-11-30 13:30:00+00'),
  ('90000000-0000-4000-8000-000000000012', '40000000-0000-4000-8000-000000000003', '60000000-0000-4000-8000-000000000003', 'En distribución', 'Entregado', '2026-11-30 14:10:00+00'),
  ('90000000-0000-4000-8000-000000000013', '40000000-0000-4000-8000-000000000004', NULL, NULL, 'Almacenado', '2026-11-29 10:15:00+00'),
  ('90000000-0000-4000-8000-000000000014', '40000000-0000-4000-8000-000000000004', '60000000-0000-4000-8000-000000000004', 'Almacenado', 'Pendiente', '2026-11-30 12:30:00+00'),
  ('90000000-0000-4000-8000-000000000015', '40000000-0000-4000-8000-000000000004', '60000000-0000-4000-8000-000000000004', 'Pendiente', 'En distribución', '2026-11-30 13:45:00+00'),
  ('90000000-0000-4000-8000-000000000016', '40000000-0000-4000-8000-000000000004', '60000000-0000-4000-8000-000000000004', 'En distribución', 'Perdido', '2026-11-30 13:55:00+00'),
  ('90000000-0000-4000-8000-000000000017', '40000000-0000-4000-8000-000000000005', NULL, NULL, 'Almacenado', '2026-11-29 10:20:00+00'),
  ('90000000-0000-4000-8000-000000000018', '40000000-0000-4000-8000-000000000005', '60000000-0000-4000-8000-000000000005', 'Almacenado', 'Pendiente', '2026-12-01 12:00:00+00'),
  ('90000000-0000-4000-8000-000000000019', '40000000-0000-4000-8000-000000000005', '60000000-0000-4000-8000-000000000005', 'Pendiente', 'En distribución', '2026-12-01 12:20:00+00'),
  ('90000000-0000-4000-8000-000000000020', '40000000-0000-4000-8000-000000000006', NULL, NULL, 'Almacenado', '2026-11-29 10:25:00+00'),
  ('90000000-0000-4000-8000-000000000021', '40000000-0000-4000-8000-000000000006', '60000000-0000-4000-8000-000000000006', 'Almacenado', 'Pendiente', '2026-12-01 12:05:00+00'),
  ('90000000-0000-4000-8000-000000000022', '40000000-0000-4000-8000-000000000007', NULL, NULL, 'Almacenado', '2026-11-29 10:30:00+00'),
  ('90000000-0000-4000-8000-000000000023', '40000000-0000-4000-8000-000000000007', '60000000-0000-4000-8000-000000000007', 'Almacenado', 'Pendiente', '2026-12-01 12:10:00+00'),
  ('90000000-0000-4000-8000-000000000024', '40000000-0000-4000-8000-000000000007', '60000000-0000-4000-8000-000000000007', 'Pendiente', 'En distribución', '2026-12-01 12:40:00+00'),
  ('90000000-0000-4000-8000-000000000025', '40000000-0000-4000-8000-000000000008', NULL, NULL, 'Almacenado', '2026-11-29 10:35:00+00'),
  ('90000000-0000-4000-8000-000000000026', '40000000-0000-4000-8000-000000000008', '60000000-0000-4000-8000-000000000008', 'Almacenado', 'Pendiente', '2026-12-01 12:15:00+00'),
  ('90000000-0000-4000-8000-000000000027', '40000000-0000-4000-8000-000000000009', NULL, NULL, 'Almacenado', '2026-11-29 10:40:00+00'),
  ('90000000-0000-4000-8000-000000000028', '40000000-0000-4000-8000-000000000009', '60000000-0000-4000-8000-000000000009', 'Almacenado', 'Pendiente', '2026-12-01 13:00:00+00'),
  ('90000000-0000-4000-8000-000000000029', '40000000-0000-4000-8000-000000000010', NULL, NULL, 'Almacenado', '2026-11-29 10:45:00+00'),
  ('90000000-0000-4000-8000-000000000030', '40000000-0000-4000-8000-000000000010', '60000000-0000-4000-8000-000000000010', 'Almacenado', 'Pendiente', '2026-12-01 13:05:00+00'),
  ('90000000-0000-4000-8000-000000000031', '40000000-0000-4000-8000-000000000011', NULL, NULL, 'Almacenado', '2026-11-29 10:50:00+00'),
  ('90000000-0000-4000-8000-000000000032', '40000000-0000-4000-8000-000000000011', '60000000-0000-4000-8000-000000000011', 'Almacenado', 'Pendiente', '2026-12-01 13:10:00+00'),
  ('90000000-0000-4000-8000-000000000033', '40000000-0000-4000-8000-000000000012', NULL, NULL, 'Almacenado', '2026-11-29 10:55:00+00'),
  ('90000000-0000-4000-8000-000000000034', '40000000-0000-4000-8000-000000000012', '60000000-0000-4000-8000-000000000012', 'Almacenado', 'Pendiente', '2026-12-01 13:15:00+00');

COMMIT;

-- ============================================================
-- Verificación sugerida (ejecutar manualmente si se desea)
-- ============================================================
-- SELECT 'roles' AS tabla, count(*) FROM roles
-- UNION ALL SELECT 'permisos', count(*) FROM permisos
-- UNION ALL SELECT 'rol_permiso', count(*) FROM rol_permiso
-- UNION ALL SELECT 'cuentas', count(*) FROM cuentas
-- UNION ALL SELECT 'repartidores', count(*) FROM repartidores
-- UNION ALL SELECT 'clientes', count(*) FROM clientes
-- UNION ALL SELECT 'paquetes', count(*) FROM paquetes
-- UNION ALL SELECT 'recorridos', count(*) FROM recorridos
-- UNION ALL SELECT 'entregas', count(*) FROM entregas
-- UNION ALL SELECT 'estados_entrega', count(*) FROM estados_entrega
-- UNION ALL SELECT 'incidencias', count(*) FROM incidencias
-- UNION ALL SELECT 'estados_paquete', count(*) FROM estados_paquete;

-- SELECT e.id_entrega, e.estado, p.cod_guia, c.nombres, c.apellidos
-- FROM entregas e
-- JOIN paquetes p ON p.id_paquete = e.id_paquete_ref
-- JOIN clientes c ON c.id_cliente = p.id_cliente
-- ORDER BY e.asignada;
