-- Rôles PostgreSQL d'un service (à jouer une fois par base, en superutilisateur).
-- Usage : psql -v service=finance -v mdp_proprietaire="$MDP_PROPRIETAIRE" -v mdp_app="$MDP_APP" -f roles.sql
-- Mots de passe : secrets du cluster, jamais dans le dépôt.
--
-- {service}_proprietaire : propriétaire du schéma, utilisé par le job de migration (--migrer).
-- {service}_app          : rôle du service, NOBYPASSRLS, soumis à la Row-Level Security et aux tables en ajout seul.

\set base :service '_db'
\set proprietaire :service '_proprietaire'
\set app :service '_app'

SELECT format('CREATE ROLE %I LOGIN PASSWORD %L NOBYPASSRLS', :'proprietaire', :'mdp_proprietaire')
WHERE NOT EXISTS (SELECT FROM pg_roles WHERE rolname = :'proprietaire') \gexec
SELECT format('CREATE ROLE %I LOGIN PASSWORD %L NOBYPASSRLS NOSUPERUSER NOCREATEDB NOCREATEROLE', :'app', :'mdp_app')
WHERE NOT EXISTS (SELECT FROM pg_roles WHERE rolname = :'app') \gexec

SELECT format('CREATE DATABASE %I OWNER %I', :'base', :'proprietaire')
WHERE NOT EXISTS (SELECT FROM pg_database WHERE datname = :'base') \gexec

\connect :base
GRANT CONNECT ON DATABASE :"base" TO :"app";
GRANT USAGE ON SCHEMA public TO :"app";
ALTER DEFAULT PRIVILEGES FOR ROLE :"proprietaire" IN SCHEMA public GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO :"app";
ALTER DEFAULT PRIVILEGES FOR ROLE :"proprietaire" IN SCHEMA public GRANT USAGE, SELECT ON SEQUENCES TO :"app";
