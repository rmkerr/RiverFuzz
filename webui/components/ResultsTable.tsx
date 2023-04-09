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

type Behavior = Database["public"]["Tables"]["behaviors"]["Row"];
type BehaviorStage = Database["public"]["Tables"]["behavior_stages"]["Row"];
type Endpoint = Database["public"]["Tables"]["endpoints"]["Row"];
type BehaviorWithStages = Behavior & { behavior_stages: BehaviorStage[], endpoints: Endpoint[] };

type RowData = BehaviorWithStages;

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

export function ResultsTable({ data }: TableSortProps) {

  const rows = data.map((row) => {
    var finalStage = row.behavior_stages[(row.stage_count ?? 1) - 1];
    return (
    <tr key={row.id}>
      <td>{finalStage.response_status_code}</td>
      <td>{finalStage.request_method}</td>
      <td>{finalStage.request_url}</td>
      <td><Link href={"/behavior/" + row.id}>Details</Link> </td>
    </tr>
  )});

  return (
    <ScrollArea>
      <Table horizontalSpacing="md" verticalSpacing="xs" miw={700} sx={{ tableLayout: 'fixed' }}>
        <thead>
          <tr>
            <Th>
              Status
            </Th>
            <Th>
              Method
            </Th>
            <Th>
              Path
            </Th>
            <Th>
              Details
            </Th>
          </tr>
        </thead>
        <tbody>
          {rows.length > 0 ? (
            rows
          ) : (
            <tr>
              <td colSpan={4}>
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
