// Runs automatically the first time the container starts up
db = db.getSiblingDB('cis_db');

// Create a dedicated user for the app (do not use root in the app)
db.createUser({
  user: 'cis_user',
  pwd: 'cis_user_pass',
  roles: [{ role: 'readWrite', db: 'cis_db' }]
});

// Create initial collections
db.createCollection('users');
db.createCollection('topics');
db.createCollection('ideas');
db.createCollection('votes');

print('MongoDB initialized for CIS project');