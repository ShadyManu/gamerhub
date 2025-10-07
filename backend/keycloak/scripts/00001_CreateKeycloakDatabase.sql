IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'gamerhub_keycloak')
BEGIN
    CREATE DATABASE gamerhub_keycloak;
END