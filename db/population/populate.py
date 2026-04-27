"""
Summary: Standalone database population tool for MySQL and MongoDB.
This script generates dummy data (Users, Topics, Ideas, Votes) using the Faker library,
ensures relationship consistency across both platforms, and exports the data
to .sql and .js scripts.
"""

import os
import uuid
import random
import json
from datetime import datetime, timedelta
from dotenv import load_dotenv
import mysql.connector
from pymongo import MongoClient
from faker import Faker
import bcrypt

load_dotenv()

MYSQL_CONFIG = {
    'host': os.getenv('MYSQL_HOST', 'localhost'),
    'port': int(os.getenv('MYSQL_PORT', 3314)),
    'user': os.getenv('MYSQL_USER', 'root'),
    'password': os.getenv('MYSQL_PASSWORD', 'sd5'),
    'database': os.getenv('MYSQL_DATABASE', 'sd3')
}

MONGO_URI = os.getenv('MONGO_URI', 'mongodb://cis_user:cis_user_pass@localhost:27018/cis_db')
MONGO_DB = os.getenv('MONGO_DATABASE', 'cis_db')

fake = Faker()

def hash_password(password):
    """Match Spring Security's BCryptPasswordEncoder default hash format."""
    return bcrypt.hashpw(password.encode('utf-8'), bcrypt.gensalt(rounds=10)).decode('utf-8')

def sql_escape(value):
    return str(value).replace("'", "''")

def mongo_js_value(value):
    if isinstance(value, datetime):
        return f"ISODate('{value.isoformat()}')"

    return json.dumps(value)

def mongo_js_document(document):
    fields = [f"{json.dumps(key)}: {mongo_js_value(value)}" for key, value in document.items()]
    return "{" + ", ".join(fields) + "}"

def populate():
    print("Starting database population...")

    try:
        mysql_conn = mysql.connector.connect(**MYSQL_CONFIG)
        mysql_cursor = mysql_conn.cursor()
        print("Connected to MySQL")

        mongo_client = MongoClient(MONGO_URI)
        mongo_db = mongo_client[MONGO_DB]
        print("Connected to MongoDB")
    except Exception as e:
        print(f"Connection error: {e}")
        return

    try:
        print("Cleaning existing data...")
        mysql_cursor.execute("SET FOREIGN_KEY_CHECKS = 0;")
        for table in ['votes', 'ideas', 'topics', 'users']:
            mysql_cursor.execute(f"TRUNCATE TABLE {table};")
        mysql_cursor.execute("SET FOREIGN_KEY_CHECKS = 1;")
        
        for collection in ['users', 'topics', 'ideas', 'votes']:
            mongo_db[collection].drop()
    except Exception as e:
        print(f"Error cleaning data: {e}")
        return

    users = []
    topics = []
    ideas = []
    votes = []

    print("Generating 20 users...")
    for _ in range(20):
        plain_password = fake.password()

        user = {
            'Id': str(uuid.uuid4()),
            'Name': fake.name(),
            'Login': fake.user_name(),
            'Password': hash_password(plain_password),
            'PasswordPlain': plain_password,
            'Active': True
        }
        users.append(user)

    print("Generating 2 topics per user...")
    for user in users:
        for _ in range(2):
            topic = {
                'Title': fake.sentence(nb_words=3),
                'Description': fake.paragraph(),
                'AuthorId': user['Id'],
                'CreatedAt': datetime.now() - timedelta(days=random.randint(1, 365)),
                'Active': True
            }
            topics.append(topic)

    for u in users:
        mysql_cursor.execute(
            "INSERT INTO users (Id, Name, Login, Password, Active) VALUES (%s, %s, %s, %s, %s)",
            (u['Id'], u['Name'], u['Login'], u['Password'], u['Active'])
        )
    mysql_conn.commit()
    
    mongo_users = [
        {
            '_id': u['Id'],
            'Name': u['Name'],
            'Login': u['Login'],
            'Password': u['Password'],
            'Active': u['Active']
        }
        for u in users
    ]
    mongo_db.users.insert_many(mongo_users)

    mysql_topics = []
    for t in topics:
        mysql_cursor.execute(
            "INSERT INTO topics (Title, Description, AuthorId, CreatedAt, Active) VALUES (%s, %s, %s, %s, %s)",
            (t['Title'], t['Description'], t['AuthorId'], t['CreatedAt'], t['Active'])
        )
        t['Id'] = mysql_cursor.lastrowid
        mysql_topics.append(t)
    mysql_conn.commit()
    
    mongo_topics = []
    for t in topics:
        mt = t.copy()
        mt['_id'] = mt.pop('Id')
        mongo_topics.append(mt)
    mongo_db.topics.insert_many(mongo_topics)

    print("Generating 3 ideas per user...")
    for user in users:
        for _ in range(3):
            random_topic = random.choice(mysql_topics)
            idea = {
                'Title': fake.catch_phrase(),
                'Content': fake.text(),
                'TopicId': random_topic['Id'],
                'AuthorId': user['Id'],
                'CreatedAt': datetime.now() - timedelta(days=random.randint(1, 30)),
                'Active': True
            }
            mysql_cursor.execute(
                "INSERT INTO ideas (Title, Content, TopicId, UserId, CreatedAt, Active) VALUES (%s, %s, %s, %s, %s, %s)",
                (idea['Title'], idea['Content'], idea['TopicId'], idea['AuthorId'], idea['CreatedAt'], idea['Active'])
            )
            idea['Id'] = mysql_cursor.lastrowid
            ideas.append(idea)
    mysql_conn.commit()
    
    mongo_ideas = []
    for i in ideas:
        mi = i.copy()
        mi['_id'] = mi.pop('Id')
        mi['Description'] = mi.pop('Content')
        mongo_ideas.append(mi)
    mongo_db.ideas.insert_many(mongo_ideas)

    print("Generating 4 votes per user...")
    for user in users:
        voted_ideas = random.sample(ideas, 4)
        for idea in voted_ideas:
            vote = {
                'Value': random.choice([1, -1]),
                'UserId': user['Id'],
                'IdeaId': idea['Id'],
                'VotedAt': datetime.now() - timedelta(days=random.randint(0, 10))
            }
            mysql_cursor.execute(
                "INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES (%s, %s, %s, %s)",
                (vote['Value'], vote['UserId'], vote['IdeaId'], vote['VotedAt'])
            )
            vote['Id'] = mysql_cursor.lastrowid
            votes.append(vote)
    mysql_conn.commit()
    
    mongo_votes = []
    for v in votes:
        mv = v.copy()
        mv['_id'] = mv.pop('Id')
        mongo_votes.append(mv)
    mongo_db.votes.insert_many(mongo_votes)

    print("Exporting scripts...")
    with open('seed_mysql.sql', 'w', encoding='utf-8') as f:
        f.write("-- MySQL Seed Script\n")
        f.write("SET FOREIGN_KEY_CHECKS = 0;\n")
        f.write("TRUNCATE TABLE votes; TRUNCATE TABLE ideas; TRUNCATE TABLE topics; TRUNCATE TABLE users;\n")
        f.write("SET FOREIGN_KEY_CHECKS = 1;\n\n")
        
        for u in users:
            credentials = json.dumps({'login': u['Login'], 'password': u['PasswordPlain']})
            name = sql_escape(u['Name'])
            login = sql_escape(u['Login'])
            password_hash = sql_escape(u['Password'])
            f.write(f"-- Auth test credentials: {credentials}\n")
            f.write(f"INSERT INTO users (Id, Name, Login, Password, Active) VALUES ('{u['Id']}', '{name}', '{login}', '{password_hash}', {int(u['Active'])});\n")
        
        for t in topics:
            title = sql_escape(t['Title'])
            desc = sql_escape(t['Description'])
            f.write(f"INSERT INTO topics (Id, Title, Description, AuthorId, CreatedAt, Active) VALUES ({t['Id']}, '{title}', '{desc}', '{t['AuthorId']}', '{t['CreatedAt']}', {int(t['Active'])});\n")
            
        for i in ideas:
            title = sql_escape(i['Title'])
            content = sql_escape(i['Content'])
            f.write(f"INSERT INTO ideas (Id, Title, Content, TopicId, UserId, CreatedAt, Active) VALUES ({i['Id']}, '{title}', '{content}', {i['TopicId']}, '{i['AuthorId']}', '{i['CreatedAt']}', {int(i['Active'])});\n")
            
        for v in votes:
            f.write(f"INSERT INTO votes (Value, UserId, IdeaId, VotedAt) VALUES ({v['Value']}, '{v['UserId']}', {v['IdeaId']}, '{v['VotedAt']}');\n")

    with open('seed_mongo.js', 'w', encoding='utf-8') as f:
        f.write("// MongoDB Seed Script\n")
        f.write("db = db.getSiblingDB('cis_db');\n")
        f.write("db.users.drop(); db.topics.drop(); db.ideas.drop(); db.votes.drop();\n\n")
        
        for u in users:
            credentials = json.dumps({'login': u['Login'], 'password': u['PasswordPlain']})
            f.write(f"// Auth test credentials: {credentials}\n")
            f.write(f"db.users.insertOne({json.dumps({'_id': u['Id'], 'Name': u['Name'], 'Login': u['Login'], 'Password': u['Password'], 'Active': u['Active']})});\n")
            
        for t in topics:
            f.write(f"db.topics.insertOne({mongo_js_document({'_id': t['Id'], 'Title': t['Title'], 'Description': t['Description'], 'AuthorId': t['AuthorId'], 'CreatedAt': t['CreatedAt'], 'Active': t['Active']})});\n")
            
        for mi in mongo_ideas:
            f.write(f"db.ideas.insertOne({mongo_js_document({'_id': mi['_id'], 'Title': mi['Title'], 'Description': mi['Description'], 'TopicId': mi['TopicId'], 'AuthorId': mi['AuthorId'], 'CreatedAt': mi['CreatedAt'], 'Active': mi['Active']})});\n")
            
        for v in votes:
            f.write(f"db.votes.insertOne({mongo_js_document({'_id': v['Id'], 'Value': v['Value'], 'UserId': v['UserId'], 'IdeaId': v['IdeaId'], 'VotedAt': v['VotedAt']})});\n")

    print(f"Success! Generated {len(users)} users, {len(topics)} topics, {len(ideas)} ideas, and {len(votes)} votes.")

    mysql_conn.close()
    mongo_client.close()

if __name__ == "__main__":
    populate()
