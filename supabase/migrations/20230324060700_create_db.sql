
-- Public parts of the DB schema. These are accessible via the API, with RLS.

/*
Projects table.
Stores metadata about projects.
*/
create table
public.projects (
    id bigint primary key generated always as identity,
    project_name text,
    created_at timestamptz default now()
);
alter table public.projects enable row level security;

create table
public.project_grants (
    id bigint primary key generated always as identity,
    project_id bigint references projects ON DELETE CASCADE,
    user_id uuid references auth.users ON DELETE CASCADE,
    role text,
    created_at timestamptz default now()
);

-- Allow only users with a project grant to access projects.
create policy "public.projects select"
    on public.projects for select
    using (exists(select 1 from public.project_grants where project_id = projects.id and user_id = auth.uid()));

CREATE TABLE sequences (
                        id                  SERIAL      PRIMARY KEY,
                        request_count       INTEGER     NOT NULL,
                        substitution_count  INTEGER     NOT NULL,
                        run_id              INTEGER     NOT NULL
                    );

CREATE TABLE sequence_metadata (
                        id                  SERIAL      PRIMARY KEY,
                        sequence_id         INTEGER     NOT NULL,
                        type                TEXT        NOT NULL,
                        content             TEXT        NOT NULL
                    );

CREATE TABLE requests (
                        id      SERIAL  PRIMARY KEY,
                        url     TEXT    NOT NULL,
                        method  TEXT    NOT NULL,
                        headers TEXT,
                        content TEXT,
                        sequence_position INTEGER,
                        sequence_id INTEGER
                    );

CREATE TABLE substitutions (
                        id                  SERIAL PRIMARY KEY,
                        type                TEXT    NOT NULL,
                        summary             TEXT    NOT NULL,
                        sequence_position   INTEGER,
                        sequence_id         INTEGER
                    );

CREATE TABLE endpoints (
                        id      SERIAL  PRIMARY KEY,
                        url     TEXT    NOT NULL,
                        method  TEXT    NOT NULL,
                        headers TEXT,
                        content TEXT,
                        friendly_name TEXT,
                        signature TEXT
                    );

CREATE TABLE responses (
                        id      SERIAL  PRIMARY KEY,
                        status  TEXT    NOT NULL,
                        headers TEXT,
                        content TEXT,
                        sequence_position INTEGER,
                        sequence_id INTEGER
                    );

CREATE TABLE sequence_labels (
                        id                  SERIAL     PRIMARY KEY,
                        sequence_id         INTEGER     NOT NULL,
                        name                TEXT        NOT NULL
                    );

CREATE TABLE fuzzer_run (
                        id                  SERIAL      PRIMARY KEY,
                        name                TEXT        NOT NULL,
                        start_time          TIMESTAMP   NOT NULL,
                        end_time            TIMESTAMP   NOT NULL
                    );

CREATE TABLE fuzzer_generation (
                        id                  SERIAL      PRIMARY KEY,
                        run_id              INTEGER     NOT NULL,
                        run_position        INTEGER     NOT NULL,
                        population_size     INTEGER     NOT NULL,
                        execution_time      TIME        NOT NULL,
                        executed_requests   INTEGER     NOT NULL
                    );

CREATE TABLE dictionary_name (
                        id                  SERIAL      PRIMARY KEY,
                        name                TEXT        NOT NULL
                    );

CREATE TABLE dictionary_entry (
                        id                  SERIAL      PRIMARY KEY,
                        dictionary_id       INTEGER     NOT NULL,
                        content             TEXT        NOT NULL
                    );