export type Json =
  | string
  | number
  | boolean
  | null
  | { [key: string]: Json }
  | Json[]

export interface Database {
  graphql_public: {
    Tables: {
      [_ in never]: never
    }
    Views: {
      [_ in never]: never
    }
    Functions: {
      graphql: {
        Args: {
          operationName?: string
          query?: string
          variables?: Json
          extensions?: Json
        }
        Returns: Json
      }
    }
    Enums: {
      [_ in never]: never
    }
    CompositeTypes: {
      [_ in never]: never
    }
  }
  public: {
    Tables: {
      behavior_stages: {
        Row: {
          behavior_id: number | null
          id: number
          project_id: number | null
          request_body: string | null
          request_headers: string | null
          request_method: string | null
          request_url: string | null
          response_body: string | null
          response_headers: string | null
          response_status_code: string | null
          run_id: number | null
          stage_index: number | null
        }
        Insert: {
          behavior_id?: number | null
          id?: never
          project_id?: number | null
          request_body?: string | null
          request_headers?: string | null
          request_method?: string | null
          request_url?: string | null
          response_body?: string | null
          response_headers?: string | null
          response_status_code?: string | null
          run_id?: number | null
          stage_index?: number | null
        }
        Update: {
          behavior_id?: number | null
          id?: never
          project_id?: number | null
          request_body?: string | null
          request_headers?: string | null
          request_method?: string | null
          request_url?: string | null
          response_body?: string | null
          response_headers?: string | null
          response_status_code?: string | null
          run_id?: number | null
          stage_index?: number | null
        }
      }
      behaviors: {
        Row: {
          endpoint_id: number | null
          id: number
          project_id: number | null
          run_id: number | null
          stage_count: number | null
        }
        Insert: {
          endpoint_id?: number | null
          id?: never
          project_id?: number | null
          run_id?: number | null
          stage_count?: number | null
        }
        Update: {
          endpoint_id?: number | null
          id?: never
          project_id?: number | null
          run_id?: number | null
          stage_count?: number | null
        }
      }
      configurations: {
        Row: {
          config_type: string | null
          description: string | null
          endpoints: number[] | null
          id: number
          name: string | null
          project_id: number | null
        }
        Insert: {
          config_type?: string | null
          description?: string | null
          endpoints?: number[] | null
          id?: never
          name?: string | null
          project_id?: number | null
        }
        Update: {
          config_type?: string | null
          description?: string | null
          endpoints?: number[] | null
          id?: never
          name?: string | null
          project_id?: number | null
        }
      }
      endpoints: {
        Row: {
          content: string | null
          friendly_name: string | null
          headers: string | null
          id: number
          method: string
          project_id: number | null
          signature: string | null
          url: string
        }
        Insert: {
          content?: string | null
          friendly_name?: string | null
          headers?: string | null
          id?: never
          method: string
          project_id?: number | null
          signature?: string | null
          url: string
        }
        Update: {
          content?: string | null
          friendly_name?: string | null
          headers?: string | null
          id?: never
          method?: string
          project_id?: number | null
          signature?: string | null
          url?: string
        }
      }
      project_grants: {
        Row: {
          created_at: string | null
          project_id: number
          role: string | null
          user_id: string
        }
        Insert: {
          created_at?: string | null
          project_id: number
          role?: string | null
          user_id: string
        }
        Update: {
          created_at?: string | null
          project_id?: number
          role?: string | null
          user_id?: string
        }
      }
      projects: {
        Row: {
          created_at: string | null
          id: number
          project_name: string
        }
        Insert: {
          created_at?: string | null
          id?: never
          project_name: string
        }
        Update: {
          created_at?: string | null
          id?: never
          project_name?: string
        }
      }
      runs: {
        Row: {
          end_time: string | null
          id: number
          name: string | null
          project_id: number | null
          start_time: string | null
        }
        Insert: {
          end_time?: string | null
          id?: never
          name?: string | null
          project_id?: number | null
          start_time?: string | null
        }
        Update: {
          end_time?: string | null
          id?: never
          name?: string | null
          project_id?: number | null
          start_time?: string | null
        }
      }
    }
    Views: {
      [_ in never]: never
    }
    Functions: {
      [_ in never]: never
    }
    Enums: {
      [_ in never]: never
    }
    CompositeTypes: {
      [_ in never]: never
    }
  }
  storage: {
    Tables: {
      buckets: {
        Row: {
          allowed_mime_types: string[] | null
          avif_autodetection: boolean | null
          created_at: string | null
          file_size_limit: number | null
          id: string
          name: string
          owner: string | null
          public: boolean | null
          updated_at: string | null
        }
        Insert: {
          allowed_mime_types?: string[] | null
          avif_autodetection?: boolean | null
          created_at?: string | null
          file_size_limit?: number | null
          id: string
          name: string
          owner?: string | null
          public?: boolean | null
          updated_at?: string | null
        }
        Update: {
          allowed_mime_types?: string[] | null
          avif_autodetection?: boolean | null
          created_at?: string | null
          file_size_limit?: number | null
          id?: string
          name?: string
          owner?: string | null
          public?: boolean | null
          updated_at?: string | null
        }
      }
      migrations: {
        Row: {
          executed_at: string | null
          hash: string
          id: number
          name: string
        }
        Insert: {
          executed_at?: string | null
          hash: string
          id: number
          name: string
        }
        Update: {
          executed_at?: string | null
          hash?: string
          id?: number
          name?: string
        }
      }
      objects: {
        Row: {
          bucket_id: string | null
          created_at: string | null
          id: string
          last_accessed_at: string | null
          metadata: Json | null
          name: string | null
          owner: string | null
          path_tokens: string[] | null
          updated_at: string | null
        }
        Insert: {
          bucket_id?: string | null
          created_at?: string | null
          id?: string
          last_accessed_at?: string | null
          metadata?: Json | null
          name?: string | null
          owner?: string | null
          path_tokens?: string[] | null
          updated_at?: string | null
        }
        Update: {
          bucket_id?: string | null
          created_at?: string | null
          id?: string
          last_accessed_at?: string | null
          metadata?: Json | null
          name?: string | null
          owner?: string | null
          path_tokens?: string[] | null
          updated_at?: string | null
        }
      }
    }
    Views: {
      [_ in never]: never
    }
    Functions: {
      extension: {
        Args: {
          name: string
        }
        Returns: string
      }
      filename: {
        Args: {
          name: string
        }
        Returns: string
      }
      foldername: {
        Args: {
          name: string
        }
        Returns: string[]
      }
      get_size_by_bucket: {
        Args: Record<PropertyKey, never>
        Returns: {
          size: number
          bucket_id: string
        }[]
      }
      search: {
        Args: {
          prefix: string
          bucketname: string
          limits?: number
          levels?: number
          offsets?: number
          search?: string
          sortcolumn?: string
          sortorder?: string
        }
        Returns: {
          name: string
          id: string
          updated_at: string
          created_at: string
          last_accessed_at: string
          metadata: Json
        }[]
      }
    }
    Enums: {
      [_ in never]: never
    }
    CompositeTypes: {
      [_ in never]: never
    }
  }
}

