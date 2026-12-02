// ============================================================
// Trackfast - Datos de prueba para MongoDB
// Base de datos: trackfast
// Colecciones: ubicaciones, trazas
//
// Uso:
// mongosh "mongodb://trackfast:trackfast_dev@localhost:27017/trackfast?authSource=admin" seed_mongo.js
// ============================================================

const trackfast = db.getSiblingDB('trackfast');

// Script repetible: elimina y recrea las colecciones de prueba.
trackfast.ubicaciones.drop();
trackfast.trazas.drop();

trackfast.createCollection('ubicaciones');
trackfast.createCollection('trazas');

// --------------------------- Ubicaciones ---------------------------
trackfast.ubicaciones.insertMany([
  { "_id": "a0000000-0000-4000-8000-000000000001", "punto": { "type": "Point", "coordinates": [-78.48664, -0.1807] }, "capturada": ISODate("2026-11-30T12:10:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000002", "punto": { "type": "Point", "coordinates": [-78.486927, -0.179861] }, "capturada": ISODate("2026-11-30T12:14:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000003", "punto": { "type": "Point", "coordinates": [-78.48708, -0.179155] }, "capturada": ISODate("2026-11-30T12:18:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000004", "punto": { "type": "Point", "coordinates": [-78.487211, -0.178416] }, "capturada": ISODate("2026-11-30T12:22:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000005", "punto": { "type": "Point", "coordinates": [-78.487505, -0.17755] }, "capturada": ISODate("2026-11-30T12:26:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000006", "punto": { "type": "Point", "coordinates": [-78.487604, -0.176752] }, "capturada": ISODate("2026-11-30T12:30:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000007", "punto": { "type": "Point", "coordinates": [-78.4878, -0.176062] }, "capturada": ISODate("2026-11-30T12:34:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000008", "punto": { "type": "Point", "coordinates": [-78.488062, -0.175277] }, "capturada": ISODate("2026-11-30T12:38:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000009", "punto": { "type": "Point", "coordinates": [-78.488139, -0.174408] }, "capturada": ISODate("2026-11-30T12:42:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000010", "punto": { "type": "Point", "coordinates": [-78.488397, -0.173656] }, "capturada": ISODate("2026-11-30T12:46:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000011", "punto": { "type": "Point", "coordinates": [-78.488599, -0.172958] }, "capturada": ISODate("2026-11-30T12:50:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000012", "punto": { "type": "Point", "coordinates": [-78.488694, -0.172129] }, "capturada": ISODate("2026-11-30T12:54:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000013", "punto": { "type": "Point", "coordinates": [-78.488987, -0.17128] }, "capturada": ISODate("2026-11-30T12:58:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000014", "punto": { "type": "Point", "coordinates": [-78.489123, -0.170567] }, "capturada": ISODate("2026-11-30T13:02:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000015", "punto": { "type": "Point", "coordinates": [-78.489271, -0.169838] }, "capturada": ISODate("2026-11-30T13:06:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000016", "punto": { "type": "Point", "coordinates": [-78.48956, -0.168978] }, "capturada": ISODate("2026-11-30T13:10:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000017", "punto": { "type": "Point", "coordinates": [-78.485829, -0.171214] }, "capturada": ISODate("2026-11-30T13:14:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000018", "punto": { "type": "Point", "coordinates": [-78.482223, -0.173568] }, "capturada": ISODate("2026-11-30T13:18:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000019", "punto": { "type": "Point", "coordinates": [-78.478651, -0.175844] }, "capturada": ISODate("2026-11-30T13:22:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000020", "punto": { "type": "Point", "coordinates": [-78.474909, -0.17802] }, "capturada": ISODate("2026-11-30T13:26:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000021", "punto": { "type": "Point", "coordinates": [-78.471359, -0.180302] }, "capturada": ISODate("2026-11-30T13:30:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000022", "punto": { "type": "Point", "coordinates": [-78.467723, -0.182655] }, "capturada": ISODate("2026-11-30T13:34:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000023", "punto": { "type": "Point", "coordinates": [-78.46401, -0.184884] }, "capturada": ISODate("2026-11-30T13:38:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000024", "punto": { "type": "Point", "coordinates": [-78.460486, -0.187074] }, "capturada": ISODate("2026-11-30T13:42:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000025", "punto": { "type": "Point", "coordinates": [-78.456787, -0.189398] }, "capturada": ISODate("2026-11-30T13:46:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000026", "punto": { "type": "Point", "coordinates": [-78.453132, -0.191726] }, "capturada": ISODate("2026-11-30T13:50:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000027", "punto": { "type": "Point", "coordinates": [-78.449593, -0.19392] }, "capturada": ISODate("2026-11-30T13:54:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000028", "punto": { "type": "Point", "coordinates": [-78.445855, -0.196144] }, "capturada": ISODate("2026-11-30T13:58:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000029", "punto": { "type": "Point", "coordinates": [-78.442267, -0.198494] }, "capturada": ISODate("2026-11-30T14:02:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000030", "punto": { "type": "Point", "coordinates": [-78.438678, -0.200783] }, "capturada": ISODate("2026-11-30T14:06:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000031", "punto": { "type": "Point", "coordinates": [-78.435, -0.203] }, "capturada": ISODate("2026-11-30T14:10:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000032", "punto": { "type": "Point", "coordinates": [-78.48664, -0.1807] }, "capturada": ISODate("2026-12-01T12:15:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000033", "punto": { "type": "Point", "coordinates": [-78.488227, -0.183127] }, "capturada": ISODate("2026-12-01T12:16:30.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000034", "punto": { "type": "Point", "coordinates": [-78.48968, -0.185689] }, "capturada": ISODate("2026-12-01T12:18:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000035", "punto": { "type": "Point", "coordinates": [-78.491111, -0.188216] }, "capturada": ISODate("2026-12-01T12:19:30.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000036", "punto": { "type": "Point", "coordinates": [-78.492705, -0.190617] }, "capturada": ISODate("2026-12-01T12:21:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000037", "punto": { "type": "Point", "coordinates": [-78.494104, -0.193085] }, "capturada": ISODate("2026-12-01T12:22:30.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000038", "punto": { "type": "Point", "coordinates": [-78.4956, -0.195662] }, "capturada": ISODate("2026-12-01T12:24:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000039", "punto": { "type": "Point", "coordinates": [-78.497162, -0.198144] }, "capturada": ISODate("2026-12-01T12:25:30.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000040", "punto": { "type": "Point", "coordinates": [-78.498539, -0.200542] }, "capturada": ISODate("2026-12-01T12:27:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000041", "punto": { "type": "Point", "coordinates": [-78.500097, -0.203056] }, "capturada": ISODate("2026-12-01T12:28:30.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000042", "punto": { "type": "Point", "coordinates": [-78.501599, -0.205624] }, "capturada": ISODate("2026-12-01T12:30:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000043", "punto": { "type": "Point", "coordinates": [-78.502994, -0.208062] }, "capturada": ISODate("2026-12-01T12:31:30.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000044", "punto": { "type": "Point", "coordinates": [-78.504587, -0.21048] }, "capturada": ISODate("2026-12-01T12:33:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000045", "punto": { "type": "Point", "coordinates": [-78.506023, -0.213033] }, "capturada": ISODate("2026-12-01T12:34:30.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000046", "punto": { "type": "Point", "coordinates": [-78.507471, -0.215572] }, "capturada": ISODate("2026-12-01T12:36:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000047", "punto": { "type": "Point", "coordinates": [-78.50906, -0.217978] }, "capturada": ISODate("2026-12-01T12:37:30.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000048", "punto": { "type": "Point", "coordinates": [-78.511896, -0.222681] }, "capturada": ISODate("2026-12-01T12:39:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000049", "punto": { "type": "Point", "coordinates": [-78.514857, -0.227502] }, "capturada": ISODate("2026-12-01T12:40:30.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000050", "punto": { "type": "Point", "coordinates": [-78.517851, -0.232244] }, "capturada": ISODate("2026-12-01T12:42:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000051", "punto": { "type": "Point", "coordinates": [-78.520676, -0.236887] }, "capturada": ISODate("2026-12-01T12:43:30.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000052", "punto": { "type": "Point", "coordinates": [-78.523693, -0.241635] }, "capturada": ISODate("2026-12-01T12:45:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000053", "punto": { "type": "Point", "coordinates": [-78.526623, -0.246455] }, "capturada": ISODate("2026-12-01T12:46:30.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000054", "punto": { "type": "Point", "coordinates": [-78.529477, -0.251151] }, "capturada": ISODate("2026-12-01T12:48:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000055", "punto": { "type": "Point", "coordinates": [-78.532519, -0.255808] }, "capturada": ISODate("2026-12-01T12:49:30.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000056", "punto": { "type": "Point", "coordinates": [-78.535387, -0.260598] }, "capturada": ISODate("2026-12-01T12:51:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000057", "punto": { "type": "Point", "coordinates": [-78.538298, -0.265393] }, "capturada": ISODate("2026-12-01T12:52:30.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000058", "punto": { "type": "Point", "coordinates": [-78.541326, -0.270054] }, "capturada": ISODate("2026-12-01T12:54:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000059", "punto": { "type": "Point", "coordinates": [-78.544155, -0.274744] }, "capturada": ISODate("2026-12-01T12:55:30.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000060", "punto": { "type": "Point", "coordinates": [-78.547133, -0.279561] }, "capturada": ISODate("2026-12-01T12:57:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000061", "punto": { "type": "Point", "coordinates": [-78.550112, -0.284316] }, "capturada": ISODate("2026-12-01T12:58:30.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000062", "punto": { "type": "Point", "coordinates": [-78.553, -0.289] }, "capturada": ISODate("2026-12-01T13:00:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000063", "punto": { "type": "Point", "coordinates": [-78.48664, -0.1807] }, "capturada": ISODate("2026-12-01T13:05:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000064", "punto": { "type": "Point", "coordinates": [-78.48696, -0.181994] }, "capturada": ISODate("2026-12-01T13:06:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000065", "punto": { "type": "Point", "coordinates": [-78.487147, -0.183422] }, "capturada": ISODate("2026-12-01T13:07:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000066", "punto": { "type": "Point", "coordinates": [-78.487311, -0.184816] }, "capturada": ISODate("2026-12-01T13:08:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000067", "punto": { "type": "Point", "coordinates": [-78.487638, -0.186084] }, "capturada": ISODate("2026-12-01T13:09:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000068", "punto": { "type": "Point", "coordinates": [-78.487771, -0.187419] }, "capturada": ISODate("2026-12-01T13:10:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000069", "punto": { "type": "Point", "coordinates": [-78.488, -0.188862] }, "capturada": ISODate("2026-12-01T13:11:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000070", "punto": { "type": "Point", "coordinates": [-78.488295, -0.19021] }, "capturada": ISODate("2026-12-01T13:12:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000071", "punto": { "type": "Point", "coordinates": [-78.488406, -0.191475] }, "capturada": ISODate("2026-12-01T13:13:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000072", "punto": { "type": "Point", "coordinates": [-78.488697, -0.192856] }, "capturada": ISODate("2026-12-01T13:14:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000073", "punto": { "type": "Point", "coordinates": [-78.488932, -0.194291] }, "capturada": ISODate("2026-12-01T13:15:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000074", "punto": { "type": "Point", "coordinates": [-78.489061, -0.195596] }, "capturada": ISODate("2026-12-01T13:16:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000075", "punto": { "type": "Point", "coordinates": [-78.489387, -0.19688] }, "capturada": ISODate("2026-12-01T13:17:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000076", "punto": { "type": "Point", "coordinates": [-78.489557, -0.1983] }, "capturada": ISODate("2026-12-01T13:18:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000077", "punto": { "type": "Point", "coordinates": [-78.489738, -0.199705] }, "capturada": ISODate("2026-12-01T13:19:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000078", "punto": { "type": "Point", "coordinates": [-78.49006, -0.200978] }, "capturada": ISODate("2026-12-01T13:20:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000079", "punto": { "type": "Point", "coordinates": [-78.491429, -0.202214] }, "capturada": ISODate("2026-12-01T13:21:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000080", "punto": { "type": "Point", "coordinates": [-78.492923, -0.203568] }, "capturada": ISODate("2026-12-01T13:22:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000081", "punto": { "type": "Point", "coordinates": [-78.494451, -0.204844] }, "capturada": ISODate("2026-12-01T13:23:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000082", "punto": { "type": "Point", "coordinates": [-78.495809, -0.20602] }, "capturada": ISODate("2026-12-01T13:24:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000083", "punto": { "type": "Point", "coordinates": [-78.497359, -0.207302] }, "capturada": ISODate("2026-12-01T13:25:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000084", "punto": { "type": "Point", "coordinates": [-78.498823, -0.208655] }, "capturada": ISODate("2026-12-01T13:26:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000085", "punto": { "type": "Point", "coordinates": [-78.50021, -0.209884] }, "capturada": ISODate("2026-12-01T13:27:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000086", "punto": { "type": "Point", "coordinates": [-78.501786, -0.211074] }, "capturada": ISODate("2026-12-01T13:28:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000087", "punto": { "type": "Point", "coordinates": [-78.503187, -0.212398] }, "capturada": ISODate("2026-12-01T13:29:00.000Z"), "precision_metros": 5 },
  { "_id": "a0000000-0000-4000-8000-000000000088", "punto": { "type": "Point", "coordinates": [-78.504632, -0.213726] }, "capturada": ISODate("2026-12-01T13:30:00.000Z"), "precision_metros": 6 },
  { "_id": "a0000000-0000-4000-8000-000000000089", "punto": { "type": "Point", "coordinates": [-78.506193, -0.21492] }, "capturada": ISODate("2026-12-01T13:31:00.000Z"), "precision_metros": 7 },
  { "_id": "a0000000-0000-4000-8000-000000000090", "punto": { "type": "Point", "coordinates": [-78.507555, -0.216144] }, "capturada": ISODate("2026-12-01T13:32:00.000Z"), "precision_metros": 8 },
  { "_id": "a0000000-0000-4000-8000-000000000091", "punto": { "type": "Point", "coordinates": [-78.509067, -0.217494] }, "capturada": ISODate("2026-12-01T13:33:00.000Z"), "precision_metros": 9 },
  { "_id": "a0000000-0000-4000-8000-000000000092", "punto": { "type": "Point", "coordinates": [-78.510578, -0.218783] }, "capturada": ISODate("2026-12-01T13:34:00.000Z"), "precision_metros": 10 },
  { "_id": "a0000000-0000-4000-8000-000000000093", "punto": { "type": "Point", "coordinates": [-78.512, -0.22] }, "capturada": ISODate("2026-12-01T13:35:00.000Z"), "precision_metros": 5 }
]);

// ----------------------------- Trazas -----------------------------
trackfast.trazas.insertMany([
  { "_id": "b0000000-0000-4000-8000-000000000001", "recorrido_ref": "50000000-0000-4000-8000-000000000001", "estado": "inactiva", "geometria_calculada": { "type": "LineString", "coordinates": [[-78.48664, -0.1807], [-78.486927, -0.179861], [-78.48708, -0.179155], [-78.487211, -0.178416], [-78.487505, -0.17755], [-78.487604, -0.176752], [-78.4878, -0.176062], [-78.488062, -0.175277], [-78.488139, -0.174408], [-78.488397, -0.173656], [-78.488599, -0.172958], [-78.488694, -0.172129], [-78.488987, -0.17128], [-78.489123, -0.170567], [-78.489271, -0.169838], [-78.48956, -0.168978], [-78.485829, -0.171214], [-78.482223, -0.173568], [-78.478651, -0.175844], [-78.474909, -0.17802], [-78.471359, -0.180302], [-78.467723, -0.182655], [-78.46401, -0.184884], [-78.460486, -0.187074], [-78.456787, -0.189398], [-78.453132, -0.191726], [-78.449593, -0.19392], [-78.445855, -0.196144], [-78.442267, -0.198494], [-78.438678, -0.200783], [-78.435, -0.203]] }, "ultima_ubicacion": { "_id": "a0000000-0000-4000-8000-000000000031", "punto": { "type": "Point", "coordinates": [-78.435, -0.203] }, "capturada": ISODate("2026-11-30T14:10:00.000Z"), "precision_metros": 5 }, "actualizada_en": ISODate("2026-11-30T14:10:00.000Z") },
  { "_id": "b0000000-0000-4000-8000-000000000002", "recorrido_ref": "50000000-0000-4000-8000-000000000002", "estado": "activa", "geometria_calculada": { "type": "LineString", "coordinates": [[-78.48664, -0.1807], [-78.488227, -0.183127], [-78.48968, -0.185689], [-78.491111, -0.188216], [-78.492705, -0.190617], [-78.494104, -0.193085], [-78.4956, -0.195662], [-78.497162, -0.198144], [-78.498539, -0.200542], [-78.500097, -0.203056], [-78.501599, -0.205624], [-78.502994, -0.208062], [-78.504587, -0.21048], [-78.506023, -0.213033], [-78.507471, -0.215572], [-78.50906, -0.217978], [-78.511896, -0.222681], [-78.514857, -0.227502], [-78.517851, -0.232244], [-78.520676, -0.236887], [-78.523693, -0.241635], [-78.526623, -0.246455], [-78.529477, -0.251151], [-78.532519, -0.255808], [-78.535387, -0.260598], [-78.538298, -0.265393], [-78.541326, -0.270054], [-78.544155, -0.274744], [-78.547133, -0.279561], [-78.550112, -0.284316], [-78.553, -0.289]] }, "ultima_ubicacion": { "_id": "a0000000-0000-4000-8000-000000000062", "punto": { "type": "Point", "coordinates": [-78.553, -0.289] }, "capturada": ISODate("2026-12-01T13:00:00.000Z"), "precision_metros": 5 }, "actualizada_en": ISODate("2026-12-01T13:00:00.000Z") },
  { "_id": "b0000000-0000-4000-8000-000000000003", "recorrido_ref": "50000000-0000-4000-8000-000000000003", "estado": "inactiva", "geometria_calculada": { "type": "LineString", "coordinates": [[-78.48664, -0.1807], [-78.48696, -0.181994], [-78.487147, -0.183422], [-78.487311, -0.184816], [-78.487638, -0.186084], [-78.487771, -0.187419], [-78.488, -0.188862], [-78.488295, -0.19021], [-78.488406, -0.191475], [-78.488697, -0.192856], [-78.488932, -0.194291], [-78.489061, -0.195596], [-78.489387, -0.19688], [-78.489557, -0.1983], [-78.489738, -0.199705], [-78.49006, -0.200978], [-78.491429, -0.202214], [-78.492923, -0.203568], [-78.494451, -0.204844], [-78.495809, -0.20602], [-78.497359, -0.207302], [-78.498823, -0.208655], [-78.50021, -0.209884], [-78.501786, -0.211074], [-78.503187, -0.212398], [-78.504632, -0.213726], [-78.506193, -0.21492], [-78.507555, -0.216144], [-78.509067, -0.217494], [-78.510578, -0.218783], [-78.512, -0.22]] }, "ultima_ubicacion": { "_id": "a0000000-0000-4000-8000-000000000093", "punto": { "type": "Point", "coordinates": [-78.512, -0.22] }, "capturada": ISODate("2026-12-01T13:35:00.000Z"), "precision_metros": 5 }, "actualizada_en": ISODate("2026-12-01T13:35:00.000Z") }
]);

// ----------------------------- Índices ----------------------------
trackfast.ubicaciones.createIndex({ punto: '2dsphere' }, { name: 'ubicaciones_punto_2dsphere' });
trackfast.ubicaciones.createIndex({ capturada: 1 }, { name: 'ubicaciones_capturada' });
trackfast.trazas.createIndex({ recorrido_ref: 1 }, { unique: true, name: 'trazas_recorrido_unique' });
trackfast.trazas.createIndex({ estado: 1 }, { name: 'trazas_estado' });
trackfast.trazas.createIndex({ geometria_calculada: '2dsphere' }, { name: 'trazas_geometria_2dsphere' });

print('Ubicaciones insertadas: ' + trackfast.ubicaciones.countDocuments());
print('Trazas insertadas: ' + trackfast.trazas.countDocuments());
print('Recorridos referenciados: ' + JSON.stringify(trackfast.trazas.distinct('recorrido_ref')));
