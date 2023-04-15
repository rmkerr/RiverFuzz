import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import { Database } from '@/utilities/database.types'
import Link from 'next/link'
import { Container, Title } from '@mantine/core'
import { RunsTable } from '@/components/RunsTable'
import { Breadcrumbs, Anchor, Code, List } from '@mantine/core';
import { ResultsTable } from '@/components/ResultsTable'
import { Project, Run, BehaviorFullJoin, BehaviorStage } from '@/utilities/friendly.types'
import { Prism } from "@mantine/prism"
import RequestMethod from '@/components/RequestMethod'

export default function SingleBehavior() {
  const supabaseClient = useSupabaseClient<Database>()
  const user = useUser()
  const [behaviorData, setBehaviorData] = useState<BehaviorFullJoin[] | null>(null)

  const router = useRouter()

  useEffect(() => {
    async function loadData() {
      if (!router.isReady) return;

      const { bid } = router.query
      const { data } = await supabaseClient.from("behaviors").select('*, behavior_stages(*), endpoints(*)').eq("id", bid)
      setBehaviorData(data as BehaviorFullJoin[] | null)
    }
    // Only run query once user is logged in.
    if (user) loadData()
  }, [user, router.isReady])

  if (!user || !behaviorData || behaviorData.length == 0)
    return (
      <Link href="/">Log in</Link>
    )

  var finalStage: BehaviorStage = behaviorData[0].behavior_stages.find(
    (stage) => stage.stage_index == behaviorData[0].behavior_stages.length - 1) ?? ({} as BehaviorStage)

  var sortedStages = behaviorData[0].behavior_stages.sort((a, b) => (a.stage_index ?? 0) - (b.stage_index ?? 0))

  var summary = sortedStages.map((stage) =>
    <List.Item key={stage.behavior_id + " " + stage.stage_index}>
      <RequestMethod type={stage.request_method ?? ""}></RequestMethod> <Code>{stage.request_url}</Code>
    </List.Item>
  );

  return (
    <>
      <Breadcrumbs>
        <Anchor href="/" key="home">
          Projects
        </Anchor>
        <Anchor href={"/project/" + behaviorData[0].project_id} key="project">
          Project Summary
        </Anchor>
        <Anchor href={"/run/" + behaviorData[0].run_id} key="run">
          Run
        </Anchor>
      </Breadcrumbs>
      <Container fluid py="xl">
        <Title order={2} py="xs">Behavior Summary</Title>
        <List type="ordered">{summary}</List>
        <Title order={3} py="xs">Final Request</Title>
        <Code block>{finalStage.request_method} {finalStage.request_url}</Code>
        <br />
        <Prism.Tabs defaultValue="Body">
          <Prism.TabsList>
            <Prism.Tab value="Body">Body</Prism.Tab>
            <Prism.Tab value="Headers">Headers</Prism.Tab>
          </Prism.TabsList>

          <Prism.Panel noCopy language='markdown' value="Headers">
            {finalStage.request_headers ?? ""}
          </Prism.Panel>
          <Prism.Panel noCopy withLineNumbers language='json' value="Body">
            {finalStage.request_body ?? ""}
          </Prism.Panel>
        </Prism.Tabs>
        <Title order={3} py="xs">Final Response</Title>

        <Code block>{finalStage.response_status_code}</Code>
        <br />
        <Prism.Tabs defaultValue="Body">
          <Prism.TabsList>
            <Prism.Tab value="Body">Body</Prism.Tab>
            <Prism.Tab value="Headers">Headers</Prism.Tab>
          </Prism.TabsList>

          <Prism.Panel noCopy language='markdown' value="Headers">
            {finalStage.response_headers ?? ""}
          </Prism.Panel>
          <Prism.Panel noCopy withLineNumbers language='json' value="Body">
            {finalStage.response_body ?? ""}
          </Prism.Panel>
        </Prism.Tabs>
      </Container>
    </>
  )
}