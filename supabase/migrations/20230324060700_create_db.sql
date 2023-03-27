-- Public parts of the DB schema. These are accessible via the API, with RLS.
/*
 Projects table.
 Stores metadata about projects.
 */
create table
  public.projects (
    id bigint primary key generated always as identity,
    project_name text UNIQUE NOT NULL,
    created_at timestamptz default now()
  );


--alter table
--  public.projects enable row level security;


create table
  public.project_grants (
    project_id bigint references projects ON DELETE CASCADE,
    user_id uuid references auth.users ON DELETE CASCADE,
    role text,
    created_at timestamptz default now(),
    primary key (project_id, user_id)
  );


--alter table
--  public.project_grants enable row level security;


-- Allow only users with a project grant to access projects.
-- create policy
--   "public.projects select" on public.projects for ALL using (
--     exists(
--       select
--         1
--       from
--         public.project_grants
--       where
--         project_id = projects.id
--         and user_id = auth.uid()
--     )
--   );


-- Allow users to see their own grants, plus all the grants
-- for the projects they themselves are in.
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


/*alter table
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
  );*/