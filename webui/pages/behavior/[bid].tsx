import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import { Database } from '@/utilities/database.types'
import Link from 'next/link'
import { Container, Title } from '@mantine/core'
import { RunsTable } from '@/components/RunsTable'
import { Breadcrumbs, Anchor, Code } from '@mantine/core';
import { ResultsTable } from '@/components/ResultsTable'

type Behavior = Database["public"]["Tables"]["behaviors"]["Row"];
type BehaviorStage = Database["public"]["Tables"]["behavior_stages"]["Row"];
type Endpoint = Database["public"]["Tables"]["endpoints"]["Row"];
type BehaviorWithStages = Behavior & { behavior_stages: BehaviorStage[], endpoints: Endpoint[] };

export default function SingleBehavior() {
    const supabaseClient = useSupabaseClient<Database>()
    const user = useUser()
    const [behaviorData, setBehaviorData] = useState<BehaviorWithStages[] | null>(null)

    const router = useRouter()
  
    useEffect(() => {
      async function loadData() {
        if(!router.isReady) return;

        const { bid } = router.query
        const { data } = await supabaseClient.from("behaviors").select('*, behavior_stages(*), endpoints(*)').eq("id", bid)
        setBehaviorData(data)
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
        </Breadcrumbs>
        <Container fluid py="xl">
        <Title order={2} py="xs">Behaviors</Title>
        { behaviorData ? <Code block>{JSON.stringify(behaviorData, null, 2)}</Code> : <p>No details found.</p> }
        </Container>
      </>
    )
}