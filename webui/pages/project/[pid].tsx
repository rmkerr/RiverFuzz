import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import { Database } from '@/utilities/database.types'
import Link from 'next/link'
import { Container, Title } from '@mantine/core'
import { RunsTable } from '@/components/RunsTable'
import { Breadcrumbs, Anchor } from '@mantine/core';

export default function SingleProject() {
    const supabaseClient = useSupabaseClient<Database>()
    const user = useUser()
    const [projectData, setProjectData] = useState<Database["public"]["Tables"]["projects"]["Row"][] | null>(null)
    const [runData, setRunData] = useState<Database["public"]["Tables"]["runs"]["Row"][] | null>(null)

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
          {projectData?.[0].project_name}
        </Anchor>
        </Breadcrumbs>
        <Container fluid py="xl">
        <Title order={2} py="xs">Runs</Title>
        { runData ? <RunsTable data={runData}></RunsTable> : <p>No runs found.</p> }
        </Container>
      </>
    )
}