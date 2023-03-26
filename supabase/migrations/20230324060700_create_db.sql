-- Public parts of the DB schema. These are accessible via the API, with RLS.
/*
 Projects table.
 Stores metadata about projects.
 */
create table public.projects (
    id bigint primary key generated always as identity,
    project_name text,
    created_at timestamptz default now()
);

alter table
    public.projects enable row level security;

create table public.project_grants (
    project_id bigint references projects ON DELETE CASCADE,
    user_id uuid references auth.users ON DELETE CASCADE,
    role text,
    created_at timestamptz default now(),
    primary key (project_id, user_id)
);

-- Allow only users with a project grant to access projects.
create policy "public.projects select" on public.projects for
select
    using (
        exists(
            select
                1
            from
                public.project_grants
            where
                project_id = projects.id
                and user_id = auth.uid()
        )
    );

CREATE TABLE endpoints (
    id bigint primary key generated always as identity,
    url TEXT NOT NULL,
    method TEXT NOT NULL,
    headers TEXT,
    content TEXT,
    friendly_name TEXT,
    signature TEXT
);