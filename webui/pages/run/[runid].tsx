import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import { Database } from '@/utilities/database.types'
import Link from 'next/link'
import { Container, Title } from '@mantine/core'
import { Breadcrumbs, Anchor } from '@mantine/core';
import { ResultsTable } from '@/components/ResultsTable'
import { BehaviorFullJoin, Endpoint } from '@/utilities/friendly.types'

export default function SingleRun() {
  const [behaviorData, setBehaviorData] = useState<BehaviorFullJoin[] | null>(null)
  const [endpointData, setEndpointData] = useState<Endpoint[] | null>(null)

  const supabaseClient = useSupabaseClient<Database>()
  const user = useUser()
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
  }, [user, router.isReady, supabaseClient, router.query])

  useEffect(() => {
    async function loadData() {
      if (behaviorData == null || behaviorData.length == 0) return;

      const { data } = await supabaseClient.from("endpoints").select("*").eq("project_id", behaviorData[0].project_id)
      setEndpointData(data as Endpoint[])
    }
    // Only run query once user is logged in.
    if (user) loadData()
  }, [user, behaviorData])

  if (!user || !behaviorData || behaviorData.length == 0 || !endpointData || endpointData.length == 0)
    return (
      <Link href="/">Log in</Link>
    )

  var resultsTables = endpointData.map((endpoint) => {
    var endpointBehaviors = behaviorData.filter((behavior) => behavior.endpoint_id == endpoint.id)
    if (endpointBehaviors.length == 0) return null
    return <ResultsTable data={endpointBehaviors} title={endpoint.method + " " + endpoint.url} key={endpoint.id}></ResultsTable>
  });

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
        <Title order={2} py="xs">Run Summary</Title>
        {resultsTables}
      </Container>
    </>
  )
}