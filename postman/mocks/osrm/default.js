// Ejemplos sintéticos del contrato OSRM v5.24; no representan rutas viales reales.
const http = require('http');
let mode = 'ok';
http.createServer((req, res) => {
  const path = new URL(req.url, 'http://osrm.test').pathname;
  if (path.startsWith('/__mode/')) {
    mode = path.split('/').pop(); res.writeHead(200); return res.end('{}');
  }
  if (!path.startsWith('/route/v1/driving/')) { res.writeHead(501); return res.end('{}'); }
  const answer = () => {
    if (res.destroyed) return;
    res.setHeader('Content-Type', 'application/json');
    if (mode === 'error') { res.writeHead(503); return res.end('{"code":"ServiceUnavailable"}'); }
    if (mode === 'malformed') return res.end('{"code":"Ok","routes":[]}');
    if (mode === 'no-route') return res.end('{"code":"NoRoute"}');
    const coordinates = path.substring('/route/v1/driving/'.length).split(';').map(p => p.split(',').map(Number));
    res.end(JSON.stringify({code:'Ok', routes:[{distance:123.4, duration:45.6, geometry:{type:'LineString',coordinates}}]}));
  };
  if (mode === 'slow') setTimeout(answer, 3000); else answer();
}).listen(process.env.PORT || 4011, '127.0.0.1');
