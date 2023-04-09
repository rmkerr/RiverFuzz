import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import { Auth } from '@supabase/auth-ui-react'
import { ThemeSupa } from '@supabase/auth-ui-shared'
import { useMantineTheme, MantineTheme, Title, Container, Center } from '@mantine/core';
import { Database } from '@/utilities/database.types'
import styles from '@/styles/Home.module.css'
import ProjectGrid from '@/components/ProjectGrid'

export default function AllProjects() {
    const user = useUser()
    const [data, setData] = useState<Database["public"]["Tables"]["projects"]["Row"][] | null>(null)
    const supabase = useSupabaseClient<Database>()
    const theme = useMantineTheme()

    const router = useRouter()
  
    useEffect(() => {
      async function loadData() {
        if(!router.isReady) return;

        const { pid } = router.query
        const { data } = await supabase.from('projects').select('*')
        setData(data)
      }
      // Only run query once user is logged in.
      if (user) loadData()
    }, [user, router.isReady])
  
    if (!user)
      return (
        <Center>
          <div className={styles.auth}>
            <Auth supabaseClient={supabase} appearance={{
              theme: ThemeSupa,
              variables: {
                default: {
                  colors: {
                    brand: theme.colors.blue[7],
                    brandAccent: theme.colors.blue[5],
                  },
                },
              },
            }} theme="light" providers={[]}/>
          </div>
        </Center>
      )
  
    return (
      <>
        <Title>All Projects</Title>
        <Container fluid py="xl">
        <ProjectGrid project={data}></ProjectGrid>
        </Container>
      </>
    )
}