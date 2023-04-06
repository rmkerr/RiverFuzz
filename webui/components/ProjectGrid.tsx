import { Card, SimpleGrid, Group, Text, Button } from '@mantine/core';
import { Database } from '@/utilities/database.types'
import Link from 'next/link';

export default function ProjectGrid(props: { project: Database["public"]["Tables"]["projects"]["Row"][] | null }) {

  const { project } = props
  const projectList = project?.map((project) =>
    <Card shadow="sm" padding="sm" radius="md" withBorder key={project.id}>
        <Card.Section withBorder inheritPadding py="xs">
            <Group position="apart" mt="md" mb="xs">
                <Text weight={500}>{project.project_name}</Text>
            </Group>
        </Card.Section>
        <Group position="apart" mt="md" mb="xs">
        <Button component="a" fullWidth mt="md" radius="md"
         href={"/project/" + project.id}>view</Button>
        </Group>
    </Card  >
  );

  return (
    <SimpleGrid cols={3}>
        {projectList}
    </SimpleGrid>
  )
}