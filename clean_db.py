"""
Summary: Database reset utility for MySQL.
This script drops and recreates the target database to ensure a clean state,
allowing Entity Framework migrations to run from scratch.
"""

import mysql.connector
import os
from dotenv import load_dotenv


dotenv_path = os.path.join('db', 'population', '.env')
load_dotenv(dotenv_path)

MYSQL_CONFIG = {
    'host': os.getenv('MYSQL_HOST', 'localhost'),
    'port': int(os.getenv('MYSQL_PORT', 3314)),
    'user': os.getenv('MYSQL_USER', 'root'),
    'password': os.getenv('MYSQL_PASSWORD', 'sd5')
}

DB_NAME = os.getenv('MYSQL_DATABASE', 'sd3')

try:
    print(f"Connecting to MySQL to recreate database '{DB_NAME}'...")
    conn = mysql.connector.connect(**MYSQL_CONFIG)
    cursor = conn.cursor()
    
    cursor.execute(f"DROP DATABASE IF EXISTS {DB_NAME};")
    cursor.execute(f"CREATE DATABASE {DB_NAME};")
    
    print(f"Database '{DB_NAME}' has been reset successfully.")
    conn.close()
except Exception as e:
    print(f"Error resetting database: {e}")
