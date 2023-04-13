import { useUser, useSupabaseClient } from '@supabase/auth-helpers-react'
import { useEffect, useState } from 'react'
import { useRouter } from 'next/router'
import Link from 'next/link'
import { Container, Title } from '@mantine/core'

export default function UserInfo() {
    const user = useUser()
  
    if (!user)
      return (
        <Link href="/">Log in</Link>
      )
  
    return (
      <Container>
        <Title order={1} py="xs">Account Info</Title>
        <p><b>email:</b> {user.email}</p>
        <p><b>id:</b> {user.id}</p>
      </Container>
        
    )
}