import { useState } from 'react';
import {
  createStyles,
  Table,
  ScrollArea,
  Group,
  Text,
  rem,
} from '@mantine/core';
import { Database } from '@/utilities/database.types'
import Link from 'next/link';

const useStyles = createStyles((theme) => ({
  th: {
    padding: '0 !important',
  },

  control: {
    width: '100%',
    padding: `${theme.spacing.xs} ${theme.spacing.md}`,

    '&:hover': {
      backgroundColor: theme.colorScheme === 'dark' ? theme.colors.dark[6] : theme.colors.gray[0],
    },
  },

  icon: {
    width: rem(21),
    height: rem(21),
    borderRadius: rem(21),
  },
}));

type RowData = Database["public"]["Tables"]["endpoints"]["Row"];

interface TableSortProps {
  data: RowData[];
}

interface ThProps {
  children: React.ReactNode;
}

function Th({ children }: ThProps) {
  const { classes } = useStyles();
  return (
    <th className={classes.th}>
        <Group position="apart">
          <Text fw={500} fz="sm">
            {children}
          </Text>
        </Group>
    </th>
  );
}

function sortData(
  data: RowData[]
) {
    return [...data].sort((a, b) => {
      if (a["url"] == null || b["url"] == null)
        return 0;
      return b["url"].localeCompare(a["url"]);
    }
  );
}

export function EndpointsTable({ data }: TableSortProps) {

  const rows = data.map((row) => (
    <tr key={row.id}>
      <td>{row.method}</td>
      <td><Link href={"/behavior/" + row.id}>{row.url}</Link> </td>
      <td>{row.friendly_name}</td>
      <td>{row.id}</td>
    </tr>
  ));

  return (
    <ScrollArea>
      <Table horizontalSpacing="md" verticalSpacing="xs" miw={700} sx={{ tableLayout: 'fixed' }}>
        <thead>
          <tr>
            <Th>
              Method
            </Th>
            <Th>
              Path
            </Th>
            <Th>
              Friendly Name
            </Th>
            <Th>
              Id
            </Th>
          </tr>
        </thead>
        <tbody>
          {rows.length > 0 ? (
            rows
          ) : (
            <tr>
              <td colSpan={3}>
                <Text weight={500} align="center">
                  Nothing found
                </Text>
              </td>
            </tr>
          )}
        </tbody>
      </Table>
    </ScrollArea>
  );
}
