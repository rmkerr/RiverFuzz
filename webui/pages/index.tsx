import styles from '@/styles/Home.module.css'
import { Auth } from '@supabase/auth-ui-react'
import { ThemeSupa } from '@supabase/auth-ui-shared'
import { useSession, useSupabaseClient } from '@supabase/auth-helpers-react'

const Home = () => {
  const session = useSession()
  const supabase = useSupabaseClient()

  return (
    <div className={styles.container}>
      {!session ? (
        <div className={styles.auth}><Auth supabaseClient={supabase} appearance={{ theme: ThemeSupa }} theme="dark" providers={[]}/></div>
      ) : (
        <p>Account page will go here.</p>
      )}
    </div>
  )
}

export default Home