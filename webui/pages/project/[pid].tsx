import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import Link from 'next/link'

export default function SingleProject() {
    const supabaseClient = useSupabaseClient()
    const user = useUser()
    const [data, setData] = useState()

    const router = useRouter()
  
    useEffect(() => {
      async function loadData() {
        if(!router.isReady) return;

        const { pid } = router.query
        const { data } = await supabaseClient.from('projects').select('*').eq('id', pid)
        setData(data)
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
        <button onClick={() => supabaseClient.auth.signOut()}>Sign out</button>
        <p>user:</p>
        <pre>{JSON.stringify(user, null, 2)}</pre>
        <p>Project details</p>
        <pre>{JSON.stringify(data, null, 2)}</pre>
      </>
    )
}