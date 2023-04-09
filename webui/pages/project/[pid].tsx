import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import { Database } from '@/utilities/database.types'
import Link from 'next/link'
import { Container, Title } from '@mantine/core'
import { RunsTable } from '@/components/RunsTable'
import { Breadcrumbs, Anchor } from '@mantine/core';
import { EndpointsTable } from '@/components/EndpointsTable'

export default function SingleProject() {
    const supabaseClient = useSupabaseClient<Database>()
    const user = useUser()
    const [projectData, setProjectData] = useState<Database["public"]["Tables"]["projects"]["Row"][] | null>(null)
    const [runData, setRunData] = useState<Database["public"]["Tables"]["runs"]["Row"][] | null>(null)
    const [endpointData, setEndpointData] = useState<Database["public"]["Tables"]["endpoints"]["Row"][] | null>(null)

    const router = useRouter()
  
    useEffect(() => {
      async function loadData() {
        if(!router.isReady) return;

        const { pid } = router.query
        const { data } = await supabaseClient.from('projects').select('*').eq('id', pid)
        setProjectData(data)
      }
      // Only run query once user is logged in.
      if (user) loadData()
    }, [user, router.isReady])

    useEffect(() => {
      async function loadData() {
        if(!router.isReady) return;

        const { pid } = router.query
        const { data } = await supabaseClient.from('runs').select('*').eq('project_id', pid)
        setRunData(data)
      }
      // Only run query once user is logged in.
      if (user) loadData()
    }, [user, router.isReady])

    useEffect(() => {
      async function loadData() {
        if(!router.isReady) return;

        const { pid } = router.query
        const { data } = await supabaseClient.from("endpoints").select('*').eq('project_id', pid)
        setEndpointData(data)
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
        <Anchor href="#" key="project">
          Project Summary
        </Anchor>
        </Breadcrumbs>
        <Container fluid py="xl">
        <Title order={2} py="xs">Testing Runs</Title>
        { runData ? <RunsTable data={runData}></RunsTable> : <p>No runs found.</p> }
        </Container>
        <Container fluid py="xl">
        <Title order={2} py="xs">Known API Endpoints</Title>
        { endpointData ? <EndpointsTable data={endpointData}></EndpointsTable> : <p>No behaviors found.</p> }
        </Container>
      </>
    )
}