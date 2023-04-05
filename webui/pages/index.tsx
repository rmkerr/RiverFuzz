import styles from '@/styles/Home.module.css'
import { Auth } from '@supabase/auth-ui-react'
import { ThemeSupa } from '@supabase/auth-ui-shared'
import { useSession, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useMantineTheme, MantineTheme } from '@mantine/core';

const Home = () => {
  const session = useSession()
  const supabase = useSupabaseClient()
  const theme = useMantineTheme()

  return (
    <div className={styles.container}>
      {!session ? (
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
      ) : (
        <p>Account page will go here.</p>
      )}
    </div>
  )
}

export default Home