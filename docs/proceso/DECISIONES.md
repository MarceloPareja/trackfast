# Hoja de decisiones
| **Decisión** | **Proyecto Trackfast** |
| :--- | :--- |
| **Problema y usuario principal** | Monitoreo del progreso de entregas en tiempo real; lo usan los clientes |
| **Nombre del paquete base** | ec.edu.espe.trackfast |
| **Entidad principal de este avance (del modelo E-R)** | Cliente |
| **Atributos (mínimo 4) y tipo** | - cédula (String)<br>- nombres (String)<br>- apellidos (String)<br>- correo (String)<br>- celular (String) |
| **Atributo único o estado** | - direccion (Texto)<br>- dir_latitud (Decimal)<br>- dir_longitud (Decimal)<br>- cod_verificacion (String) |
| **Validaciones de entrada (mínimo 2)** | - Cédula ecuatoriana válida y única.<br>- Celular único<br>- Valores de longitud y latitud válidos |
| **Regla de negocio (de la propuesta o de un caso de uso)** | - La cédula no se va a repetir<br>- El cliente debe proporcionar una ubicación dentro del Ecuador.<br>- El código de cliente debe ser único y aleatorio por seguridad. |
| **Casos de uso que cubre** | - CU03 (Gestionar información de clientes)<br>- CU15 (Gestionar código de verificación) |
| **Endpoints** | /api/informacion/clientes/<br>- GET - Obtiene todos los clientes<br>- POST - Crea un nuevo cliente<br>- {:id} GET - Obtiene cliente por id.<br>- {:cedula} GET - Obtiene cliente por cédula<br>- {:id} PATCH - Modifica por id.<br>- {:id} DELETE - Elimina el cliente por id<br>- {:id}/verificar POST - Envía un código de identidad y lo verifica con el del cliente. |
| **Datos de ejemplo (3 registros)** | - **Cliente 1:** id_cliente: `8f3a2c71-64d9-4b2e-a5f1-9c02d7e63148`; cédula: `0923456784`; nombres: `Valentina`; apellidos: `Mora Cedeño`; correo: `valentina.mora@example.com`; celular: `0991234567`; dirección: `Av. Francisco de Orellana y calle 12, junto al parque`; latitud: `-2.1456`; longitud: `-79.8923`; código de identificación: `K7Q2M9X4T1B8`<br>- **Cliente 2:** id_cliente: `a47c9d12-3e86-4b51-8c20-7f6a1b35d902`; cédula: `0918765439`; nombres: `Andrés`; apellidos: `Paredes León`; correo: `andres.paredes@example.com`; celular: `0987654321`; dirección: `Cdla. Kennedy Norte, mz. 204, villa 8`; latitud: `-2.1548`; longitud: `-79.8991`; código de identificación: `W3F8N5R2Y6C9`<br>- **Cliente 3:** id_cliente: `c15b6e84-9a32-47d0-b613-2f8e5a41c709`; cédula: `0954321873`; nombres: `Camila`; apellidos: `Vera Zambrano`; correo: `camila.vera@example.com`; celular: `0976543210`; dirección: `Urdesa Central, calle Bálsamos 315 y Las Monjas`; latitud: `-2.1712`; longitud: `-79.9116`; código de identificación: `H9D4P7V1S8L2` |
| **Operación central (solo nombrarla; es la entrega final)** | Asignar paquetes al cliente, y verificar su identidad con su código. |
