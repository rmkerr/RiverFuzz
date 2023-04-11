import { createStyles, Header, Container, Group, Burger, rem } from '@mantine/core';
import { useDisclosure } from '@mantine/hooks';
import { useSupabaseClient } from '@supabase/auth-helpers-react'
import { useRouter } from 'next/router';
import { useUser } from '@supabase/auth-helpers-react'

const useStyles = createStyles((theme) => ({
  header: {
    display: 'flex',
    justifyContent: 'space-between',
    alignItems: 'center',
    height: '100%',
  },

  links: {
    [theme.fn.smallerThan('xs')]: {
      display: 'none',
    },
  },

  burger: {
    [theme.fn.largerThan('xs')]: {
      display: 'none',
    },
  },

  link: {
    display: 'block',
    lineHeight: 1,
    padding: `${rem(8)} ${rem(12)}`,
    borderRadius: theme.radius.sm,
    textDecoration: 'none',
    color: theme.colorScheme === 'dark' ? theme.colors.dark[0] : theme.colors.gray[7],
    fontSize: theme.fontSizes.sm,
    fontWeight: 500,

    '&:hover': {
      backgroundColor: theme.colorScheme === 'dark' ? theme.colors.dark[6] : theme.colors.gray[0],
    },
  },

  linkActive: {
    '&, &:hover': {
      backgroundColor: theme.fn.variant({ variant: 'light', color: theme.primaryColor }).background,
      color: theme.fn.variant({ variant: 'light', color: theme.primaryColor }).color,
    },
  },
}));

interface HeaderSimpleProps {
  links: { link: string; label: string }[];
  showLogout?: boolean;
}

export function HeaderSimple({ links, showLogout }: HeaderSimpleProps) {
  const [opened, { toggle }] = useDisclosure(false);
  const { classes, cx } = useStyles();
  const supabaseClient = useSupabaseClient();
  const router = useRouter();
  const user = useUser();

  const items = links.map((link) => (
    <a
      key={link.label}
      href={link.link}
      className={cx(classes.link, { [classes.linkActive]: router.asPath === link.link })}
    >
      {link.label}
    </a>
  ));

  return (
    <Header height={60} mb={50}>
      <Container className={classes.header}>
        <h2>continuity</h2>
        <Group spacing={5} className={classes.links}>
          {items}
          {!user ? null : <a
            key="logout"
            href="#"
            className={cx(classes.link)}
            onClick={(event) => {
              event.preventDefault();
              supabaseClient.auth.signOut();
            }}
          >
            Logout
          </a>
          }
        </Group>

        <Burger opened={opened} onClick={toggle} className={classes.burger} size="sm" />
      </Container>
    </Header>
  );
}