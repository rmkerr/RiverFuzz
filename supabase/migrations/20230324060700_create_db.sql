/*
 -------------------------------------------------------
 Projects & Project grants.
 
 Stores metadata about projects. This section also has
 the project grants table because it's a many-to-many.
 
 RLS policies:
 Projects are visible and editable by those with grants.
 Grants are visible only to their owners.
 -------------------------------------------------------
 */
create table
  public.projects (
    id bigint primary key generated always as identity,
    project_name text UNIQUE NOT NULL,
    created_at timestamptz default now()
  );


alter table
  public.projects enable row level security;


create table
  public.project_grants (
    project_id bigint references projects ON DELETE CASCADE,
    user_id uuid references auth.users ON DELETE CASCADE,
    role text,
    created_at timestamptz default now(),
    primary key (project_id, user_id)
  );


alter table
  public.project_grants enable row level security;


create policy
  "public.project_grants select" on public.project_grants for
SELECT
  using (user_id = auth.uid());


create policy
  "public.projects select" on public.projects for ALL using (
    exists(
      select
        1
      from
        public.project_grants
      where
        project_grants.project_id = projects.id
        and project_grants.user_id = auth.uid()
    )
  );


/*
 -------------------------------------------------------
 Endpoints.
 
 Stores known endpoints for a project.
 
 RLS policies:
 Endpoints are visible and editable by those with access
 to the project.
 -------------------------------------------------------
 */
CREATE TABLE
  endpoints (
    id bigint primary key generated always as identity,
    project_id bigint references projects ON DELETE CASCADE,
    url TEXT NOT NULL,
    method TEXT NOT NULL,
    headers TEXT,
    content TEXT,
    friendly_name TEXT,
    signature TEXT
  );


alter table
  public.endpoints enable row level security;


-- Allow only users with a project grant to access project endpoints.
create policy
  "public.endpoints all" on public.endpoints for ALL using (
    exists(
      select
        1
      from
        public.project_grants
      where
        project_id = endpoints.project_id
        and user_id = auth.uid()
    )
  );

/*
 -------------------------------------------------------
 Runs.

 Stores details about a single run.

 RLS policies:
 Runs are visible and editable by those with access
 to the project.
 -------------------------------------------------------
 */
CREATE TABLE
runs (
  id bigint primary key generated always as identity,
  project_id bigint references projects ON DELETE CASCADE,
  name TEXT,
  start_time timestamptz,
  end_time timestamptz
);

alter table
  public.runs enable row level security;

create policy
  "public.runs all" on public.runs for ALL using (
    exists(
      select
        1
      from
        public.project_grants
      where
        project_id = runs.project_id
        and user_id = auth.uid()
    )
  );

/*
 -------------------------------------------------------
 Behaviors.

 Stores metadata about a discovered behavior.

 RLS policies:
 Behaviors are visible and editable by those with access
 to the project.
 -------------------------------------------------------
 */

CREATE TABLE
behaviors (
  id bigint primary key generated always as identity,
  project_id bigint references projects ON DELETE CASCADE,
  run_id bigint references runs ON DELETE CASCADE,
  endpoint_id bigint references endpoints ON DELETE CASCADE,
  stage_count int
);

alter table
  public.behaviors enable row level security;

create policy
  "public.behaviors all" on public.behaviors for ALL using (
    exists(
      select
        1
      from
        public.project_grants
      where
        project_id = behaviors.project_id
        and user_id = auth.uid()
    )
  );

/*
 -------------------------------------------------------
 Behavior Stage.

 Stores request/response pairs for a discovered behavior.

 RLS policies:
 Behaviors are visible and editable by those with access
 to the project.
 -------------------------------------------------------
 */

CREATE TABLE
behavior_stages (
  id bigint primary key generated always as identity,
  project_id bigint references projects ON DELETE CASCADE,
  run_id bigint references runs ON DELETE CASCADE,
  behavior_id bigint references behaviors ON DELETE CASCADE,
  stage_index int,
  request_method TEXT,
  request_url TEXT,
  request_headers TEXT,
  request_body TEXT,
  response_status_code TEXT,
  response_headers TEXT,
  response_body TEXT
);

alter table
  public.behavior_stages enable row level security;

create policy
  "public.behavior_stages all" on public.behavior_stages for ALL using (
    exists(
      select
        1
      from
        public.project_grants
      where
        project_id = behavior_stages.project_id
        and user_id = auth.uid()
    )
  );

/*
 -------------------------------------------------------
 Configurations.

 Stores saved sets of endpoints to fuzz.

 RLS policies:
 Configs are visible and editable by those with access
 to the project.
 -------------------------------------------------------
 */

-- CREATE TYPE config_type AS ENUM ('all', 'inclusive', 'exclusive');

CREATE TABLE
configurations (
  id bigint primary key generated always as identity,
  project_id bigint references projects ON DELETE CASCADE,
  name TEXT,
  description TEXT,
  config_type TEXT,
  endpoints bigint[],
  UNIQUE (project_id, name) -- enforce unique names per project
);

alter table
  public.configurations enable row level security;

create policy
  "public.configurations all" on public.configurations for ALL using (
    exists(
      select
        1
      from
        public.project_grants
      where
        project_id = configurations.project_id
        and user_id = auth.uid()
    )
  );