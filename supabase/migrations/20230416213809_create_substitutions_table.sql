/*
 -------------------------------------------------------
 Input token.
 
 Stores details about a token that can be filled with
 a value coming from an output token or constant.
 
 RLS policies:
 Tokens are visible and editable by those with
 access to the project.
 -------------------------------------------------------
 */
CREATE TABLE
  input_tokens (
    id bigint primary key generated always as identity,
    project_id bigint references projects ON DELETE CASCADE,
    stage_id bigint references behavior_stages ON DELETE CASCADE,
    name TEXT,
    description TEXT,
    location TEXT,
    example_value TEXT
  );


alter table
  public.input_tokens enable row level security;


create policy
  "public.input_tokens all" on public.input_tokens for ALL using (
    exists(
      select
        1
      from
        public.project_grants
      where
        project_id = input_tokens.project_id
        and user_id = auth.uid()
    )
  );


/*
 -------------------------------------------------------
 Output token.
 
 Stores details about a token from which we can extract
 a value to be used as an input token.
 
 RLS policies:
 Tokens are visible and editable by those with
 access to the project.
 -------------------------------------------------------
 */
CREATE TABLE
  output_tokens (
    id bigint primary key generated always as identity,
    project_id bigint references projects ON DELETE CASCADE,
    stage_id bigint references behavior_stages ON DELETE CASCADE,
    name TEXT,
    location TEXT,
    example_value TEXT
  );


alter table
  public.output_tokens enable row level security;


create policy
  "public.output_tokens all" on public.output_tokens for ALL using (
    exists(
      select
        1
      from
        public.project_grants
      where
        project_id = output_tokens.project_id
        and user_id = auth.uid()
    )
  );


/*
 -------------------------------------------------------
 Constant.
 
 Stores details about a value that can be used as a
 value for an input token.
 
 RLS policies:
 Constants are visible and editable by those with
 access to the project.
 -------------------------------------------------------
 */

CREATE TABLE
  constants (
    id bigint primary key generated always as identity,
    project_id bigint references projects ON DELETE CASCADE,
    stage_id bigint references behavior_stages ON DELETE CASCADE,
    name TEXT,
    value TEXT
  );

alter table
  public.constants enable row level security;

create policy
    "public.constants all" on public.constants for ALL using (
        exists(
        select
            1
        from
            public.project_grants
        where
            project_id = constants.project_id
            and user_id = auth.uid()
        )
    );

/*
 -------------------------------------------------------
 Substitutions.
 
 Stores details about a substitution into a token, with
 either a source token or source constant.
 
 RLS policies:
 Substitutions are visible and editable by those with
 access to the project.
 -------------------------------------------------------
 */

CREATE TABLE
  substitutions (
    id bigint primary key generated always as identity,
    project_id bigint references projects ON DELETE CASCADE,
    target_stage_id bigint references behavior_stages ON DELETE CASCADE,
    source_stage_id bigint references behavior_stages ON DELETE CASCADE,
    input_token_id bigint references input_tokens ON DELETE CASCADE,
    output_token_id bigint references output_tokens ON DELETE CASCADE,
    constant_id bigint references constants ON DELETE CASCADE,
    substitution_type TEXT,
    debug_metadata JSON
  );

alter table
    public.substitutions enable row level security;

create policy
    "public.substitutions all" on public.substitutions for ALL using (
        exists(
        select
            1
        from
            public.project_grants
        where
            project_id = substitutions.project_id
            and user_id = auth.uid()
        )
    );