import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import Link from 'next/link'

export default function AllProjects() {
    const supabaseClient = useSupabaseClient()
    const user = useUser()
    const [data, setData] = useState()

    const router = useRouter()
  
    if (!user)
      return (
        <Link href="/">Log in</Link>
      )
  
    return (
      <>
        <p>user:</p>
        <pre>{JSON.stringify(user, null, 2)}</pre>
      </>
    )
}