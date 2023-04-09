import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import { Database } from '@/utilities/database.types'
import Link from 'next/link'
import { Container, Title } from '@mantine/core'
import { Breadcrumbs, Anchor } from '@mantine/core';
import { ResultsTable } from '@/components/ResultsTable'
import { BehaviorFullJoin } from '@/utilities/friendly.types'

export default function SingleRun() {
  const supabaseClient = useSupabaseClient<Database>()
  const user = useUser()
  const [behaviorData, setBehaviorData] = useState<BehaviorFullJoin[] | null>(null)

  const router = useRouter()

  useEffect(() => {
    async function loadData() {
      if (!router.isReady) return;

      const { runid } = router.query
      const { data } = await supabaseClient.from("behaviors").select('*, behavior_stages(*), endpoints(*)').eq("run_id", runid)
      setBehaviorData(data as BehaviorFullJoin[])
    }
    // Only run query once user is logged in.
    if (user) loadData()
  }, [user, router.isReady])

  if (!user || !behaviorData || behaviorData.length == 0)
    return (
      <Link href="/">Log in</Link>
    )

  return (
    <>
      <Breadcrumbs>
        <Anchor href="/" key="home">
          Projects
        </Anchor>
        <Anchor href={"/project/" + behaviorData[0].project_id} key="project">
          Project Summary
        </Anchor>
      </Breadcrumbs>
      <Container fluid py="xl">
        <Title order={2} py="xs">Behaviors</Title>
        {behaviorData ? <ResultsTable data={behaviorData}></ResultsTable> : <p>No behaviors found.</p>}
      </Container>
    </>
  )
}