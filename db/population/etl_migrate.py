"""
Summary: ETL (Extract, Transform, Load) tool for MySQL to MongoDB migration.
This script extracts all data from MySQL, transforms it to document format,
and performs a bulk load into MongoDB. It includes validation reporting.
"""

import os
from dotenv import load_dotenv
import mysql.connector
from pymongo import MongoClient
from datetime import datetime

load_dotenv()

# region Configuration
MYSQL_CONFIG = {
    'host': os.getenv('MYSQL_HOST', 'localhost'),
    'port': int(os.getenv('MYSQL_PORT', 3314)),
    'user': os.getenv('MYSQL_USER', 'root'),
    'password': os.getenv('MYSQL_PASSWORD', 'sd5'),
    'database': os.getenv('MYSQL_DATABASE', 'sd3')
}

MONGO_URI = os.getenv('MONGO_URI', 'mongodb://cis_user:cis_user_pass@localhost:27018/cis_db')
MONGO_DB_NAME = os.getenv('MONGO_DATABASE', 'cis_db')
# endregion

def to_bool(value):
    return bool(value)

def transform_user(user):
    return {
        '_id': user['Id'],
        'Name': user['Name'],
        'Login': user['Login'],
        'Password': user['Password'],
        'Active': to_bool(user['Active'])
    }

def transform_topic(topic):
    return {
        '_id': topic['Id'],
        'Title': topic['Title'],
        'Description': topic['Description'],
        'CreatedAt': topic['CreatedAt'],
        'AuthorId': topic['AuthorId'],
        'Active': to_bool(topic['Active'])
    }

def transform_idea(idea):
    return {
        '_id': idea['Id'],
        'Title': idea['Title'],
        'Description': idea['Content'],
        'CreatedAt': idea['CreatedAt'],
        'Active': to_bool(idea['Active']),
        'TopicId': idea['TopicId'],
        'AuthorId': idea['UserId']
    }

def transform_vote(vote):
    return {
        '_id': vote['Id'],
        'UserId': vote['UserId'],
        'IdeaId': vote['IdeaId'],
        'Value': vote['Value'],
        'VotedAt': vote['VotedAt']
    }

def validate_document_shape(mongo_db):
    checks = [
        ('users', lambda doc: isinstance(doc.get('_id'), str) and 'Id' not in doc),
        ('topics', lambda doc: isinstance(doc.get('_id'), int) and 'Id' not in doc),
        ('ideas', lambda doc: isinstance(doc.get('_id'), int) and 'AuthorId' in doc and 'UserId' not in doc and 'Content' not in doc),
        ('votes', lambda doc: isinstance(doc.get('_id'), int) and 'Id' not in doc),
    ]

    invalid = []
    for collection, is_valid in checks:
        sample = mongo_db[collection].find_one()
        if sample is not None and not is_valid(sample):
            invalid.append(collection)

    return invalid

def migrate():
    """
    Main ETL process: Connects to both DBs, clears target, migrates data,
    and prints a validation report.
    """
    print(f"--- ETL Migration Started at {datetime.now()} ---")
    
    # region Connections
    try:
        mysql_conn = mysql.connector.connect(**MYSQL_CONFIG)
        mysql_cursor = mysql_conn.cursor(dictionary=True)
        print("Connected to MySQL")

        mongo_client = MongoClient(MONGO_URI)
        mongo_db = mongo_client[MONGO_DB_NAME]
        print("Connected to MongoDB")
    except Exception as e:
        print(f"Connection error: {e}")
        return
    # endregion

    # region Cleanup
    print("Cleaning target MongoDB collections...")
    for coll in ['users', 'topics', 'ideas', 'votes']:
        mongo_db[coll].drop()
    # endregion

    report = []

    # region Migration Logic
    
    print("Migrating Users...")
    mysql_cursor.execute("SELECT * FROM users")
    mysql_users = mysql_cursor.fetchall()
    if mysql_users:
        mongo_db.users.insert_many([transform_user(user) for user in mysql_users])
    report.append(('Users', len(mysql_users), mongo_db.users.count_documents({})))

    print("Migrating Topics...")
    mysql_cursor.execute("SELECT * FROM topics")
    mysql_topics = mysql_cursor.fetchall()
    if mysql_topics:
        mongo_db.topics.insert_many([transform_topic(topic) for topic in mysql_topics])
    report.append(('Topics', len(mysql_topics), mongo_db.topics.count_documents({})))

    print("Migrating Ideas...")
    mysql_cursor.execute("SELECT * FROM ideas")
    mysql_ideas = mysql_cursor.fetchall()
    if mysql_ideas:
        mongo_db.ideas.insert_many([transform_idea(idea) for idea in mysql_ideas])
    report.append(('Ideas', len(mysql_ideas), mongo_db.ideas.count_documents({})))

    print("Migrating Votes...")
    mysql_cursor.execute("SELECT * FROM votes")
    mysql_votes = mysql_cursor.fetchall()
    if mysql_votes:
        mongo_db.votes.insert_many([transform_vote(vote) for vote in mysql_votes])
    report.append(('Votes', len(mysql_votes), mongo_db.votes.count_documents({})))
    
    # endregion

    # region Validation Report
    print("\nVALIDATION REPORT")
    print("-" * 50)
    print(f"{'Entity':<15} | {'MySQL Count':<12} | {'Mongo Count':<12} | {'Status':<10}")
    print("-" * 50)
    
    total_mysql = 0
    total_mongo = 0
    all_success = True

    for entity, mysql_count, mongo_count in report:
        status = "OK" if mysql_count == mongo_count else "MISMATCH"
        if status == "MISMATCH": all_success = False
        print(f"{entity:<15} | {mysql_count:<12} | {mongo_count:<12} | {status:<10}")
        total_mysql += mysql_count
        total_mongo += mongo_count

    print("-" * 50)
    print(f"{'TOTAL':<15} | {total_mysql:<12} | {total_mongo:<12} | {'PASS' if all_success else 'FAIL'}")
    print("-" * 50)

    invalid_shapes = validate_document_shape(mongo_db)
    if invalid_shapes:
        print(f"SCHEMA CHECK: FAIL ({', '.join(invalid_shapes)})")
        all_success = False
    else:
        print("SCHEMA CHECK: PASS")
    # endregion

    mysql_conn.close()
    mongo_client.close()
    print(f"\nMigration finished at {datetime.now()}")

if __name__ == "__main__":
    migrate()
