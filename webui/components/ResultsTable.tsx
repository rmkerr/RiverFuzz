import {
  createStyles,
  Table,
  ScrollArea,
  Group,
  Text,
  rem,
  Title,
} from '@mantine/core';
import Link from 'next/link';
import { BehaviorFullJoin, BehaviorStage } from '@/utilities/friendly.types';
import RequestMethod from './RequestMethod';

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

interface TableSortProps {
  data: BehaviorFullJoin[];
  title : string;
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

export function ResultsTable({ data, title }: TableSortProps) {

  const rows = data.map((row) => {
    var finalStage: BehaviorStage = row.behavior_stages.find(
      (stage) => stage.stage_index == row.behavior_stages.length - 1) ?? ({} as BehaviorStage)
    return (
      <tr key={row.id}>
        <td>{finalStage.response_status_code}</td>
        <td><RequestMethod type={finalStage.request_method ?? ""}></RequestMethod></td>
        <td>{finalStage.request_url}</td>
        <td><Link href={"/behavior/" + row.id}>Details</Link> </td>
      </tr>
    )
  });

  return (
    <ScrollArea>
      <Title order={4} py="xs">{title}</Title>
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
