// Se ejecuta automáticamente la primera vez que levanta el contenedor
db = db.getSiblingDB('cis_db');

// Crear usuario específico para la aplicación (no usar root en la app)
db.createUser({
  user: 'cis_user',
  pwd: 'cis_user_pass',
  roles: [{ role: 'readWrite', db: 'cis_db' }]
});

// Crear colecciones iniciales
db.createCollection('users');
db.createCollection('topics');
db.createCollection('ideas');
db.createCollection('votes');

print('MongoDB initialized for CIS project');