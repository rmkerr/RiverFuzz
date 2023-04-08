import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import { Database } from '@/utilities/database.types'
import Link from 'next/link'
import { Container, Title } from '@mantine/core'
import { RunsTable } from '@/components/RunsTable'
import { Breadcrumbs, Anchor } from '@mantine/core';

type Behavior = Database["public"]["Tables"]["behaviors"]["Row"];
type BehaviorStage = Database["public"]["Tables"]["behavior_stages"]["Row"];
type BehaviorWithStages = Behavior & { behavior_stages: BehaviorStage[] };

export default function SingleProject() {
    const supabaseClient = useSupabaseClient<Database>()
    const user = useUser()
    const [behaviorData, setBehaviorData] = useState<BehaviorWithStages | null>(null)
    const [runData, setRunData] = useState<Database["public"]["Tables"]["runs"]["Row"][] | null>(null)
    const [projectData, setProjectData] = useState<Database["public"]["Tables"]["projects"]["Row"][] | null>(null)

    const router = useRouter()
  
    useEffect(() => {
      async function loadData() {
        if(!router.isReady) return;

        const { runid } = router.query
        const { data } = await supabaseClient.from("behaviors").select('*, behavior_stages(*)').eq("run_id", runid)
        setBehaviorData(data)
      }
      // Only run query once user is logged in.
      if (user) loadData()
    }, [user, router.isReady])

    useEffect(() => {
      async function loadData() {
        if(!router.isReady) return;

        const { runid } = router.query
        const { data } = await supabaseClient.from('runs').select('*').eq('id', runid)
        setRunData(data)
      }
      // Only run query once user is logged in.
      if (user) loadData()
    }, [user, router.isReady])
  
    if (!user)
      return (
        <Link href="/">Log in</Link>
      )
  
    return (
      <>
        <Breadcrumbs>
        <Anchor href="/" key="home">
          Projects
        </Anchor>
        <Anchor href={"#"} key="run">
          {runData ? runData[0].name : "Loading..."}
        </Anchor>
        </Breadcrumbs>
        <Container fluid py="xl">
        <Title order={2} py="xs">Behaviors</Title>
        { behaviorData ? <pre>{JSON.stringify(behaviorData, null, 2)}</pre> : <p>No behaviors found.</p> }
        </Container>
      </>
    )
}