import { Badge } from '@mantine/core';

interface RequestTypeProps {
    type: string;
}

export default function RequestMethod({ type }: RequestTypeProps) {
    let color = 'gray';
    if (type === 'GET') {
        color = 'blue';
    }
    if (type === 'POST') {
        color = 'green';
    }
    if (type === 'PUT') {
        color = 'yellow';
    }
    if (type === 'DELETE') {
        color = 'red';
    }
    return (
        <Badge color={color} variant="light">
            {type}
        </Badge>
    );
}

