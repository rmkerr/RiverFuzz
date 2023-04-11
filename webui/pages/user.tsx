import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import Link from 'next/link'

export default function UserInfo() {
    const user = useUser()
  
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