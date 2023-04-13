// A react component that uses mantine badges to display different colored pills
// A GET request should be a blue pill, a POST request should be a green pill
//, a PUT request should be a yellow pill, a DELETE request should be a red pill,
// and any other request type should be a gray pill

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

