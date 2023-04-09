import { Database } from '@/utilities/database.types'

export type Behavior = Database["public"]["Tables"]["behaviors"]["Row"];
export type BehaviorStage = Database["public"]["Tables"]["behavior_stages"]["Row"];
export type Endpoint = Database["public"]["Tables"]["endpoints"]["Row"];
export type BehaviorFullJoin = Behavior & {
  behavior_stages: BehaviorStage[], endpoints: Endpoint[]
};
export type Project = Database["public"]["Tables"]["projects"]["Row"];
export type Run = Database["public"]["Tables"]["runs"]["Row"];