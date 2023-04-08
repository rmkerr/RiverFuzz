import { useState } from 'react'
import { createBrowserSupabaseClient } from '@supabase/auth-helpers-nextjs'
import { SessionContextProvider, Session } from '@supabase/auth-helpers-react'
import { AppProps } from 'next/app'
import Head from 'next/head';
import { MantineProvider } from '@mantine/core';
import { HeaderSimple } from '@/components/SimpleHeader';
import { Container } from '@mantine/core';

function MyApp({
  Component,
  pageProps,
}: AppProps<{
  initialSession: Session,
}>) {
  const [supabase] = useState(() => createBrowserSupabaseClient())

  return (
    <>
      <Head>
        <title>continuity</title>
        <meta name="viewport" content="minimum-scale=1, initial-scale=1, width=device-width" />
      </Head>
      <MantineProvider
        withGlobalStyles
        withNormalizeCSS
        theme={{
          colorScheme: 'light',
        }}
      >
        <SessionContextProvider supabaseClient={supabase} initialSession={pageProps.initialSession}>
          <HeaderSimple links={[{ link: '/', label: 'Projects' },
                                { link: '/user', label: 'Account' }]} />
          <Container>
            <Component {...pageProps} />
          </Container>
        </SessionContextProvider>
      </MantineProvider>
    </>
  )
}
export default MyApp